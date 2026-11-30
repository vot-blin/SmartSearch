# SmartSearch

Фронтенд на Vue и API на ASP.NET Core 8 в одном репозитории. PostgreSQL хранит пользователей и товары, Qdrant — поисковые векторы, DeepSeek разбирает запросы умного поиска.

## Структура проекта

- `frontend/` — приложение Vue, клиент API, компоненты, страницы и хранилища состояния.
- `backend/` — приложение ASP.NET Core, контроллеры, сервисы и модели данных.
- `docker-compose.yml` — конфигурация контейнеров PostgreSQL, Qdrant и API.

## Требования

Для фронтенда нужны Node.js 22.12 или новее и npm. Для запуска в контейнерах нужен Docker с Compose v2. Для локальной сборки бэкенда нужен .NET SDK 8 либо совместимый более новый SDK и среда выполнения ASP.NET Core 8.

## Запуск фронтенда

Из корня репозитория:

```powershell
cd frontend
npm ci
npm run dev
```

Откройте [фронтенд](http://localhost:5173/). По умолчанию он обращается к API по адресу `http://localhost:5233/api`. Если API запущен по другому адресу, задайте `VITE_API_URL` в `frontend/.env.local` вместе с суффиксом `/api` и перезапустите Vite. Ключ DeepSeek храните в настройках бэкенда.

## Запуск бэкенда в Docker

Запустите Docker Desktop и выполните из корня репозитория:

```powershell
docker compose up -d --build
```

Чтобы включить разбор запросов через DeepSeek, создайте в корне репозитория игнорируемый Git файл `.env.local` и добавьте в него ключ:

```dotenv
DeepSeek_API_KEY=ваш_ключ
```

Для запуска с этим файлом выполните:

```powershell
docker compose --env-file .env.local up -d --build
```

Без ключа умный поиск использует резервный разбор. API доступен на порту 5233, PostgreSQL — на 5432, Qdrant — на 6333 и 6334. Фронтенд запускается отдельно.

При старте API подготавливает схему PostgreSQL, при необходимости импортирует 2 000 товаров из `backend/amazon_products_2000.json` и подготавливает поисковый индекс. При первой замене заполненного каталога старые записи копируются в таблицу `ProductsBeforeAmazonCatalog`.

Имя проекта Compose явно задано как `smartsearch`: это сохраняет прежнее имя, которое по умолчанию определялось по каталогу `SmartSearch/`. Существующие тома сохраняют имена `smartsearch_postgres_data` и `smartsearch_qdrant_data`. Если ранее вы использовали `docker compose -p ...` или `COMPOSE_PROJECT_NAME`, продолжайте использовать то же имя проекта. Не выполняйте `docker compose down -v`, если нужно сохранить содержимое базы данных.

## Локальный запуск бэкенда

Из корня репозитория запустите только инфраструктуру:

```powershell
docker compose up -d postgres qdrant
```

Если контейнер API уже занимает порт 5233, остановите сервис командой `docker compose stop api` с тем же именем проекта Compose. Затем из корня репозитория соберите бэкенд и перейдите в папку сборки:

```powershell
Set-Location backend
dotnet build
Set-Location bin/Debug/net8.0
```

Для проверки DeepSeek можно ввести ключ в текущем сеансе PowerShell:

```powershell
$key = Read-Host "Ключ DeepSeek" -AsSecureString
$env:DeepSeek__ApiKey = [System.Net.NetworkCredential]::new("", $key).Password
```

Запустите API из папки сборки, чтобы он использовал переменные текущего сеанса и настройки из `appsettings.json` в этой папке:

```powershell
dotnet SmartSearch.dll --urls http://localhost:5233
```

Профиль запуска IDE использует порты 30086 (HTTPS) и 30087 (HTTP). Для такого запуска укажите соответствующий адрес с суффиксом `/api` в `VITE_API_URL`.

Строки подключения и настройки JWT сохраняют прежние значения для разработки. Для своего окружения переопределите их переменными конфигурации, например `ConnectionStrings__DefaultConnection` и `Jwt__Secret`.

## Фильтры каталога

`GET /api/products/subcategories` возвращает дерево подкатегорий с русскими названиями (`name`), исходными значениями (`value`) и количеством товаров (`count`). Чтобы получить одну ветку, передайте название категории в `category`.

`GET /api/products/search` принимает `category`, `subCategory`, `subCategory1`–`subCategory3`, `minPrice`, `maxPrice`, `minRating` (от 0 до 5) и `minRatingsCount`. `subCategory` ищет по части названия на любом уровне. Для точного выбора из дерева передайте `value` на соответствующем уровне. Точный фильтр также принимает русское название. Границы цены указываются в USD.

## Проверка

```powershell
# Из frontend/
npm run build
# Из backend/
dotnet build
# Из корня репозитория
docker compose config --quiet
```

При запуске через `.env.local` конфигурацию можно проверить командой `docker compose --env-file .env.local config --quiet`.

После запуска откройте [каталог через API](http://localhost:5233/api/products?pageSize=1) и [проверку поискового индекса](http://localhost:5233/api/vector/health). Для текущего датасета `total` и `pointsCount` должны быть равны 2 000. Во фронтенде проверьте каталог, карточку товара, поиск по названию и фильтр рейтинга. Для проверки умного поиска войдите в аккаунт и выполните запрос «очки Джона Леннона» с настроенным ключом DeepSeek.
