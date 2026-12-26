# Модель данных WebLanding

> Источник истины — `WebLanding/Models/*.cs`, `WebLanding/Data/AppDbContext.cs`, `WebLanding/Migrations/`. Описание ниже отражает текущую схему.

## 1. ER-диаграмма

Явных внешних ключей между таблицами нет: связи логические (по значению или через единственную строку `SiteSettings`). На диаграмме показаны сущности и ключевые поля.

```mermaid
erDiagram
    SiteSettings {
        int Id PK
        string PageTitle
        string BrandName
        string BrandAccent
        string HeroImagePath
        string AboutMainImagePath
        bool TelegramEnabled
        bool VkEnabled
    }
    StatItems {
        int Id PK
        string Value
        string ValueSuffix
        string Label
        int SortOrder
    }
    Services {
        int Id PK
        string Title
        string Description
        bool IsFeatured
        string ImagePath
        int SortOrder
    }
    GalleryPhotos {
        int Id PK
        string ImagePath
        string AltText
        bool IsLarge
        int SortOrder
    }
    Advantages {
        int Id PK
        string Title
        string Description
        int SortOrder
    }
    Faqs {
        int Id PK
        string Question
        string Answer
        bool IsOpenByDefault
        int SortOrder
    }
    Reviews {
        int Id PK
        string AuthorName
        string AuthorInitials
        string AvatarColorClass
        int Rating
        int SortOrder
    }
    LeadRequests {
        int Id PK
        string Name
        string Phone
        string Service
        string ExtraInfo
        int Status
        datetime CreatedAtUtc
    }
    AdminUsers {
        int Id PK
        string Username UK
        string Password
        string SecurityStamp
    }
    SocialLinks {
        int Id PK
        string NetworkKey
        string Title
        string Url
        bool IsActive
        int SortOrder
    }
```

## 2. Сущности

### `SiteSettings` (`SiteSettings`)
Единственная строка с настройками сайта (загружается через `FirstOrDefaultAsync()`). Если строки нет, контроллеры создают новую. Полный набор колонок сгруппирован по назначению:

| Группа | Поля (основные) |
| --- | --- |
| Бренд и SEO | `PageTitle`, `MetaDescription`, `BrandName`, `BrandAccent`, `BrandShortLetter`, `HeaderBookButtonText`, `CopyrightText` |
| Главный экран (Hero) | `HeroEyebrow`, `HeroEyebrowLocation`, `HeroTitle`, `HeroLead`, `HeroPrimaryButtonText`, `HeroCallButtonText`, `HeroNote`, `HeroImagePath`, `HeroImageAlt`, `HeroSideCaption`, `RatingBadgeValue`, `RatingBadgeLabel` |
| Шапка раздела «Услуги» | `ServicesEyebrow`, `ServicesToplineNote`, `ServicesTitle`, `ServicesSubtitle` |
| «О нас» | `AboutEyebrow`, `AboutToplineNote`, `AboutTitle`, `AboutDescription`, `AboutMainImagePath`, `AboutMainImageAlt`, `AboutSmallImagePath`, `AboutSmallImageAlt`, `AboutStampNumber`, `AboutStampLabel`, `AboutTagsRaw`, `AboutLinkText` |
| Шапка раздела «Фото сервиса» | `GalleryEyebrow`, `GalleryToplineNote`, `GalleryTitle`, `GallerySubtitle` |
| Шапка раздела «Почему мы» | `WhyEyebrow`, `WhyToplineNote`, `WhyTitle`, `WhySubtitle` |
| Шапка раздела FAQ | `FaqEyebrow`, `FaqTitle`, `FaqSubtitle`, `FaqButtonText` |
| Раздел «Отзывы» и рейтинг | `ReviewsEyebrow`, `ReviewsToplineNote`, `ReviewsTitle`, `ReviewsSubtitle`, `RatingScore`, `RatingSummaryText`, `RatingSourceText`, `ExternalReviewsUrl`, `ReviewsBottomNote`, `ReviewsBottomLinkText` |
| Контакты и CTA | `CtaEyebrow`, `CtaTitle`, `CtaDescription`, `CtaButtonText`, `CtaOrbitCaption`, `Address`, `AddressShort`, `MapUrl`, `WorkingHours`, `Phone`, `PhoneRaw`, `ContactBookButtonText` |
| Модальная форма записи | `ModalKicker`, `ModalTitle`, `ModalTitleMuted`, `ModalDescription`, `ExtraFieldLabel`, `ExtraFieldPlaceholder`, `ModalSuccessTitle`, `ModalSuccessMessage` |
| Политика конфиденциальности | `PrivacyPolicyTitle` (≤ 200), `PrivacyPolicyHtml` (≤ 20000, HTML с токенами `{{brand}}`, `{{extra_field_label}}`, `{{contacts}}`) |
| Подписи контактов и подвала | `ContactAddressLabel` (≤ 100), `ContactWorkingHoursLabel` (≤ 100), `ContactCommunicationLabel` (≤ 100), `PrivacyLinkText` (≤ 150), `DeveloperCreditText` (≤ 200), `DeveloperCreditUrl` (≤ 500) |
| Служебное | `CacheVersion` (`long`; версия контента для инвалидации кэша лендинга между экземплярами, увеличивается после POST в админке) |
| Уведомления Telegram | `TelegramEnabled`, `TelegramBotToken` (≤ 2000, шифруется `dp:v1:`), `TelegramChatId` |
| Уведомления ВКонтакте | `VkEnabled`, `VkBotToken` (≤ 2000, шифруется `dp:v1:`), `VkChatId` |

Примечания:
- `AboutTagsRaw` хранит теги одной строкой через `|`; `HomeController` разбивает её в `AboutTags`.
- `Phone` — отображаемый телефон, `PhoneRaw` — значение для `tel:`.
- `AboutDescription` сохраняет переносы строк.
- Пароль администратора хранится открытым текстом (ADR 0007); токены ботов шифруются ASP.NET Core Data Protection (`ITokenProtector`, префикс `dp:v1:`), поэтому колонки увеличены до 2000 символов; устаревшие открытые значения шифруются `DbInitializer` при старте.
- Заголовок и HTML политики конфиденциальности (`PrivacyPolicyTitle`, `PrivacyPolicyHtml`) редактируются в `/AdminContent/Contacts`; при рендере `PrivacyPolicyContent` подставляет `{{brand}}`, `{{extra_field_label}}`, `{{contacts}}` с HTML-кодированием значений; стили страницы — в `wwwroot/css/landing.css`.
- Подписи контактного блока и подвала (`ContactAddressLabel`, `ContactWorkingHoursLabel`, `ContactCommunicationLabel`, `PrivacyLinkText`, `DeveloperCreditText`, `DeveloperCreditUrl`) хранятся в `SiteSettings` и редактируются в `/AdminContent/Contacts` (`SaveCaptions`); пустые значения после миграции заполняет `EnsureContactCaptionDefaultsAsync`.

### `StatItem` (`StatItems`)
Показатель полосы статистики под Hero: `Value` (обяз., ≤ 50), `ValueSuffix` (≤ 30), `Label` (обяз., ≤ 150), `SortOrder`.

### `ServiceItem` (`Services`)
Услуга: `Title` (обяз., ≤ 200), `Description` (обяз., ≤ 1500), `IsFeatured` — признак **Приоритетной услуги**, `Kicker`, `ImagePath`, `ImageAlt`, `ImageCaption`, `Fact1Value/Label` … `Fact3Value/Label`, `ActionText`, `SortOrder`.

### `GalleryPhoto` (`GalleryPhotos`)
Фото галереи: `ImagePath` (обяз., ≤ 300), `AltText` (≤ 300), `IsLarge`, `SortOrder`.

### `AdvantageItem` (`Advantages`)
Пункт блока «Почему мы»: `Title` (обяз., ≤ 150), `Description` (обяз., ≤ 800), `SortOrder`.

### `FaqItem` (`Faqs`)
Вопрос FAQ: `Question` (обяз., ≤ 300), `Answer` (обяз., ≤ 2000), `IsOpenByDefault`, `SortOrder`.

### `ReviewItem` (`Reviews`)
Отзыв: `AuthorName` (обяз., ≤ 150), `AuthorInitials` (≤ 10), `AvatarColorClass` (≤ 50), `DateText` (≤ 100), `Rating` (`[Range(1, 5)]`, по умолчанию 5), `Text` (обяз., ≤ 2000), `SortOrder`.

### `LeadRequest` (`LeadRequests`)
**Заявка** с публичной формы:

| Поле | Тип / ограничение | Примечание |
| --- | --- | --- |
| `Id` | int PK | |
| `Name` | string, обяз., ≤ 100 | |
| `Phone` | string, обяз., ≤ 30 | валидируется регулярным выражением (10–15 цифр) |
| `Service` | string?, ≤ 150 | хранится **названием услуги** (снимок на момент заявки), не FK |
| `ExtraInfo` | string?, ≤ 150 | значение дополнительного поля формы |
| `Comment` | string?, ≤ 1000 | |
| `Status` | `LeadStatus` (int) | `New = 0`, `InProgress = 1`, `Completed = 2`, `Cancelled = 3`; по умолчанию `New` |
| `CreatedAtUtc` | DateTime (UTC) | |
| `NotificationAttempts` | int | счётчик попыток фоновой отправки уведомления (БД-очередь/outbox) |
| `NotificationNextAttemptAtUtc` | DateTime? (UTC) | время следующей попытки; `null` — можно отправлять сразу |
| `NotificationLockedUntilUtc` | DateTime? (UTC) | блокировка захвата заявки экземпляром (30 с) |
| `NotificationProcessedAtUtc` | DateTime? (UTC) | время успешной обработки или исчерпания попыток; `null` — уведомление ожидает отправки |

Индексы: `IX_LeadRequests_CreatedAtUtc`, `IX_LeadRequests_Status`, `IX_LeadRequests_NotificationProcessedAtUtc`. В БД `Status` хранится как `int` (`.HasConversion<int>()`). Outbox-поля используются `NotificationBackgroundService` для БД-очереди уведомлений: старые заявки при миграции помечаются `NotificationProcessedAtUtc = CreatedAtUtc`, чтобы не отправляться повторно.

### `AdminUser` (`AdminUsers`)
**Администратор**: `Username` (обяз., ≤ 100, уникальный индекс), `Password` (обяз., ≤ 500, открытый текст), `SecurityStamp` (обяз., ≤ 64, `Guid.NewGuid().ToString("N")`), `MustChangePassword` (`bool`; `true` для сгенерированного временного пароля, сбрасывается при смене пароля), `CreatedAtUtc`.

### `SocialLink` (`SocialLinks`)
**Социальная ссылка**: `NetworkKey` (по умолчанию `telegram`), `Title`, `Url`, `IsActive`, `SortOrder`.

Поддерживаемые ключи платформы (`NetworkKey`): `telegram`, `vk`, `max`, `whatsapp`, `youtube`, `instagram`, `ok`; для остальных используется иконка по умолчанию. В подвале выводятся только записи с `IsActive = true` и непустым `Url`, отсортированные по `SortOrder`, затем по `Id`.

## 3. Инварианты и правила

1. **Единственная строка `SiteSettings`** — закреплена CHECK-ограничением `CK_SiteSettings_Singleton` (`"Id" = 1`) и значением `Id` по умолчанию 1 в модели; приложение читает `FirstOrDefault()`.
2. **Одна Приоритетная услуга** — закреплена уникальным фильтруемым индексом `IX_Services_IsFeatured_True` (`WHERE "IsFeatured" = 1` в SQLite / `= TRUE` в PostgreSQL); `AdminContentController.SaveService` в транзакции сначала снимает флаг с остальных услуг и сохраняет это, затем обновляет или добавляет выбранную.
3. **Порядок вывода** — все списки (`StatItems`, `Services`, `GalleryPhotos`, `Advantages`, `Faqs`, `Reviews`, `SocialLinks`) сортируются по `SortOrder` (соцсети — затем по `Id`); уникальность `SortOrder` не требуется.
4. **`LeadRequest.Service`** — денормализованный снимок названия услуги; переименование или удаление услуги не меняет уже созданные заявки.
5. **Пути к изображениям** — либо демо-пути `/img/...`, либо `/uploads/{guid}{ext}`. Очистка `wwwroot/uploads` учитывает только пути с префиксом `/uploads/`.
6. **Пароль администратора** — хранится открытым текстом (осознанное решение, ADR 0007); при смене пароля обновляется `SecurityStamp`, что инвалидирует остальные cookie-сессии. Пароля по умолчанию в конфигурации нет; временный пароль (генерируется, если `AdminDefaults:Password` не задан) требует смены при первом входе через `MustChangePassword`.
7. **Время** — в БД заявки хранятся в UTC; отображение и текст уведомлений переводятся в `TimeZoneId` через `IAppTimeService`.
8. **Очередь уведомлений** — outbox-поля `LeadRequests`: заявка ожидает отправки, пока `NotificationProcessedAtUtc IS NULL`; `NotificationBackgroundService` захватывает строки атомарным условным `UPDATE` (блокировка 30 с), делает до 2 попыток с паузой 2 с и помечает `NotificationProcessedAtUtc`; удаление заявки убирает её из очереди.

## 4. Инициализация и обновление схемы

`DbInitializer.InitializeAsync` вызывается при старте приложения в отдельном scope:

1. **Создание/обновление схемы:**
   - SQLite — `context.Database.MigrateAsync()` (миграции в `WebLanding/Migrations/`: `InitialCreate`, `AddAdminMustChangePassword`, `ExpandBotTokenColumns`, `AddSingletonAndFeaturedConstraints`, `AddDbNotificationQueueAndCacheVersion`, `AddPrivacyPolicyContent`, `AddPublicCaptions`, `RemoveWebsiteFields`, `MergeWhyTitle`, `MergeFaqAndReviewsTitles`);
   - PostgreSQL — `context.Database.MigrateAsync()` через `PostgreSqlAppDbContext` (миграции в `WebLanding/Migrations/PostgreSql/`: `InitialCreate`, `AddPostgreSqlNotificationQueueAndCacheVersion`, `AddPostgreSqlPrivacyPolicyContent`, `AddPostgreSqlPublicCaptions`, `AddPostgreSqlRemoveWebsiteFields`, `AddPostgreSqlMergeWhyTitle`, `AddPostgreSqlMergeFaqAndReviewsTitles`); для legacy-БД без истории миграций `BaselineLegacyPostgreSqlAsync` создаёт `__EFMigrationsHistory` и помечает первую миграцию как применённую.
2. **Доработки существующей схемы (идемпотентно, только SQLite):**
   - `EnsureSecurityStampAndIndexesAsync` — добавляет колонки `SecurityStamp` и `MustChangePassword` (если нет), создаёт индексы `IX_LeadRequests_CreatedAtUtc` и `IX_LeadRequests_Status`, заполняет пустые `SecurityStamp`;
   - `MergeHeroTitleColumnsAsync`, `MergeServicesTitleColumnsAsync`, `MergeAboutColumnsAsync`, `MergeGalleryTitleColumnsAsync` — для SQLite объединяют устаревшие колонки (`HeroTitleMuted`, `HeroTitleEnding`, `ServicesTitleMuted`, `AboutTitleMuted`, `AboutLead`, `GalleryTitleMuted`) в актуальные поля и удаляют старые.
3. **Сидирование (только если таблица пуста):**
   - `SeedAdminUserAsync` — создаёт администратора из `AdminDefaults:Username` (по умолчанию `admin`) и `AdminDefaults:Password` (переменная окружения/User Secrets, в `appsettings*.json` пароля нет); если пароль не задан, генерирует случайный временный, ставит `MustChangePassword = true`, логирует пароль и сохраняет;
   - `SeedSiteSettingsAsync` — демо-настройки «АВГ Сервис»;
   - `EnsurePrivacyPolicyContentAsync` — заполняет пустые `PrivacyPolicyTitle`/`PrivacyPolicyHtml` значениями по умолчанию после миграции существующих БД;
   - `EnsureContactCaptionDefaultsAsync` — заполняет пустые подписи контактов/подвала и подпись разработчика значениями по умолчанию после миграции существующих БД;
   - `EncryptLegacyBotTokensAsync` — шифрует открытые токены `TelegramBotToken`/`VkBotToken` через `ITokenProtector` (значения с префиксом `dp:v1:` пропускаются);
   - `SeedStatsAsync`, `SeedServicesAsync`, `SeedGalleryAsync`, `SeedAdvantagesAsync`, `SeedFaqsAsync`, `SeedReviewsAsync` — демо-контент;
   - `EnsureSocialLinksTableAsync` — создаёт таблицу `SocialLinks`, если её нет (только SQLite; в PostgreSQL таблица создаётся миграцией);
   - `SeedSocialLinksAsync` — три неактивные ссылки: Telegram, ВКонтакте, MAX.

Порядок вызова методов в `InitializeAsync` фиксирован; каждое сидирование проверяет наличие данных и не перезаписывает существующий контент.

## 5. Различия провайдеров

| Аспект | SQLite (по умолчанию) | PostgreSQL |
| --- | --- | --- |
| Строка подключения | `ConnectionStrings:Sqlite` → `Data Source=weblanding.db` | `ConnectionStrings:PostgreSQL` |
| Контекст | `AppDbContext` (design-time `AppDbContextFactory`) | `PostgreSqlAppDbContext : AppDbContext` (design-time `PostgreSqlAppDbContextFactory`) |
| Создание/обновление схемы | `MigrateAsync()` (миграции в `WebLanding/Migrations/`) + доработки старых SQLite-БД | `MigrateAsync()` (миграции в `WebLanding/Migrations/PostgreSql/`); для legacy-БД без истории — baseline первой миграции |
| Миграции EF | Применяются автоматически при старте | Применяются автоматически при старте (отдельный набор и снапшот, ADR 0009) |
| Типы | `INTEGER`/`TEXT` | `integer`/`boolean`/`character varying`/`timestamp with time zone` и т. п. |
| Особенность | Файл БД `weblanding.db` в рабочем каталоге приложения; в `.gitignore` | Требуется внешний сервер PostgreSQL |

Данные между провайдерами приложением не переносятся — переключение меняет только используемую БД.
