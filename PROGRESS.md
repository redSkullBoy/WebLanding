# Прогресс разработки WebLanding (`PROGRESS.md`)

## Текущий статус

- **Текущий этап:** Этапы 1–5 завершены; Этап 6 — закрыты TD-07, TD-14, TD-08, TD-02, TD-03, TD-09, TD-06, TD-05, TD-10, TD-04, TD-12, TD-13; TD-01 оставлен открытым по решению владельца; активных задач бэклога не осталось.
- **Последнее обновление:** 2026-12-26
- **Продукт:** WebLanding — CMS для сайта-лендинга сферы услуг.
- **Подробная история изменений:** в Git; здесь — актуальное состояние и ключевые вехи.

## Что уже сделано

- [x] Требования, спецификация, план и правила для агента согласованы.
- [x] **Этап 1:** EF Core (SQLite + PostgreSQL), 10 сущностей, `AppDbContext`, `DbInitializer`, миграция `20261213154619_InitialCreate`, демо-наполнение автосервиса «АВГ Сервис», создание администратора из `AdminDefaults`.
- [x] **Этап 2:** публичный лендинг на Razor из БД (`HomeController`, `LandingPageViewModel`), модальная форма записи, `POST /api/booking` с CSRF, валидацией, honeypot и rate limiting, лайтбокс, FAQ-аккордеон, мобильное меню, страница `/Home/Privacy`.
- [x] **Этап 3:** уведомления владельцу в Telegram (`TelegramNotificationService`) и ВКонтакте (`VkNotificationService`), координатор `NotificationService`, фоновая очередь `NotificationBackgroundQueue` + `NotificationBackgroundService` (до 2 попыток, ограничение 500).
- [x] **Этап 4:** админка с cookie-аутентификацией и `SecurityStamp`, разделение на `AdminBaseController`, `AdminLeadsController`, `AdminSettingsController`, `AdminContentController`; редиректы совместимости в `AdminController`.
- [x] **Заявки:** счётчики, фильтр по статусу, пагинация по 25, смена статуса, удаление.
- [x] **Настройки и боты:** токены/ID чатов Telegram и ВК, переключатели, тестовые отправки, смена пароля, статистика и очистка неиспользуемых файлов в `wwwroot/uploads`.
- [x] **Контент:** 10 разделов в выпадающем меню «Контент сайта» — Brand, Hero (+ статистика), Services, About, Gallery, Why, Faq, Reviews, Contacts, Socials; динамическое отображение полей приоритетной услуги, AJAX-загрузка изображений через `POST /AdminContent/UploadImage` (`ImageStorageService`: расширения, 10 МБ, magic bytes, GUID-имена).
- [x] **Инфраструктура:** кэш лендинга `LandingCacheService` (`IMemoryCache`, 30 минут, `SemaphoreSlim`, сброс на POST в админке), rate limiting (`booking` 3/мин, `login` 5/мин), HTTP-заголовки безопасности, `UseForwardedHeaders`, `AppTimeService` (`TimeZoneId`), HTTPS/HSTS.
- [x] **Документация (2026-12-25):**
  - добавлены `README.md`, `GLOSSARY.md`, `docs/architecture.md`, `docs/data-model.md`, `docs/admin-panel.md`, `docs/operations.md`, `docs/tech-debt.md`;
  - добавлены ADR `docs/adr/0001`–`0007`;
  - переписаны `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `AGENTS.md` под фактическое состояние кода и позиционирование «CMS для сайта-лендинга»;
  - бренд в шапке админки заменён с «ТехникCRM» на «WebLanding» (`_AdminLayout.cshtml`).
- [x] **Исправления по ревью документации (2026-12-25):**
  - ретрай уведомлений в `NotificationService`/`NotificationBackgroundService` срабатывает при неуспешном `NotificationResult` или исключении (2 попытки, пауза 2 с);
  - манифест `dotnet-ef` перенесён в `.config/dotnet-tools.json` (версия 10.0.16 под EF Core 10);
  - FAQ: `SaveFaq` снимает `IsOpenByDefault` с остальных вопросов, на лендинге открыт только первый отмеченный;
  - исправлены неточности документации (`docs/operations.md`, `docs/admin-panel.md`, `docs/architecture.md`, `docs/tech-debt.md`, `SPEC.md`, `PLAN.md`), добавлены термин «Посетитель» и TD-13; UI-тексты заявок/настроек приведены к глоссарию.
- [x] **UX-пакет P1 (2026-12-25):**
  - лендинг: подняты контраст и размеры вторичных текстов (`landing.css`), убран горизонтальный скролл из-за боковой подписи и штампа, усилен focus-ring, добавлены inline-ошибки и `aria-invalid` для имени, телефона и согласия (`Index.cshtml`, `landing.js`), форма с `novalidate`, мобильные поля 16px;
  - админка: все поля разделов контента и загрузки фото связаны с `label` (`for`/`id`), добавлены `maxlength` по моделям, предупреждение о несохранённых изменениях (`beforeunload`), восстановление прокрутки после POST, фиксированные плашки сообщений `.admin-flash`, проверка совпадения паролей на клиенте (`content.js`, `admin.css`);
  - ошибки: `/Home/Error` и 404 переведены на отдельную русскоязычную страницу без `_Layout`/Bootstrap, добавлен `UseStatusCodePagesWithReExecute` (сохраняется статус 404); `ErrorViewModel.StatusCode`;
  - документация: обновлены `SPEC.md`, `docs/admin-panel.md`, `docs/tech-debt.md` (TD-07, новый TD-14), `PLAN.md`.
- [x] **TD-07 закрыт (2026-12-25):** удалены неиспользуемые `_Layout.cshtml`, `_Layout.cshtml.css`, `_ValidationScriptsPartial.cshtml`, `_ViewStart.cshtml`, `site.css`, `site.js`; все представления задают `Layout` явно (`null` или `_AdminLayout`); обновлены `docs/tech-debt.md`, `docs/architecture.md`, `SPEC.md`, `PLAN.md`.
- [x] **Этап 5 — ручная проверка готовности (2026-12-25):** чек-лист `PLAN.md` пройден вручную в браузере на ПК, планшете и телефоне; все пункты отмечены выполненными.
- [x] **UX-пакет P2 / TD-14 закрыт (2026-12-26):**
  - лендинг: touch-цели 44px (меню, закрытие модалки/лайтбокса, футер, контактные ссылки) и `touch-action: manipulation`; поля формы 16px на мобильных/сенсорных; закрытое мобильное меню скрыто из фокуса (`visibility`/`pointer-events`), `Escape` сбрасывает `aria-label` и возвращает фокус; модалка и лайтбокс ставят фону `inert`, удерживают Tab и возвращают фокус на триггер; мелкие подписи подняты до 11–12px; у фото `width/height`; favicon, `canonical`, Open Graph;
  - админка: touch-цели 44px и поля 16px на сенсорных/узких экранах, превью фото `96×68`, таблица заявок переходит в карточки при ширине ≤1080px, заголовок `/AdminSettings` — «Настройки и боты»;
  - шрифты: вариативные Manrope (cyrillic, latin) и DM Sans (latin, latin-ext) перенесены в `wwwroot/fonts`, подключены через `wwwroot/css/fonts.css` на лендинге, политике, входе, ошибках и в админке; запросы к Google Fonts удалены;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/tech-debt.md` (TD-14 закрыт).
- [x] **TD-08 и TD-02 закрыты (2026-12-26):**
  - fallback-URL в `WebLanding/wwwroot/js/content.js` заменён на `/AdminContent/UploadImage`, комментарий актуализирован;
  - `AdminDefaults:Password` и дефолтный `Admin123!` удалены из `appsettings.json` и `appsettings.Development.json`; в `WebLanding.csproj` добавлен `UserSecretsId`; пароль передаётся через переменную окружения `AdminDefaults__Password` или User Secrets либо генерируется временный с записью в лог;
  - добавлено поле `AdminUser.MustChangePassword`, миграция `20261226142624_AddAdminMustChangePassword`, идемпотентная доработка схемы для SQLite/PostgreSQL и claim `MustChangePassword`; после входа с временным паролем доступна только `/AdminSettings`, остальные разделы перенаправляют туда с сообщением; смена пароля (новый должен отличаться от текущего) снимает флаг и обновляет `SecurityStamp`; на странице настроек выводится предупреждение;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `README.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`.
- [x] **TD-03 закрыт (2026-12-26):**
  - добавлены `ITokenProtector` / `TokenProtector` (ASP.NET Core Data Protection с `SetApplicationName("WebLanding")`, префикс `dp:v1:`), регистрация в `Program.cs` и опциональный `DataProtection:KeysPath` для постоянного key ring;
  - `SiteSettings.TelegramBotToken`/`VkBotToken` расширены до 2000 символов; `DbInitializer.EncryptLegacyBotTokensAsync` шифрует устаревшие открытые токены при старте, для PostgreSQL колонки расширяются до `varchar(2000)`; добавлена миграция `20261226143736_ExpandBotTokenColumns`;
  - `AdminSettingsController` не выводит токены в HTML: поля пустые, показываются статусы сохранения/ошибки расшифровки и чекбоксы очистки; пустое поле сохраняет токен, новый ввод шифрует (до 500 символов); тестовые отправки и `NotificationService` расшифровывают токены через `ITokenProtector`;
  - HTTP-логи клиента `TelegramBot` отключены (`RemoveAllLoggers`), в `TelegramNotificationService`/`VkNotificationService` токены маскируются (`***`) в логах, ответах API и сообщениях об ошибках;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `README.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`, добавлен `docs/adr/0008-encrypt-bot-tokens.md`.
- [x] **TD-09 закрыт (2026-12-26):**
  - в `Program.cs` `SecurePolicy` auth-cookie: в Development — `SameAsRequest` (локальный HTTP-профиль продолжает работать), вне Development — `CookieSecurePolicy.Always`;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/operations.md`, `docs/tech-debt.md` (TD-09 закрыт); TD-01 оставлен открытым как осознанный компромисс по решению владельца.
- [x] **TD-06 закрыт (2026-12-26):**
  - `SiteSettings.Id` по умолчанию равен 1; в модели добавлены CHECK `CK_SiteSettings_Singleton` (`"Id" = 1`) и уникальный фильтруемый индекс `IX_Services_IsFeatured_True` (`"IsFeatured" = 1` для SQLite / `= TRUE` для PostgreSQL);
  - добавлена миграция `20261226145106_AddSingletonAndFeaturedConstraints`; для PostgreSQL ограничения идемпотентно создаются в `DbInitializer.EnsurePostgreSqlConstraintsAsync`;
  - `AdminContentController.SaveService` оборачивает изменение в транзакцию и при `IsFeatured = true` сохраняет снятие флага с остальных услуг до записи выбранной, чтобы не нарушать уникальный индекс;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`.
- [x] **TD-05 закрыт (2026-12-26):**
  - добавлен производный `PostgreSqlAppDbContext : AppDbContext` и design-time фабрика `PostgreSqlAppDbContextFactory`; в `Program.cs` при `DatabaseProvider=PostgreSQL` регистрируется этот контекст и отдаётся как `AppDbContext`;
  - создан отдельный набор миграций `WebLanding/Migrations/PostgreSql/` (`InitialCreate` со всеми 10 таблицами, индексами, CHECK `CK_SiteSettings_Singleton` и `IX_Services_IsFeatured_True` с фильтром `= TRUE`);
  - `DbInitializer` для обоих провайдеров вызывает `MigrateAsync()`; для legacy PostgreSQL-БД без истории миграций `BaselineLegacyPostgreSqlAsync` создаёт `__EFMigrationsHistory` и помечает первую миграцию как применённую; ручные PostgreSQL-доработки (`EnsurePostgreSqlMergedColumnsAsync`, `EnsurePostgreSqlTokenColumnsAsync`, `EnsurePostgreSqlConstraintsAsync`) удалены;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `README.md`, `docs/architecture.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`, добавлен `docs/adr/0009-postgresql-migrations.md`.
- [x] **TD-10 закрыт (2026-12-26):**
  - добавлен проект `WebLanding.Tests` (xUnit + `Microsoft.AspNetCore.Mvc.Testing`, `Net10.0`) и включён в `WebLanding.slnx`; `Program` сделан `public partial` для `WebApplicationFactory`;
  - `IntegrationTestFactory` поднимает приложение в памяти с временной SQLite-БД, отдельным каталогом ключей Data Protection и паролем администратора из конфигурации теста; временные файлы удаляются после теста;
  - добавлены 8 интеграционных тестов: booking (валидная заявка/валидация/honeypot), auth (защита `/AdminLeads`, вход/выход, неверный пароль), админка (`/AdminSettings`: шифрование токена и отсутствие его в HTML; `SaveService`: единственная приоритетная услуга);
  - добавлен CI-workflow `.github/workflows/ci.yml` (restore, build, test для push в `main` и pull request);
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `README.md`, `AGENTS.md`, `docs/architecture.md`, `docs/operations.md`, `docs/tech-debt.md`.

- **TD-04 закрыт (2026-12-26):**
  - очередь уведомлений перенесена в БД: у `LeadRequest` добавлены outbox-поля `NotificationAttempts`, `NotificationNextAttemptAtUtc`, `NotificationLockedUntilUtc`, `NotificationProcessedAtUtc` и индекс `IX_LeadRequests_NotificationProcessedAtUtc`; `NotificationBackgroundQueue` удалён;
  - `NotificationBackgroundService` опрашивает БД каждые 2 с (до 10 заявок за цикл), атомарно захватывает заявки через `ExecuteUpdate` с 30-секундной блокировкой, делает до 2 попыток с задержкой 2 с; успех или исчерпание попыток ставит `NotificationProcessedAtUtc`, ошибка переносит `NotificationNextAttemptAtUtc`;
  - кэш лендинга: `SiteSettings.CacheVersion` сверяется в БД перед отдачей `IMemoryCache`; `ILandingCacheService.Invalidate()` увеличивает `CacheVersion` в БД и сбрасывает локальный ключ, поэтому другие экземпляры пересобирают модель на следующем запросе;
  - добавлены миграции SQLite `20261226152113_AddDbNotificationQueueAndCacheVersion` и PostgreSQL `20261226152116_AddPostgreSqlNotificationQueueAndCacheVersion` (старые заявки помечаются обработанными); добавлены design-time фабрики `AppDbContextFactory` и `PostgreSqlAppDbContextFactory`, чтобы команды `dotnet ef` однозначно выбирали контекст;
  - добавлены 4 интеграционных теста (очередь в БД, обработка pending-заявки, изменение `CacheVersion`, рост версии после POST в админке), всего 12 тестов;
  - добавлен `docs/adr/0010-db-notification-queue-and-cache-version.md`; обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `README.md`, `AGENTS.md`, `docs/architecture.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`, ADR 0004/0005.

- [x] **TD-12 закрыт (2026-12-26):**
  - текст и заголовок политики конфиденциальности перенесены в `SiteSettings` (`PrivacyPolicyTitle`, `PrivacyPolicyHtml`), стили `.privacy-*` из `<style>` представления — в `wwwroot/css/landing.css`;
  - добавлены `PrivacyPolicyContent` (HTML по умолчанию и подстановка токенов `{{brand}}`, `{{extra_field_label}}`, `{{contacts}}` с HTML-кодированием значений), `AdminPrivacyPolicyViewModel` и POST-действие `AdminContentController.SavePrivacyPolicy`; в `/AdminContent/Contacts` добавлена форма «Политика конфиденциальности»;
  - `DbInitializer` заполняет поля в сидировании и идемпотентно бэкфиллит пустые значения после миграции (`EnsurePrivacyPolicyContentAsync`); добавлены миграции SQLite `AddPrivacyPolicyContent` и PostgreSQL `AddPostgreSqlPrivacyPolicyContent`;
  - добавлены 2 интеграционных теста (политика по умолчанию и сохранение/подстановка токенов), всего 14 тестов;
  - документация: обновлены `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `AGENTS.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`.

- [x] **TD-13 закрыт (2026-12-26):**
  - в `SiteSettings` добавлены `ContactAddressLabel`, `ContactWorkingHoursLabel`, `ContactCommunicationLabel`, `PrivacyLinkText`, `DeveloperCreditText`, `DeveloperCreditUrl` (дефолты «АДРЕС», «ГРАФИК РАБОТЫ», «СВЯЗЬ», «Политика конфиденциальности», «Сайт сделал Дмитрий Техник», `https://vk.ru/domitoritexnik`); `EnsureContactCaptionDefaultsAsync` заполняет пустые значения после миграции;
  - в `/AdminContent/Contacts` добавлена карточка «Подписи контактов и подвала» и действие `SaveCaptions` (`AdminPublicCaptionsViewModel`); `Index.cshtml` выводит подписи/ссылку/подпись разработчика из настроек (подпись скрывается при пустом тексте, ссылка — при заданном URL);
  - добавлены миграции SQLite `AddPublicCaptions` и PostgreSQL `AddPostgreSqlPublicCaptions`; добавлен интеграционный тест `PublicCaptionsTests` (всего 15 тестов);
  - документация: обновлены `SPEC.md` (исключения универсальности убраны), `PLAN.md`, `PROGRESS.md`, `AGENTS.md`, `docs/architecture.md`, `docs/admin-panel.md`, `docs/data-model.md`, `docs/operations.md`, `docs/tech-debt.md`.

## Что дальше (следующая задача)

- [x] **Этап 6 — бэклог:** закрыты TD-07, TD-14, TD-08, TD-02, TD-03, TD-09, TD-06, TD-05, TD-10, TD-04, TD-12, TD-13; TD-01 оставлен открытым по решению владельца.

## План по этапам

- [x] **Этап 1.** Инфраструктура, база данных и модели
- [x] **Этап 2.** Публичный лендинг и приём заявок
- [x] **Этап 3.** Уведомления владельцу в Telegram и ВКонтакте
- [x] **Этап 4.** Личный кабинет администратора
- [x] **Этап 5.** Ручная проверка готовности
- [x] **Этап 6.** Техдолг и развитие (бэклог) — TD-01 оставлен открытым по решению владельца
