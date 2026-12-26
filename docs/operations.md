# Эксплуатация и запуск WebLanding

> Целевая площадка развёртывания пока не определена: документируется локальный/тестовый запуск. Production-раздел содержит только общие рекомендации, не привязанные к конкретному хостингу.

## 1. Требования

- **.NET SDK 10.0** (проект нацелен на `net10.0`).
- Для PostgreSQL-варианта — доступный сервер PostgreSQL.
- Для работы с миграциями EF — локальный tool `dotnet-ef` из `.config/dotnet-tools.json` в корне репозитория (версия 10.0.16; восстанавливается `dotnet tool restore`).

## 2. Локальный/тестовый запуск

```powershell
dotnet restore
dotnet tool restore        # при необходимости работы с EF-миграциями
dotnet build
dotnet run --project WebLanding
```

Профили из `WebLanding/Properties/launchSettings.json`:

| Профиль | Адреса | Окружение |
| --- | --- | --- |
| `http` | `http://localhost:5179` | `Development` |
| `https` | `https://localhost:7275`; `http://localhost:5179` | `Development` |

Точки входа:
- Лендинг: `http://localhost:5179/`
- Политика конфиденциальности: `/Home/Privacy`
- Вход в админку: `/Account/Login` (или `/Admin` → редирект на вход)
- После входа: `/AdminLeads`

При первом запуске `Program.cs` создаёт scope и вызывает `DbInitializer.InitializeAsync`, который создаёт/обновляет БД, сидирует демо-данные и администратора.

### Автоматические тесты

```powershell
dotnet test WebLanding.slnx
```

Проект `WebLanding.Tests` (xUnit + `WebApplicationFactory`) поднимает приложение в памяти для каждого теста с временной SQLite-БД и отдельным каталогом ключей Data Protection; реальная `weblanding.db` не затрагивается. Проверяются:
- `POST /api/booking`: валидная заявка сохраняется в `LeadRequests` и возвращает `id`; невалидная форма — `400` без записи; заполненный honeypot — `200 { id: 0 }` без записи;
- аутентификация: `/AdminLeads` без входа редиректит на `/Account/Login`; вход с верным паролем открывает админку, выход завершает сессию; неверный пароль показывает ошибку;
- админка: `/AdminSettings` шифрует токен (`dp:v1:` в БД) и не выводит его в HTML; `SaveService` оставляет единственную приоритетную услугу; `/AdminContent/SavePrivacyPolicy` сохраняет политику и подставляет токены `{{brand}}`/`{{extra_field_label}}`/`{{contacts}}` с HTML-кодированием;
- очередь и кэш: pending-заявка в БД обрабатывается `NotificationBackgroundService`, заявка booking помечается `NotificationProcessedAtUtc`; `LandingCacheService` подхватывает изменение `SiteSettings.CacheVersion` в БД, а POST в админке увеличивает версию;
- подписи: `/AdminContent/SaveCaptions` сохраняет подписи контактного блока, текст ссылки на политику и подпись/URL разработчика, которые отображаются на лендинге из `SiteSettings`.

CI (`.github/workflows/ci.yml`) выполняет `restore`, `build` и `test` для push в `main` и pull request.

### Учётная запись администратора

- Логин по умолчанию — `admin` (`AdminDefaults:Username` в `WebLanding/appsettings.json`). Пароля по умолчанию в репозитории нет: `AdminDefaults:Password` исключён из `appsettings.json` и `appsettings.Development.json`.
- Задайте пароль перед первым запуском одним из способов:
  - переменная окружения `AdminDefaults__Password` (в PowerShell: `$env:AdminDefaults__Password = "<пароль>"`; в production — переменная окружения хостинга);
  - User Secrets (только Development; в `WebLanding.csproj` задан `UserSecretsId`): `dotnet user-secrets set "AdminDefaults:Password" "<пароль>" --project WebLanding`.
- Если `AdminDefaults:Password` не задан, `DbInitializer` генерирует случайный временный пароль, сохраняет его с `MustChangePassword = true` и пишет предупреждение в лог (`AdminDefaults:Password не задан. Сгенерирован временный пароль ...`). После входа с временным паролем доступна только `/AdminSettings`; смените пароль в разделе «Безопасность» — без смены остальные разделы админки перенаправляют обратно в настройки.
- Администратор создаётся только если таблица `AdminUsers` пуста. **Смените пароль после первого входа** в `/AdminSettings`.
- Ограничение входа: 5 попыток в минуту с IP.

## 3. Конфигурация (`WebLanding/appsettings.json`)

| Ключ | По умолчанию | Назначение |
| --- | --- | --- |
| `DatabaseProvider` | `Sqlite` | Провайдер БД: `Sqlite` или `PostgreSQL` (регистронезависимо) |
| `ConnectionStrings:Sqlite` | `Data Source=weblanding.db` | Строка подключения SQLite; файл создаётся в рабочем каталоге приложения (`WebLanding/weblanding.db` при запуске `dotnet run --project WebLanding`) |
| `ConnectionStrings:PostgreSQL` | `Host=localhost;Port=5432;Database=weblanding;Username=postgres;Password=postgres` | Строка подключения PostgreSQL |
| `AdminDefaults:Username` | `admin` | Логин создаваемого администратора (только при первом сидировании) |
| `AdminDefaults:Password` | не задан | Пароль создаваемого администратора; в `appsettings*.json` отсутствует, задаётся через `AdminDefaults__Password` или User Secrets (только при первом сидировании); если не задан — генерируется временный с `MustChangePassword = true` |
| `TimeZoneId` | `Europe/Moscow` | Часовой пояс отображения времени заявок; при ненайденном ID используются `Europe/Moscow`, `Russian Standard Time`, затем фиксированный UTC+3 |
| `DataProtection:KeysPath` | не задан | Каталог хранения ключей ASP.NET Core Data Protection (шифрование токенов ботов); пусто — стандартный key ring в профиле пользователя (`%LOCALAPPDATA%\ASP.NET\DataProtection-Keys` / `~/.aspnet/DataProtection-Keys`); для production задавать постоянный каталог/том и бэкапить |
| `Logging:LogLevel:*` | `Default=Information`, `Microsoft.AspNetCore=Warning` | Уровни логирования |
| `AllowedHosts` | `*` | Стандартная настройка ASP.NET Core |

Провайдер выбирается в `Program.cs`: при `PostgreSQL` используется `UseNpgsql`, иначе `UseSqlite`. Пароль администратора в репозитории не хранится (переменная окружения/User Secrets или временный сгенерированный); токены ботов хранятся в БД зашифрованными через ASP.NET Core Data Protection (`ITokenProtector`, префикс `dp:v1:`), ключи — стандартный key ring или `DataProtection:KeysPath` (см. ADR 0008).

## 4. База данных

### 4.1. Инициализация при старте

- **SQLite:** `Database.MigrateAsync()` применяет EF-миграции из `WebLanding/Migrations/` (создаёт 10 таблиц и индексы, последующие миграции обновляют схему и снапшот модели: `AddAdminMustChangePassword`, `ExpandBotTokenColumns`, `AddSingletonAndFeaturedConstraints`, `AddDbNotificationQueueAndCacheVersion`, `AddPrivacyPolicyContent`, `AddPublicCaptions`, `RemoveWebsiteFields`, `MergeWhyTitle`, `MergeFaqAndReviewsTitles`); затем `DbInitializer` выполняет идемпотентные доработки старых SQLite-БД (`EnsureSecurityStampAndIndexesAsync`, объединение устаревших колонок `SiteSettings`), сидирование, `EnsurePrivacyPolicyContentAsync`/`EnsureContactCaptionDefaultsAsync` (заполняют пустые поля политики и подписей значениями по умолчанию) и `EncryptLegacyBotTokensAsync` (шифрует устаревшие открытые токены ботов).
- **PostgreSQL:** `Database.MigrateAsync()` через `PostgreSqlAppDbContext` применяет EF-миграции из `WebLanding/Migrations/PostgreSql/` (`InitialCreate`, `AddPostgreSqlNotificationQueueAndCacheVersion`, `AddPostgreSqlPrivacyPolicyContent`, `AddPostgreSqlPublicCaptions`, `AddPostgreSqlRemoveWebsiteFields`, `AddPostgreSqlMergeWhyTitle`, `AddPostgreSqlMergeFaqAndReviewsTitles`); ручные PostgreSQL-доработки в `DbInitializer` удалены. Для существующей PostgreSQL-БД без истории миграций `BaselineLegacyPostgreSqlAsync` создаёт `__EFMigrationsHistory` и помечает первую миграцию как применённую (baseline), после чего применяются последующие. Затем — сидирование, `EnsurePrivacyPolicyContentAsync`/`EnsureContactCaptionDefaultsAsync` и шифрование legacy-токенов.

- **Очередь уведомлений и кэш:** очередь уведомлений хранится в outbox-полях `LeadRequests` (`NotificationProcessedAtUtc`, `NotificationAttempts`, `NotificationNextAttemptAtUtc`, `NotificationLockedUntilUtc`); `NotificationBackgroundService` опрашивает БД каждые 2 с, захватывает до 10 заявок атомарным `UPDATE` с условиями (блокировка 30 с, до 2 попыток с паузой 2 с). `LandingCacheService` перед отдачей `IMemoryCache` сверяет `SiteSettings.CacheVersion` в БД; `Invalidate()` после POST в админке увеличивает `CacheVersion` в БД и сбрасывает локальный ключ.
- **Ограничения PostgreSQL-совместимости:** запросы очереди и обновление `CacheVersion` используют `ExecuteUpdate`/`ExecuteSqlRaw`, совместимые с SQLite и PostgreSQL; ошибки доставки логируются и не блокируют обработку следующих заявок.

Файл SQLite `*.db` (а также `-shm`, `-wal`, `*.sqlite`, `*.sqlite3`) исключён из Git в корневом `.gitignore`.

### 4.2. Переключение на PostgreSQL

1. Создать базу и пользователя в PostgreSQL.
2. Задать строку подключения `ConnectionStrings:PostgreSQL` (например, через переменные окружения `ConnectionStrings__PostgreSQL` или `appsettings.Production.json`).
3. Установить `DatabaseProvider` = `PostgreSQL`.
4. Запустить приложение — `MigrateAsync` применит миграции `WebLanding/Migrations/PostgreSql/` (создаст таблицы и ограничения), `DbInitializer` выполнит сидирование и шифрование legacy-токенов.

Ограничения:
- Для существующей PostgreSQL-БД, созданной ранее через `EnsureCreatedAsync` без истории миграций, выполняется baseline первой миграции; предполагается, что её схема соответствует текущей модели. Если схема старше (не хватает колонок/ограничений), базу нужно обновить вручную или пересоздать.
- Данные из SQLite в PostgreSQL приложением не переносятся.

### 4.3. Добавление EF-миграций

Команды выполняются из корня репозитория (где находится манифест `.config/dotnet-tools.json`):

```powershell
dotnet tool restore

# SQLite
dotnet ef migrations add <Name> --context AppDbContext --project WebLanding

# PostgreSQL
dotnet ef migrations add <Name> --context PostgreSqlAppDbContext --project WebLanding --output-dir Migrations/PostgreSql
```

Миграция применится автоматически при следующем старте приложения для соответствующего провайдера. Изменения схемы нужно выпускать двумя миграциями (SQLite и PostgreSQL); ручные доработки для PostgreSQL не требуются. Design-time команды используют фабрики `AppDbContextFactory` (SQLite) и `PostgreSqlAppDbContextFactory` (PostgreSQL) и не зависят от выбранного в `appsettings.json` провайдера.

### 4.4. Бэкапы

- **SQLite:** копировать файл `weblanding.db` (лучше при остановленном приложении или через `sqlite3 .backup`, чтобы не поймать незавершённую транзакцию WAL).
- **PostgreSQL:** `pg_dump` базы `weblanding`.
- **Изображения:** отдельно копировать каталог `WebLanding/wwwroot/uploads/`.
- **Ключи Data Protection:** сохранять key ring, которым зашифрованы токены ботов: каталог `DataProtection:KeysPath` (если задан) или стандартный каталог профиля процесса (`%LOCALAPPDATA%\ASP.NET\DataProtection-Keys` на Windows, `~/.aspnet/DataProtection-Keys` на Linux). Без этих ключей сохранённые токены не расшифруются — их придётся ввести заново; ключи не хранить в Git и публичных каталогах.
- БД хранит пути к изображениям (`/uploads/...`), поэтому БД и `uploads` нужно бэкапить согласованно.

## 5. Загруженные изображения

- Каталог: `WebLanding/wwwroot/uploads/` (создаётся при первой загрузке; исключён из Git).
- Имена: `{Guid:N}{ext}`; путь в БД: `/uploads/{fileName}`.
- Ограничения: `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif`; размер до 10 МБ; проверка сигнатуры файла.
- Старые файлы при замене не удаляются; в `/AdminSettings` отображается количество файлов/размер и доступна очистка неиспользуемых (`CleanupUnusedUploads`): удаляется всё, что лежит в `wwwroot/uploads`, но не упоминается в `SiteSettings` (`HeroImagePath`, `AboutMainImagePath`, `AboutSmallImagePath`), `Services.ImagePath`, `GalleryPhotos.ImagePath`.
- При переносе на другую машину/в контейнер каталог `uploads` нужно сохранять/монтировать как постоянный том; иначе изображения, загруженные через админку, пропадут.

## 6. Логи и диагностика

- Логи пишутся стандартным `ILogger` ASP.NET Core в консоль/вывод процесса. Уровни — в секции `Logging`.
- Ошибки отправки логируются (`TelegramNotificationService`, `VkNotificationService`, `NotificationBackgroundService`); до 2 попыток с паузой 2 с, при неуспешном результате хотя бы одного включённого канала или исключении повторяется отправка всех включённых каналов (уже доставленное в один канал уведомление может прийти повторно). Очередь хранится в outbox-полях `LeadRequests` и переживает перезапуск; захват строк атомарный (`ExecuteUpdate` с блокировкой 30 с), поэтому несколько экземпляров не дублируют обработку. На сохранение заявки ошибки не влияют. При ошибке расшифровки токена `TokenProtector` пишет предупреждение, а канал считается незаполненным и пропускается (в настройках показывается ошибка расшифровки).
- Токены не попадают в логи и сообщения об ошибках: HTTP-логи клиента `TelegramBot` отключены (`RemoveAllLoggers`, иначе токен из URL попадает в лог), в `TelegramNotificationService`/`VkNotificationService` токен маскируется (`***`) в логах, ответах API и текстах ошибок.
- Тестовые кнопки в `/AdminSettings` доступны при заполненных токене и ID получателя/чата и работают независимо от флагов `TelegramEnabled`/`VkEnabled`: флаги управляют только фоновыми уведомлениями о новых заявках. Кнопки показывают результат или текст ошибки API.
- Отдельного health-check endpoint нет.

## 7. Production-рекомендации (без привязки к площадке)

- Работать только по HTTPS; за reverse proxy сохранять `UseForwardedHeaders` и передавать `X-Forwarded-For`/`X-Forwarded-Proto`.
- Не записывать пароль администратора в файлы конфигурации: передавать через переменные окружения (`AdminDefaults__Password`, `ConnectionStrings__PostgreSQL` и т. п.) или User Secrets, либо использовать сгенерированный временный пароль с обязательной сменой при первом входе; сменить пароль после первого входа.
- Задать постоянный каталог ключей Data Protection (`DataProtection:KeysPath`, вне контейнера и репозитория), ограничить к нему доступ и бэкапить его вместе с БД: потеря ключей делает сохранённые токены ботов нерасшифровываемыми, их придётся ввести заново.
- Ограничить доступ к файлам конфигурации и каталогу БД; настроить бэкапы БД и `wwwroot/uploads`.
- Учитывать `SecurePolicy` auth-cookie: в Development используется `SameAsRequest` (локальный HTTP), вне Development — `Always` (cookie только с флагом `Secure`). За HTTPS-прокси обязательно передавать корректный `X-Forwarded-Proto: https`, иначе приложение будет считать запрос HTTP.
- Больше не требуется закреплять single-instance: кэш лендинга инвалидируется через `SiteSettings.CacheVersion` в БД, очередь уведомлений хранится в outbox-полях `LeadRequests` с атомарным захватом (блокировка 30 с, до 2 попыток), поэтому несколько экземпляров приложения могут работать с общей БД; при росте нагрузки учитывать дополнительный запрос `CacheVersion` на каждый запрос лендинга и polling БД раз в 2 с.
- Проверить права записи процесса на `wwwroot/uploads` и каталог файла SQLite (при использовании SQLite).
