# Архитектура WebLanding

> Технический обзор текущей реализации. Требования — в `SPEC.md`, модель данных — в `data-model.md`, маршруты админки — в `admin-panel.md`, решения — в `docs/adr/`.

## 1. Общая схема

```mermaid
flowchart LR
    V["Посетитель<br/>браузер"] -->|"GET /, GET /Home/Privacy"| WEB["ASP.NET Core MVC<br/>(WebLanding)"]
    A["Администратор<br/>браузер"] -->|"/Account/Login, /Admin*"| WEB

    subgraph APP["WebLanding (процесс; допускается несколько экземпляров)"]
        WEB --> CTRL["Controllers<br/>Home, Account, Admin*"]
        CTRL --> CACHE["LandingCacheService<br/>IMemoryCache + CacheVersion в БД"]
        CTRL --> DB[("AppDbContext<br/>SQLite / PostgreSQL")]
        CTRL --> IMG["ImageStorageService"]
        DB --> BG["NotificationBackgroundService<br/>(HostedService, polling БД)"]
        BG --> NOTIFY["NotificationService"]
        NOTIFY --> DB
        CTRL --> VIEWS["Razor Views<br/>+ landing.js / content.js"]
    end

    WEB -->|"POST /api/booking"| CTRL
    WEB -->|"POST /AdminContent/UploadImage"| IMG
    IMG --> FILES["wwwroot/uploads<br/>(диск)"]
    FILES -.->|"статика"| V
    NOTIFY -->|"HTTPS POST"| TG["Telegram Bot API"]
    NOTIFY -->|"HTTPS POST"| VK["VK API"]
```

ASP.NET Core MVC без SPA и отдельной сборки фронтенда: страницы рендерятся Razor-представлениями, интерактивность — Vanilla JS в `wwwroot/js/landing.js` и `wwwroot/js/content.js`. Допускается несколько экземпляров приложения с общей БД: очередь уведомлений (outbox-поля `LeadRequests`) и версия кэша (`SiteSettings.CacheVersion`) хранятся в БД и разделяются между процессами.

## 2. Слои и каталоги

| Слой | Каталог | Содержимое |
| --- | --- | --- |
| Точка входа и DI | `WebLanding/Program.cs` | Регистрация сервисов, аутентификация, rate limiter, БД, middleware, статика |
| Контроллеры | `WebLanding/Controllers/` | `HomeController`, `AccountController`, `AdminController` (редиректы), `AdminBaseController`, `AdminLeadsController`, `AdminSettingsController`, `AdminContentController` |
| Данные | `WebLanding/Data/` | `AppDbContext` (+ `AppDbContextFactory`), `PostgreSqlAppDbContext` (+ `PostgreSqlAppDbContextFactory`), `DbInitializer`; миграции в `WebLanding/Migrations/` (SQLite) и `WebLanding/Migrations/PostgreSql/` (PostgreSQL) |
| Модели БД | `WebLanding/Models/` | 10 сущностей (`SiteSettings`, `StatItem`, `ServiceItem`, `GalleryPhoto`, `AdvantageItem`, `FaqItem`, `ReviewItem`, `LeadRequest`, `AdminUser`, `SocialLink`) |
| ViewModel | `WebLanding/ViewModel/` | Модели лендинга (`LandingPageViewModel`, ...), формы (`BookingFormViewModel`, `LoginViewModel`, `ChangePasswordViewModel`), модели разделов админки (`Admin*ViewModel`) |
| Сервисы | `WebLanding/Services/` | Кэш, уведомления и очередь, изображения, время, `AdminAuthHelper` |
| Представления | `WebLanding/Views/` | `Home`, `Account`, `AdminLeads`, `AdminSettings`, `AdminContent`, `Shared` (`_AdminLayout`, `Error`) |
| Клиент | `WebLanding/wwwroot/` | `css/fonts.css`, `css/landing.css`, `css/admin.css`, `js/landing.js`, `js/content.js`, `fonts/` (Manrope, DM Sans woff2), `img/`, `uploads/` |
| Тесты и CI | `WebLanding.Tests/`, `.github/workflows/ci.yml` | xUnit + `WebApplicationFactory` (временная SQLite-БД и ключи Data Protection на тест), GitHub Actions restore/build/test |

> Все представления задают `Layout` явно (`null` для публичных страниц, входа и ошибок; `_AdminLayout` для админки). Остатки стандартного шаблона MVC (`_Layout.cshtml`, `_ViewStart.cshtml`, `_ValidationScriptsPartial.cshtml`, `site.css`, `site.js`) удалены, TD-07 закрыт.
>
> Шрифты Manrope (cyrillic + latin) и DM Sans (latin + latin-ext) подключены локально через `css/fonts.css` и `wwwroot/fonts/*.woff2`; страницы лендинга, политики, входа, ошибок и админки не обращаются к Google Fonts. `favicon.ico` подключён во всех головах страниц, на лендинге дополнительно выведены `canonical` и Open Graph.

## 3. Компоненты

### 3.1. Контроллеры

- **`HomeController`**
  - `Index()` — получает `LandingPageViewModel` через `ILandingCacheService.GetOrCreateAsync(BuildLandingModelAsync)`.
  - `SubmitBooking(BookingFormViewModel form)` — `POST /api/booking`, `[ValidateAntiForgeryToken]`, `[EnableRateLimiting("booking")]`; проверяет honeypot, `ModelState`, сохраняет `LeadRequest` с pending-полями уведомления (outbox в БД) и возвращает JSON; отправку выполняет `NotificationBackgroundService`.
  - `Privacy()` — рендерит `Views/Home/Privacy.cshtml` с настройками сайта (тоже через кэш): заголовок `PrivacyPolicyTitle` и HTML `PrivacyPolicyHtml`, отрендеренный `PrivacyPolicyContent` с токенами `{{brand}}`/`{{extra_field_label}}`/`{{contacts}}`.
  - `Error(int? statusCode)` — русскоязычная страница ошибки: `statusCode` из `UseStatusCodePagesWithReExecute` (404 и др.) или 500 по умолчанию; `ErrorViewModel.StatusCode` управляет текстом/кодом, `Views/Shared/Error.cshtml` подключает `landing.css` и использует `Layout = null`.
- **`AccountController`**
  - `Login` (GET/POST), `Logout` (POST). Вход сверяет логин и пароль с `AdminUsers` (открытый текст, см. ADR 0007), создаёт cookie через `AdminAuthHelper.SignInAdminAsync`; поддерживает локальный `ReturnUrl` и `RememberMe`. При `MustChangePassword = true` после входа перенаправляет на `/AdminSettings` (до смены пароля остальные разделы админки недоступны). POST входа ограничен политикой `login`.
- **`AdminController`** — `[Authorize]`, только `GET`-редиректы совместимости: `Index → AdminLeads/Index`, `Settings → AdminSettings/Index`, `Content → AdminContent/Brand`.
- **`AdminBaseController`** — абстрактный `[Authorize]`-контроллер: в `OnActionExecuting` при claim `MustChangePassword = "true"` перенаправляет любой раздел, кроме `AdminSettings`, на `/AdminSettings` с `TempData["AdminError"]`; в `OnActionExecuted` вызывает `ILandingCacheService.Invalidate()` при любом `POST`, если `InvalidateLandingCacheOnPost = true` (по умолчанию) — увеличивается `SiteSettings.CacheVersion` в БД и сбрасывается локальный ключ; `AdminLeadsController` переопределяет в `false`. Также содержит `SetFirstModelError`.
- **`AdminLeadsController`** — `/AdminLeads`: список/фильтр/пагинация, смена статуса, удаление.
- **`AdminSettingsController`** — `/AdminSettings`: уведомления Telegram/ВК (токены шифруются и не выводятся в HTML), тестовые отправки, смена пароля, статистика и очистка загрузок.
- **`AdminContentController`** — `/AdminContent/*`: 10 разделов контента и `UploadImage`; `SaveService` в транзакции гарантирует единственность приоритетной услуги (уникальный фильтруемый индекс `IX_Services_IsFeatured_True`), `SiteSettings` защищён CHECK `CK_SiteSettings_Singleton` (`Id = 1`).

### 3.2. Сервисы (DI в `Program.cs`)

| Регистрация | Интерфейс / класс | Назначение |
| --- | --- | --- |
| Singleton | `IAppTimeService` / `AppTimeService` | Перевод UTC в часовой пояс `TimeZoneId` (fallback: `Europe/Moscow`, `Russian Standard Time`, фиксированный UTC+3) |
| Singleton | `ILandingCacheService` / `LandingCacheService` | Кэш `LandingPageViewModel` в `IMemoryCache` с проверкой `SiteSettings.CacheVersion` из БД; `Invalidate()` увеличивает версию в БД и сбрасывает локальный ключ |
| Singleton | `ITokenProtector` / `TokenProtector` | Шифрование/расшифровка токенов ботов (ASP.NET Core Data Protection, префикс `dp:v1:`) |
| HostedService | `NotificationBackgroundService` | Polling БД-очереди (outbox-поля `LeadRequests`) раз в 2 с, атомарный захват до 10 заявок (`ExecuteUpdate`, блокировка 30 с) и вызов `INotificationService`; до 2 попыток с паузой 2 с при неуспешном `NotificationResult` или исключении |
| Scoped | `IImageStorageService` / `ImageStorageService` | Валидация, сохранение, статистика и очистка изображений в `wwwroot/uploads` |
| Scoped | `ITelegramNotificationService` / `TelegramNotificationService` | Telegram Bot API `sendMessage` |
| Scoped | `IVkNotificationService` / `VkNotificationService` | VK API `messages.send` |
| Scoped | `INotificationService` / `NotificationService` | Формирование текста заявки и отправка во включённые каналы |
| Named HttpClient | `"TelegramBot"`, `"VkBot"` | Таймаут 10 с каждый |
| Scoped | `AppDbContext` | EF Core, провайдер по `DatabaseProvider` |

`AdminAuthHelper` — статический helper для создания claims (включая `MustChangePassword`) и cookie-сессии. `PrivacyPolicyContent` — статический helper HTML политики конфиденциальности по умолчанию и подстановки токенов `{{brand}}`, `{{extra_field_label}}`, `{{contacts}}` с HTML-кодированием значений.

## 4. Потоки

### 4.1. Главная страница лендинга

```mermaid
sequenceDiagram
    participant B as Браузер
    participant HC as HomeController
    participant C as LandingCacheService
    participant DB as AppDbContext
    B->>HC: GET /
    HC->>C: GetOrCreateAsync(BuildLandingModelAsync)
    C->>DB: SELECT SiteSettings.CacheVersion
    DB-->>C: версия
    alt в IMemoryCache есть модель с актуальной версией
        C-->>HC: закэшированная модель
    else кэша нет или версия устарела
        C->>C: SemaphoreSlim.WaitAsync()
        C->>C: повторная проверка версии и кэша
        C->>DB: запросы SiteSettings, StatItems, Services, GalleryPhotos, Advantages, Faqs, Reviews, SocialLinks(IsActive && Url != "")
        DB-->>C: данные
        C->>C: cache.Set(model + CacheVersion, AbsoluteExpiration = 30 мин)
        C-->>HC: модель
    end
    HC-->>B: Razor Index.cshtml
```

- Кэш хранит модель `LandingPageViewModel` вместе с номером `SiteSettings.CacheVersion`; перед отдачей каждый экземпляр сверяет версию в БД; `SemaphoreSlim` защищает от cache stampede.
- `Invalidate()` увеличивает `SiteSettings.CacheVersion` в БД и удаляет локальный ключ; вызывается из `AdminBaseController` после `POST` в `AdminContentController` и `AdminSettingsController`. Другие экземпляры увидят новую версию на следующем запросе; изменения заявок (`AdminLeadsController`) кэш не сбрасывают.

### 4.2. Отправка заявки и уведомления

```mermaid
sequenceDiagram
    participant B as Браузер (landing.js)
    participant HC as HomeController
    participant DB as AppDbContext
    participant BG as NotificationBackgroundService
    participant NS as NotificationService
    participant API as Telegram / VK API
    B->>HC: POST /api/booking (FormData + CSRF)
    Note over HC: Rate limit "booking" 3/мин с IP
    alt honeypot Website заполнен
        HC-->>B: 200 { success: true, id: 0 }
    else ModelState невалиден
        HC-->>B: 400 { success: false, message }
    else валидно
        HC->>DB: INSERT LeadRequest (Status=New, CreatedAtUtc=UTC, NotificationProcessedAtUtc=NULL)
        HC-->>B: 200 { success: true, id }
        Note over B: form.reset(), закрытие модалки, toast
    end
    loop polling каждые 2 с
        BG->>DB: SELECT pending LeadRequests (processed IS NULL, срок/блокировка истекли)
        BG->>DB: атомарный UPDATE: LockedUntilUtc=now+30с, Attempts+1
        BG->>NS: NotifyNewLeadAsync(lead)
        NS->>DB: SiteSettings
        NS->>API: параллельно включённым и заполненным каналам (timeout 10 с)
        alt успех
            BG->>DB: NotificationProcessedAtUtc=now, LockedUntilUtc=NULL
        else ошибка и попыток < 2
            BG->>DB: LockedUntilUtc=NULL, NextAttemptAtUtc=now+2с
        else ошибок >= 2
            BG->>DB: NotificationProcessedAtUtc=now, LockedUntilUtc=NULL
        end
    end
```

- Очередь уведомлений хранится в БД (outbox-поля `LeadRequests`): необработанные заявки переживают перезапуск; атомарный захват через `ExecuteUpdate` с 30-секундной блокировкой не даёт нескольким экземплярам обработать одну заявку повторно; при удалении заявки её pending-уведомление исчезает. При миграции старые заявки помечаются обработанными.
- `NotificationService.NotifyNewLeadAsync` возвращает `NotificationResult(false, ...)`, если хотя бы один включённый канал не доставил сообщение; исключения инфраструктуры не перехватываются. `NotificationBackgroundService` повторяет попытку при неуспешном результате или исключении, повторяя отправку по всем включённым каналам (возможен дубль в уже успешный канал).
- Тестовые отправки в `/AdminSettings` выполняются синхронно и напрямую вызывают `ITelegramNotificationService` / `IVkNotificationService`; результат `NotificationResult` используется контроллером для выбора строки в `TempData["AdminMessage"]` / `TempData["AdminError"]`.

### 4.3. Изменение контента в админке

1. Администратор отправляет `POST`-форму Razor с антифоржери-токеном.
2. Контроллер (`AdminContentController` / `AdminSettingsController`) сохраняет изменения в БД, пишет `TempData["AdminMessage"]` и делает `RedirectToAction`.
3. `AdminBaseController.OnActionExecuted` после выполнения действия сбрасывает кэш лендинга (`ILandingCacheService.Invalidate()`): увеличивает `SiteSettings.CacheVersion` в БД и удаляет локальный ключ.
4. Следующий `GET /` на любом экземпляре видит новую `CacheVersion` и пересобирает `LandingPageViewModel` из БД.

### 4.4. Загрузка изображения

1. `content.js` по клику на `[data-upload-button]` собирает `FormData`: `__RequestVerificationToken` из первого токена на странице, `target`, `id`, `file` и поля `[data-upload-field]` (например, `altText`, `sortOrder`).
2. `POST /AdminContent/UploadImage` → `ImageStorageService.ValidateImageAsync`: не пустой, ≤ 10 МБ, расширение из `.jpg/.jpeg/.png/.webp/.gif`, сигнатура (JPEG `FF D8 FF`, PNG, GIF `GIF8`, WEBP `RIFF....WEBP`).
3. `SaveUploadedImageAsync` создаёт `wwwroot/uploads/` при необходимости, сохраняет файл под `{Guid:N}{ext}` и возвращает путь `/uploads/{fileName}`.
4. Контроллер обновляет соответствующее поле БД:
   - `hero` / `aboutMain` / `aboutSmall` — поля `SiteSettings`;
   - `service` — `Services.ImagePath` по `id`;
   - `gallery` с `id = 0` — добавляет `GalleryPhoto` (и `TempData` сообщение) и возвращает `reload = true`; с `id != 0` — заменяет `GalleryPhotos.ImagePath`.
5. Ответ JSON `{ ok, path, reload, message }`; `content.js` обновляет превью или перезагружает страницу при `reload = true`.
6. `AdminBaseController` увеличивает `SiteSettings.CacheVersion` в БД и сбрасывает локальный кэш лендинга после POST.

### 4.5. Отображение изображений

- `app.UseStaticFiles()` без опций отдаёт любые физические файлы из `wwwroot` (включая `wwwroot/uploads` и `wwwroot/fonts`), затем `app.MapStaticAssets()` обслуживает остальную статику приложения.
- Старые файлы при замене не удаляются. `CleanupUnusedUploadsAsync` собирает используемые имена файлов из `SiteSettings.HeroImagePath`, `AboutMainImagePath`, `AboutSmallImagePath`, `Services.ImagePath`, `GalleryPhotos.ImagePath` (только пути, начинающиеся с `/uploads/`) и удаляет из `wwwroot/uploads` всё остальное.

## 5. Безопасность

| Механизм | Реализация |
| --- | --- |
| Аутентификация | Cookie `CookieAuthenticationDefaults`, срок 7 дней, `SlidingExpiration`, `HttpOnly`, `SameSite=Lax`, `SecurePolicy`: `SameAsRequest` в Development, `Always` вне Development |
| Claims | `NameIdentifier` (Id), `Name` (Username), `Role=Admin`, `SecurityStamp`, `MustChangePassword` |
| Проверка сессии | `OnValidatePrincipal` сверяет `SecurityStamp` из cookie с БД; при несовпадении отклоняет principal и выполняет `SignOutAsync` |
| Смена пароля | `AdminSettings/ChangePassword` проверяет текущий пароль, требует отличия нового от текущего, обновляет `Password`, сбрасывает `MustChangePassword`, генерирует новый `SecurityStamp` и переавторизует текущую сессию |
| Rate limiting | `booking` — 3/мин с IP (`/api/*` → `429` JSON); `login` — 5/мин с IP (`/Account/Login` → редирект с `rateLimited=1`) |
| CSRF | `[ValidateAntiForgeryToken]` на всех POST-действиях (формы, Fetch с токеном из формы) |
| Honeypot | Скрытое поле `Website` в форме записи; при заполнении заявка не создаётся |
| Заголовки | `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, `Permissions-Policy: camera=(), microphone=(), geolocation=()` |
| Reverse proxy | `UseForwardedHeaders` для `X-Forwarded-For` / `X-Forwarded-Proto`, списки known networks/proxies очищены |
| HTTPS | `UseHttpsRedirection`, `UseHsts` вне Development |
| Страницы ошибок | `UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")` (404 и др.), `UseExceptionHandler("/Home/Error")` вне Development; отдельный русскоязычный `Error.cshtml` (`Layout = null`, `landing.css`) |
| Загрузки | Проверка расширения, размера и magic bytes; случайное GUID-имя; файлы в `wwwroot/uploads` |
| Пароли и токены | Пароль администратора хранится в БД открытым текстом (решение — ADR 0007); пароля по умолчанию в `appsettings*.json` нет — `AdminDefaults:Password` передаётся через `AdminDefaults__Password`/User Secrets или генерируется временный с `MustChangePassword = true` и блокировкой остальных разделов до смены. Токены Telegram/ВК шифруются ASP.NET Core Data Protection (`ITokenProtector`, `dp:v1:`), не возвращаются в HTML настроек и расшифровываются перед отправкой; HTTP-логи клиента `TelegramBot` отключены, токен маскируется в сообщениях об ошибках; ключи — стандартный key ring или `DataProtection:KeysPath` (ADR 0008, `operations.md`) |

## 6. Клиентские скрипты

### `wwwroot/js/landing.js`
- Модальное окно записи: открытие по `[data-open-modal]` и `.service-tile[data-service]` (предзаполнение услуги), закрытие по `[data-close-modal]`, Escape и клику по backdrop; фон (`header`, `main`, `footer`) получает `inert`, focus trap по Tab удерживает фокус внутри окна, после закрытия фокус возвращается на триггер.
- Маска телефона `+7 (___) ___-__-__` и inline-валидация формы (имя, телефон 11 цифр, согласие): сообщения `.field-error` под полями, `aria-invalid`/`aria-describedby`, фокус на первом невалидном поле; форма с `novalidate`.
- Отправка `FormData` на `/api/booking` с преобразованием `consent` в `true/false`, показ ошибок и успеха через `#toast` (`data-success-message`, `role="alert"`/`status`).
- FAQ-аккордеон: одновременно открыт только один `details`; флаг «Открыт по умолчанию» при сохранении снимается с остальных вопросов, при рендере открыт только первый отмеченный, а JS закрывает остальные при переключении.
- Лайтбокс галереи `#lightbox`: при открытии фон получает `inert`, фокус переходит на кнопку закрытия и удерживается внутри, закрытие/Escape возвращает фокус на открывшее фото.
- Мобильное меню: переключает `.is-open`, `aria-expanded` и `aria-label`; в закрытом состоянии меню имеет `visibility: hidden` и `pointer-events: none` (недоступно для фокуса); Escape закрывает меню, сбрасывает `aria-label` и возвращает фокус на `.menu-toggle`.
- Опциональные цели Яндекс.Метрики: `reachGoal` вызывается только если заданы `body[data-metrika-id]` и `window.ym` (в текущей разметке счётчик не подключается).

### `wwwroot/js/content.js`
- Подтверждение удаления для форм с `data-confirm`.
- Показ/скрытие полей приоритетной услуги по `[data-featured-toggle]` (`[data-featured-fields]`).
- Показ/скрытие паролей и токенов по `[data-toggle-password]`.
- AJAX-загрузка изображений по `.upload-box` (URL из `data-upload-url` в `_AdminLayout.cshtml`, fallback `/AdminContent/UploadImage`).
- Выпадающее меню «Контент сайта» (`[data-admin-dropdown]`): клик, закрытие вне меню и по Escape.
- Защита от потери правок: `input`/`change` в формах `.admin-main` (кроме `[data-upload-file]`) помечают форму изменённой; `beforeunload` предупреждает, успешный `submit` снимает пометку.
- Восстановление прокрутки после POST (`sessionStorage` `wl-admin-scroll:{path}`), фиксированные плашки `TempData` (`.admin-flash`).
- Проверка совпадения `NewPassword`/`ConfirmPassword` на клиенте; показ/скрытие нового значения в полях пароля и токенов (`is-masked` для `[data-token-input]`).

## 7. Конфигурация времени выполнения

- `DatabaseProvider` — `Sqlite` (по умолчанию, `AppDbContext`, миграции `WebLanding/Migrations/`) или `PostgreSQL` (`PostgreSqlAppDbContext`, миграции `WebLanding/Migrations/PostgreSql/`; ADR 0009).
- `ConnectionStrings:Sqlite` / `ConnectionStrings:PostgreSQL`.
- `AdminDefaults:Username` / `AdminDefaults:Password` — только для первичного создания администратора; пароль в `appsettings*.json` не хранится (переменная окружения `AdminDefaults__Password` / User Secrets с `UserSecretsId` в `WebLanding.csproj`), если не задан — генерируется временный с `MustChangePassword = true`.
- `DataProtection:KeysPath` — необязательный каталог key ring ASP.NET Core Data Protection для шифрования токенов ботов; по умолчанию используется ключевое хранилище профиля пользователя.
- `TimeZoneId` — идентификатор часового пояса для отображения времени заявок.
- `Logging` — стандартные уровни логирования ASP.NET Core.

Подробнее — в `operations.md`.

## 8. Связанные решения и долги

- ADR: `adr/0001`–`adr/0010`.
- Известные расхождения и риски: `tech-debt.md`.
