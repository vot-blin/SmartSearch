# Project memory

## Product intent & audience

- E-commerce product catalog application with search functionality.
- Audience: Russian-speaking users; UI text and product data in Russian.
- Catalog is auto-generated: 10 000 products with consistent categories, types, names, descriptions, and photos.

## Brand personality & voice

- Assistant communicates in Russian with the user.
- Technical explanations are direct and structured (numbered steps, bullet lists).

## Visual design & UX direction

- Frontend is currency-aware and already supports displaying rubles (RUB) — no frontend changes were needed for the currency switch.
- Product photos are tied to product type (category-consistent imagery).

## Decisions, constraints & rationale

- **Currency**: Changed default from INR to RUB across `AppDbContext.cs` and product generator; frontend already handled RUB.
- **Startup flow** (`Program.cs`): On server start → detect old currency products → delete them + clear search index → regenerate 10 000-product catalog (RUB, Russian) → auto-reindex. Manual reindex not required.
- **Product generator** (`ProductGenerator.cs`): Fully rewritten for coherent Russian product data (categories, types, names, descriptions, prices in RUB, type-matched photos).
- **Stack**: .NET backend (C#), separate frontend, Docker Compose supported. Build/test not possible in current environment (no .NET SDK) — user runs locally.
- **Deployment**: Docker (`docker compose down` / `up --build`) or direct `dotnet run`; frontend restart optional.

## Open questions & assumptions

- Correctness of C# changes is unverified (no SDK to build); runtime errors possible on first launch — user will report if any.
- Whether frontend needs any updates beyond currency display is unconfirmed.
- Exact frontend framework/structure is not yet inspected.