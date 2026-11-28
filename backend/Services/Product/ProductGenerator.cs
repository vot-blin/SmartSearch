using SmartSearch.Models;

namespace SmartSearch.Services.Product;

public class ProductGenerator
{
    private readonly ILogger<ProductGenerator> _logger;

    private sealed record SubCategoryDef(
        string Name,
        (string Type, decimal BasePrice)[] Types,
        string[]? Genders = null,
        string[]? Seasons = null,
        string[]? Images = null);

    private static readonly string[] TopwearImages =
    {
        "https://images.pexels.com/photos/11100267/pexels-photo-11100267.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/6616649/pexels-photo-6616649.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/2294342/pexels-photo-2294342.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/26063373/pexels-photo-26063373/free-photo-of-man-in-eyeglasses-and-polo-shirt.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] BottomwearImages =
    {
        "https://images.pexels.com/photos/6764142/pexels-photo-6764142.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/10133278/pexels-photo-10133278.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/17265364/pexels-photo-17265364/free-photo-of-pairs-of-jeans-displayed-in-a-store.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/1365363/pexels-photo-1365363.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] WarmClothesImages =
    {
        "https://images.pexels.com/photos/15473006/pexels-photo-15473006/free-photo-of-snow-walking-in-snow.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/7037900/pexels-photo-7037900.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/21624612/pexels-photo-21624612/free-photo-of-jackets-hanging-on-hooks.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/5840463/pexels-photo-5840463.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] DressImages =
    {
        "https://images.pexels.com/photos/35661037/pexels-photo-35661037/free-photo-of-elegant-woman-in-red-dress-fashion-photography.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/15717420/pexels-photo-15717420/free-photo-of-model-in-a-white-dress-on-a-fashion-show.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/36104990/pexels-photo-36104990/free-photo-of-elegant-embroidered-dress-fashion-shoot.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] SportClothesImages =
    {
        "https://images.pexels.com/photos/26887062/pexels-photo-26887062/free-photo-of-man-in-brand-sportswear.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/35641385/pexels-photo-35641385/free-photo-of-stylish-portrait-of-man-in-track-suit-on-red-backdrop.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/30695283/pexels-photo-30695283/free-photo-of-urban-fashion-model-in-red-and-black-tracksuit.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] SneakersImages =
    {
        "https://images.pexels.com/photos/1027130/pexels-photo-1027130.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/11962269/pexels-photo-11962269.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/3375910/pexels-photo-3375910.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/13560373/pexels-photo-13560373.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] BootsImages =
    {
        "https://images.pexels.com/photos/26851199/pexels-photo-26851199/free-photo-of-brown-leather-boots.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/27174564/pexels-photo-27174564/free-photo-of-black-leather-boots.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/27639594/pexels-photo-27639594/free-photo-of-botin-beige.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/27598915/pexels-photo-27598915/free-photo-of-bota-larga-negra.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] ClassicShoesImages =
    {
        "https://images.pexels.com/photos/4161710/pexels-photo-4161710.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/20763458/pexels-photo-20763458/free-photo-of-close-up-of-elegant-brown-leather-loafers-for-men.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/292999/pexels-photo-292999.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/15557047/pexels-photo-15557047/free-photo-of-black-elegant-formal-man-shoes.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] SummerShoesImages =
    {
        "https://images.pexels.com/photos/4996974/pexels-photo-4996974.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/26925248/pexels-photo-26925248/free-photo-of-product-shot-of-elegant-leather-sandals.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/31129841/pexels-photo-31129841/free-photo-of-elegant-black-leather-sandals-on-display.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/23495502/pexels-photo-23495502/free-photo-of-feet-in-sandals-on-wet-sand.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] BagsImages =
    {
        "https://images.pexels.com/photos/845857/pexels-photo-845857.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/9630186/pexels-photo-9630186.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/9327162/pexels-photo-9327162.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/7953286/pexels-photo-7953286.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };
    private static readonly string[] HeadwearImages =
    {
        "https://images.pexels.com/photos/31407402/pexels-photo-31407402/free-photo-of-stylish-youth-wearing-cap-against-brick-wall.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/27401299/pexels-photo-27401299/free-photo-of-a-woman-wearing-a-hat-and-a-black-jacket.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/37484033/pexels-photo-37484033/free-photo-of-cozy-knitted-winter-hats-on-wooden-surface.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
        "https://images.pexels.com/photos/7026411/pexels-photo-7026411.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
    };

    private sealed record CategoryDef(
        string Name,
        string SizeKind,
        string[] Images,
        SubCategoryDef[] SubCategories);

    private static readonly CategoryDef[] Categories = new[]
    {
        new CategoryDef(
            "Одежда",
            "clothes",
            new[]
            {
                "https://images.pexels.com/photos/8146450/pexels-photo-8146450.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/8146448/pexels-photo-8146448.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/966067/pexels-photo-966067.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/4295985/pexels-photo-4295985.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/15564085/pexels-photo-15564085.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/19461552/pexels-photo-19461552.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/6857728/pexels-photo-6857728.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/35240860/pexels-photo-35240860.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
            },
            new SubCategoryDef[]
            {
                new("Верхняя одежда", new[]
                {
                    ("Футболка", 990m), ("Рубашка", 1990m), ("Поло", 1490m), ("Майка", 690m),
                }, Images: TopwearImages),
                new("Брюки", new[]
                {
                    ("Джинсы", 2990m), ("Брюки", 2490m), ("Шорты", 1290m),
                }, Images: BottomwearImages),
                new("Тёплая одежда", new[]
                {
                    ("Куртка", 6990m), ("Пальто", 8990m), ("Свитер", 2990m), ("Худи", 2490m),
                }, Seasons: new[] { "зима", "осень", "весна" }, Images: WarmClothesImages),
                new("Платья и юбки", new[]
                {
                    ("Платье", 2990m), ("Юбка", 1790m),
                }, Genders: new[] { "female" }, Images: DressImages),
                new("Спортивная одежда", new[]
                {
                    ("Спортивный костюм", 3990m), ("Спортивная футболка", 1290m), ("Спортивные шорты", 1190m),
                }, Seasons: new[] { "всесезонный" }, Images: SportClothesImages),
            }),
        new CategoryDef(
            "Обувь",
            "shoes",
            new[]
            {
                "https://images.pexels.com/photos/19845610/pexels-photo-19845610.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/4296075/pexels-photo-4296075.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/26852497/pexels-photo-26852497.png?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27113455/pexels-photo-27113455.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27516985/pexels-photo-27516985.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/26954378/pexels-photo-26954378.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/19166246/pexels-photo-19166246.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/26732212/pexels-photo-26732212.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27256470/pexels-photo-27256470.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27141823/pexels-photo-27141823.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
            },
            new SubCategoryDef[]
            {
                new("Спортивная обувь", new[]
                {
                    ("Кроссовки", 4990m), ("Кеды", 2990m),
                }, Seasons: new[] { "всесезонный" }, Images: SneakersImages),
                new("Повседневная обувь", new[]
                {
                    ("Лоферы", 3490m), ("Слипоны", 1990m), ("Мокасины", 3490m),
                }, Images: ClassicShoesImages),
                new("Ботинки", new[]
                {
                    ("Ботинки", 5990m), ("Зимние ботинки", 7990m),
                }, Seasons: new[] { "осень", "зима" }, Images: BootsImages),
                new("Классическая обувь", new[]
                {
                    ("Оксфорды", 4990m), ("Дерби", 4490m),
                }, Images: ClassicShoesImages),
                new("Летняя обувь", new[]
                {
                    ("Сандалии", 1990m), ("Шлёпанцы", 990m), ("Сланцы", 690m),
                }, Seasons: new[] { "лето" }, Images: SummerShoesImages),
            }),
        new CategoryDef(
            "Аксессуары",
            "onesize",
            new[]
            {
                "https://images.pexels.com/photos/3808229/pexels-photo-3808229.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/19869755/pexels-photo-19869755.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27204288/pexels-photo-27204288.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/26736140/pexels-photo-26736140.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/27046146/pexels-photo-27046146.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/5306338/pexels-photo-5306338.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/13580693/pexels-photo-13580693.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/38702945/pexels-photo-38702945.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
                "https://images.pexels.com/photos/6342793/pexels-photo-6342793.jpeg?auto=compress&cs=tinysrgb&h=650&w=940",
            },
            new SubCategoryDef[]
            {
                new("Сумки", new[]
                {
                    ("Рюкзак", 2990m), ("Сумка", 3490m), ("Кошелёк", 1490m),
                }, Images: BagsImages),
                new("Головные уборы", new[]
                {
                    ("Кепка", 990m), ("Шапка", 890m), ("Шляпа", 1290m),
                }, Images: HeadwearImages),
                new("Зимние аксессуары", new[]
                {
                    ("Шарф", 990m), ("Перчатки", 1190m), ("Варежки", 890m),
                }, Seasons: new[] { "зима" }),
                new("Ремни", new[]
                {
                    ("Ремень", 1290m),
                }),
                new("Очки", new[]
                {
                    ("Солнцезащитные очки", 1690m),
                }, Seasons: new[] { "лето" }),
            }),
    };

    private static readonly (string Nom, string Gen)[] Colors =
    {
        ("чёрный", "чёрного"), ("белый", "белого"), ("синий", "синего"), ("красный", "красного"),
        ("зелёный", "зелёного"), ("серый", "серого"), ("бежевый", "бежевого"), ("коричневый", "коричневого"),
        ("розовый", "розового"), ("голубой", "голубого"), ("оливковый", "оливкового"),
        ("горчичный", "горчичного"), ("бордовый", "бордового"), ("тёмно-синий", "тёмно-синего"),
        ("шоколадный", "шоколадного"), ("молочный", "молочного"),
    };

    private static readonly (string Nom, string Gen)[] Materials =
    {
        ("хлопок", "хлопка"), ("кожа", "кожи"), ("полиэстер", "полиэстера"), ("шерсть", "шерсти"),
        ("деним", "денима"), ("кашемир", "кашемира"), ("лён", "льна"), ("шёлк", "шёлка"),
        ("нейлон", "нейлона"), ("флис", "флиса"), ("замша", "замши"), ("вискоза", "вискозы"),
        ("акрил", "акрила"),
    };

    private static readonly string[] Genders = { "male", "female", "unisex", "kids" };
    private static readonly string[] AllSeasons = { "зима", "лето", "весна", "осень", "всесезонный" };
    private static readonly string[] Features =
    {
        "капюшон", "принт", "полоска", "клетка", "оверсайз", "зауженный крой", "свободный крой",
        "дышащая ткань", "лёгкий вес", "водоотталкивающая пропитка", "утеплённый", "флисовая подкладка",
        "молния", "эластичные вставки", "быстро сохнет",
    };
    private static readonly string[] Brands =
    {
        "UrbanStyle", "NordWear", "ClassicFit", "ModernThread", "StreetLine", "PrimeWear",
        "EcoFashion", "LuxLeather", "ComfortZone", "ActiveLife", "HeritageCo", "UrbanTrek",
        "PureCotton", "TrendyFit", "BoldStep", "MinimalWear", "RetroStyle", "FlexWear",
    };
    private static readonly string[] Countries = { "Россия", "Китай", "Вьетнам", "Бангладеш", "Турция", "Италия", "Португалия", "Германия" };
    private static readonly string[] Sellers = { "FashionHub", "StyleMart", "TrendZone", "WearHouse", "ClosetCo", "ApparelDirect", "StyleStop", "WearWell" };

    private static readonly string[] ClothesSizes = { "XS", "S", "M", "L", "XL", "XXL" };
    private static readonly string[] ShoeSizes = { "38", "39", "40", "41", "42", "43", "44", "45" };
    private const string OneSize = "Без размера";

    private readonly Random _rng = new(42);

    public ProductGenerator(ILogger<ProductGenerator> logger)
    {
        _logger = logger;
    }

    public List<Models.Product> Generate(int count = 10000)
    {
        var products = new List<Models.Product>(count);

        for (int i = 0; i < count; i++)
        {
            var category = Categories[_rng.Next(Categories.Length)];
            var sub = category.SubCategories[_rng.Next(category.SubCategories.Length)];
            var (productType, basePrice) = sub.Types[_rng.Next(sub.Types.Length)];

            var genders = sub.Genders ?? Genders;
            var gender = genders[_rng.Next(genders.Length)];
            var seasons = sub.Seasons ?? AllSeasons;
            var season = seasons[_rng.Next(seasons.Length)];

            var color = Colors[_rng.Next(Colors.Length)];
            var material = Materials[_rng.Next(Materials.Length)];
            var genderLabel = GenderLabel(gender);

            var featureCount = _rng.Next(1, 4);
            var productFeatures = new List<string>();
            for (int f = 0; f < featureCount; f++)
            {
                var feat = Features[_rng.Next(Features.Length)];
                if (!productFeatures.Contains(feat))
                    productFeatures.Add(feat);
            }

            var size = category.SizeKind switch
            {
                "clothes" => ClothesSizes[_rng.Next(ClothesSizes.Length)],
                "shoes" => ShoeSizes[_rng.Next(ShoeSizes.Length)],
                _ => OneSize,
            };

            var brand = Brands[_rng.Next(Brands.Length)];
            var title = $"{productType} {brand} ({genderLabel}, {color.Nom})";
            var description = GenerateDescription(productType, brand, color, material, genderLabel, season, productFeatures);
            var specs = GenerateSpecifications(color.Nom, material.Nom, size, season, genderLabel, productFeatures);
            var formattedSpecs = FormatSpecifications(color.Nom, material.Nom, size, season, genderLabel, productFeatures);
            var price = GeneratePrice(basePrice, material.Nom);
            var originalPrice = Math.Round(price * (1.2m + (decimal)_rng.NextDouble() * 0.5m) / 10) * 10;
            var discount = $"Скидка {_rng.Next(10, 51)}%";
            var imagePool = sub.Images ?? category.Images;
            var images = GenerateImages(imagePool, _rng.Next(1, 4));
            var rating = Math.Round(_rng.NextDouble() * 2 + 3, 1);
            var reviews = _rng.Next(0, 5000);
            var subCategory3 = $"{sub.Name} — {genderLabel}";
            var breadcrumbs = $"{category.Name} | {sub.Name} | {productType} | {subCategory3} | {title}";

            products.Add(new Models.Product
            {
                Title = title,
                Url = "",
                Pid = $"pid_{i + 1:D6}",
                FormattedUrl = "",
                Price = price,
                Currency = "RUB",
                OriginalPrice = originalPrice,
                Discount = discount,
                FAssured = _rng.NextDouble() > 0.7,
                Highlights = string.Join(", ", productFeatures),
                Seller = Sellers[_rng.Next(Sellers.Length)],
                SellerRating = Math.Round(_rng.NextDouble() * 2 + 3, 1),
                Description = description,
                Specifications = specs,
                FormattedSpecifications = formattedSpecs,
                Images = images,
                ReturnPolicy = _rng.NextDouble() > 0.5 ? "Возврат в течение 14 дней" : "Без возврата",
                Category = category.Name,
                SubCategory1 = sub.Name,
                SubCategory2 = productType,
                SubCategory3 = subCategory3,
                Breadcrumbs = breadcrumbs,
                CountryOfOrigin = Countries[_rng.Next(Countries.Length)],
                GenericName = productType,
                ManufacturedBy = brand,
                AvgRatings = rating,
                ReviewsCount = reviews,
                RatingsCount = reviews + _rng.Next(0, 1000),
                UniqId = $"gen_{i + 1:D6}_{Guid.NewGuid():N}",
                ScrapedAt = DateTime.UtcNow
            });
        }

        _logger.LogInformation("Generated {Count} products", products.Count);
        return products;
    }

    private static string GenderLabel(string gender) => gender switch
    {
        "male" => "для мужчин",
        "female" => "для женщин",
        "kids" => "для детей",
        _ => "унисекс",
    };

    private static string GenerateDescription(
        string type, string brand, (string Nom, string Gen) color, (string Nom, string Gen) material,
        string genderLabel, string season, List<string> features)
    {
        var featStr = features.Count > 0 ? string.Join(", ", features) : "лаконичный дизайн";
        return $"{type} от бренда {brand} из {material.Gen}. Цвет — {color.Nom}. " +
               $"Модель {genderLabel}, подходит для сезона «{season}». " +
               $"Особенности: {featStr}. Качественные материалы и удобная посадка для повседневной носки.";
    }

    private static string GenerateSpecifications(string color, string material, string size, string season, string genderLabel, List<string> features)
    {
        var specDict = new List<string>
        {
            $"{{\"Цвет\": \"{color}\"}}",
            $"{{\"Материал\": \"{material}\"}}",
            $"{{\"Размер\": \"{size}\"}}",
            $"{{\"Сезон\": \"{season}\"}}",
            $"{{\"Пол\": \"{genderLabel}\"}}",
            $"{{\"Особенности\": \"{string.Join(", ", features)}\"}}"
        };
        return $"[{string.Join(", ", specDict)}]";
    }

    private static string FormatSpecifications(string color, string material, string size, string season, string genderLabel, List<string> features)
    {
        return $"{color}: Цвет | {material}: Материал | {size}: Размер | {season}: Сезон | {genderLabel}: Пол | {string.Join(", ", features)}: Особенности";
    }

    private decimal GeneratePrice(decimal basePrice, string material)
    {
        var materialMultiplier = material switch
        {
            "кожа" or "замша" => 1.6m,
            "кашемир" or "шёлк" => 1.8m,
            "шерсть" => 1.4m,
            "лён" => 1.2m,
            _ => 1.0m
        };

        var variance = (decimal)(_rng.NextDouble() * 0.5 + 0.8);
        return Math.Round(basePrice * materialMultiplier * variance / 10) * 10;
    }

    private string GenerateImages(string[] pool, int count)
    {
        var selected = new HashSet<string>();
        while (selected.Count < Math.Min(count, pool.Length))
            selected.Add(pool[_rng.Next(pool.Length)]);
        return string.Join(" | ", selected);
    }
}
