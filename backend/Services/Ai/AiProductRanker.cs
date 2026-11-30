using System.Text.RegularExpressions;
using SmartSearch.Models.Search;
using CatalogProduct = SmartSearch.Models.Product;

namespace SmartSearch.Services.Ai;

internal sealed partial class AiProductRanker
{
    private static readonly HashSet<string> QueryStopWords = new(
        ["a", "an", "the", "for", "of", "with", "and", "or", "some", "s", "in", "my",
         "men", "women", "male", "female", "unisex", "kid", "boy", "girl", "child", "children",
         "size", "style", "fashion", "ищу", "хочу", "для", "на", "и", "с", "в"],
        StringComparer.Ordinal);

    private readonly string[] _types;
    private readonly string[] _queryTerms;
    private readonly string[] _colorTerms;
    private readonly string[] _genderTerms;
    private readonly string _reference;
    private readonly bool _isEyewear;

    public AiProductRanker(AiAnalysis analysis, string searchQuery)
    {
        var type = string.Join(' ', Words(analysis.ProductType));
        _isEyewear = type is "glass" or "eyeglass" or "sunglass";
        _types = type switch
        {
            "glass" or "eyeglass" => ["glass", "eyeglass", "sunglass"],
            "sunglass" => ["sunglass", "sun glass"],
            "glass case" or "eyeglass case" => ["glass case", "eyeglass case", "sunglass case"],
            "sneaker" => ["sneaker", "running shoe", "trainer", "tennis shoe"],
            "jacket" => ["jacket", "shacket"],
            "bag" => ["bag", "handbag", "purse", "tote"],
            "t shirt" or "tee" => ["t shirt", "tee"],
            "hat" => ["hat", "cap", "beanie"],
            "swimsuit" => ["swimsuit", "swimwear", "bikini"],
            "raincoat" => ["raincoat", "rain jacket"],
            "" => [],
            _ => [type]
        };
        var typeWords = type.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Concat(_types.Where(typeName => !typeName.Contains(' ')));
        _queryTerms = Words(searchQuery)
            .Except(typeWords, StringComparer.Ordinal)
            .Where(term => !QueryStopWords.Contains(term) && !term.All(char.IsDigit))
            .ToArray();
        _colorTerms = Words(analysis.Color);
        _genderTerms = analysis.Gender.Trim().ToLowerInvariant() switch
        {
            "male" => ["men", "male", "unisex"],
            "female" => ["women", "female", "unisex"],
            "kids" => ["kid", "boy", "girl", "child", "children"],
            "unisex" => ["unisex"],
            _ => []
        };
        _reference = string.Join(' ', Words(analysis.NamedReference));
    }

    public double? Score(CatalogProduct product, float vectorScore)
    {
        var title = $" {string.Join(' ', Words(product.Title))} ";
        var leaf = $" {string.Join(' ', Words(product.GenericName))} ";

        if (_reference.Length > 0 && !HasPhrase(title, _reference))
            return null;

        if (_types.Length > 0 && !_types.Any(type => HasPhrase(title, type) || HasPhrase(leaf, type)))
            return null;

        if (_isEyewear &&
            (HasPhrase(leaf, "case") || HasPhrase(leaf, "lens") || HasPhrase(leaf, "chain") ||
             HasPhrase(title, "glass case") || HasPhrase(title, "sunglass case") ||
             HasPhrase(title, "replacement lens")))
        {
            return null;
        }

        var titleHits = _queryTerms.Count(term => HasPhrase(title, term));
        var leafHits = _queryTerms.Count(term => !HasPhrase(title, term) && HasPhrase(leaf, term));
        var details = Words($"{product.Category} {product.Description} {product.Highlights} {product.FormattedSpecifications}")
            .ToHashSet(StringComparer.Ordinal);
        var detailHits = _queryTerms.Count(term =>
            !HasPhrase(title, term) && !HasPhrase(leaf, term) && details.Contains(term));

        // Hash-vector proximity by itself is too noisy to qualify a result.
        var lexicalScore = 3 * titleHits + 2 * leafHits + detailHits;
        if (_reference.Length == 0 &&
            (_queryTerms.Length == 0 ? _types.Length == 0 : lexicalScore < Math.Min(3, _queryTerms.Length)))
        {
            return null;
        }

        var attributes = Words($"{product.Title} {product.Breadcrumbs} {product.FormattedSpecifications}")
            .ToHashSet(StringComparer.Ordinal);
        var score = vectorScore + 0.2 * lexicalScore;
        if (_colorTerms.Length > 0 && _colorTerms.All(attributes.Contains))
            score += 0.15;
        if (_genderTerms.Any(attributes.Contains))
            score += 0.15;
        return score;
    }

    private static bool HasPhrase(string text, string phrase) => text.Contains($" {phrase} ", StringComparison.Ordinal);

    private static string[] Words(string text) =>
        WordPattern().Matches(text.ToLowerInvariant())
            .Select(match => NormalizeWord(match.Value))
            .ToArray();

    private static string NormalizeWord(string word) => word switch
    {
        "mens" => "men",
        "womens" => "women",
        "jogging" => "running",
        "lenses" => "lens",
        "ties" => "tie",
        _ when word.Length > 4 && word.EndsWith("sses", StringComparison.Ordinal) => word[..^2],
        _ when word.Length > 3 && word.EndsWith('s') && !word.EndsWith("ss", StringComparison.Ordinal) => word[..^1],
        _ => word
    };

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordPattern();
}
