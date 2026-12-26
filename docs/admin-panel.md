# Админка WebLanding: технический справочник

> Маршруты, контроллеры, действия и поля админки. Бизнес-требования — в `SPEC.md`, модель данных — в `data-model.md`. Руководство пользователя не предусмотрено: аудитория документации — техническая.

## 1. Доступ и сессия

| Метод | Маршрут | Действие | Описание |
| --- | --- | --- | --- |
| `GET` | `/Account/Login` | `AccountController.Login` | Форма входа; авторизованного редиректит на `/AdminLeads`. Поддерживает `returnUrl` и `rateLimited=1` (сообщение о превышении лимита) |
| `POST` | `/Account/Login` | `AccountController.Login` | Проверка `Username`/`Password` (сравнение строк `Ordinal`), `RememberMe`, локальный `returnUrl`; при `MustChangePassword = true` — редирект на `/AdminSettings`; `[ValidateAntiForgeryToken]`, `[EnableRateLimiting("login")]` (5/мин с IP) |
| `POST` | `/Account/Logout` | `AccountController.Logout` | `SignOutAsync` cookie-схемы → редирект на `/Account/Login`, CSRF-токен |

- Схема cookie: `LoginPath=/Account/Login`, `LogoutPath=/Account/Logout`, `AccessDeniedPath=/Account/Login`, срок 7 дней, `SlidingExpiration=true`, `HttpOnly`, `SameSite=Lax`, `SecurePolicy`: в Development — `SameAsRequest`, вне Development — `Always`.
- Claims: `NameIdentifier` (Id администратора), `Name` (Username), `Role=Admin`, `SecurityStamp`, `MustChangePassword` (`"true"`/`"false"`).
- `OnValidatePrincipal` при каждом запросе загружает `SecurityStamp` из `AdminUsers`; при несовпадении отклоняет principal и разлогинивает.
- Все контроллеры админки, кроме `AdminController` (у него свой `[Authorize]`), наследуют `AdminBaseController` с `[Authorize]`. В `OnActionExecuting` при `MustChangePassword = "true"` любой раздел, кроме `AdminSettings`, перенаправляется на `/AdminSettings` с `TempData["AdminError"]`.
- Пароль хранится открытым текстом (ADR 0007). В `appsettings*.json` пароля нет: `AdminDefaults:Password` задаётся через `AdminDefaults__Password`/User Secrets либо генерируется временный с `MustChangePassword = true` (§4).

## 2. Навигация (`Views/Shared/_AdminLayout.cshtml`)

Шапка админки: бренд **WebLanding**, пункты:

| Пункт | Маршрут | Контроллер |
| --- | --- | --- |
| Заявки | `/AdminLeads` | `AdminLeadsController.Index` |
| Настройки и боты | `/AdminSettings` | `AdminSettingsController.Index` |
| Контент сайта ▾ | выпадающий список 10 ссылок `/AdminContent/{Action}` | `AdminContentController` |

На страницах `/AdminContent/*` кнопка меню показывает `Контент: {Название раздела}`. Справа — ссылка «На сайт ↗» (`Home/Index`, новая вкладка) и форма «Выйти» (`POST /Account/Logout`).

Редиректы совместимости (`AdminController`, `[Authorize]`):

| Маршрут | Редирект |
| --- | --- |
| `/Admin`, `/Admin/Index` | `/AdminLeads/Index` |
| `/Admin/Settings` | `/AdminSettings/Index` |
| `/Admin/Content` | `/AdminContent/Brand` |

Маршрут `/AdminContent` обрабатывается `AdminContentController.Index` и перенаправляет на `/AdminContent/Brand` (не является действием `AdminController`).

В `_AdminLayout.cshtml` подключены `~/css/fonts.css`, `~/css/admin.css`, `~/js/content.js` (`data-upload-url="@Url.Action("UploadImage", "AdminContent")"` → `/AdminContent/UploadImage`) и `~/favicon.ico`; Google Fonts не используются.

Адаптивность и доступность админки: при ширине до 1080px таблица заявок отображается карточками (`.leads-table`), без горизонтального скролла; на сенсорных устройствах и экранах до 760px цели навигации, кнопок, фильтров, селектов, чекбоксов и пунктов выпадающего меню не меньше 44px, а поля ввода имеют `font-size: 16px` (против автозума iOS). Превью загруженных фото имеют `width="96" height="68"`.

## 3. Заявки (`AdminLeadsController`, `/AdminLeads`)

| Метод | Маршрут | Параметры | Назначение |
| --- | --- | --- | --- |
| `GET` | `/AdminLeads` (`Index`) | `LeadStatus? status`, `int page = 1` | Список заявок: счётчики по статусам, фильтр, пагинация (25 на страницу), сортировка `CreatedAtUtc DESC`; в модель передаётся `ExtraFieldLabel` из настроек (для подписи доп. поля) |
| `POST` | `/AdminLeads/UpdateLeadStatus` | `int id`, `LeadStatus status`, `LeadStatus? filterStatus`, `int page` | Смена статуса; редирект на `Index` с сохранением фильтра и страницы |
| `POST` | `/AdminLeads/DeleteLead` | `int id`, `LeadStatus? filterStatus`, `int page` | Удаление заявки; редирект с сохранением фильтра и страницы |

- Все POST защищены `[ValidateAntiForgeryToken]`.
- `InvalidateLandingCacheOnPost => false` — заявки не влияют на кэш лендинга.
- Статусы: `New` (Новая), `InProgress` (В работе), `Completed` (Выполнена), `Cancelled` (Отменена).
- При пустом списке выводится заглушка «Заявок пока нет».
- Таблица переходит в карточный вид при ширине экрана ≤1080px; действия в карточке (смена статуса, сохранение, удаление) получают touch-цели 44px на сенсорных/узких экранах.

## 4. Настройки и боты (`AdminSettingsController`, `/AdminSettings`)

Заголовок страницы — «Настройки и боты» (совпадает с пунктом меню); подзаголовок перечисляет уведомления, пароль администратора и очистку изображений.

| Метод | Маршрут | Назначение |
| --- | --- | --- |
| `GET` | `/AdminSettings` (`Index`) | Модель `SiteSettings` + `ViewBag.UploadsCount`, `ViewBag.UploadsSizeMb` (статистика `wwwroot/uploads`), `ViewBag.MustChangePassword` (предупреждение о временном пароле), `ViewBag.HasTelegramToken`/`TelegramTokenStored`/`TelegramTokenError` и аналогичные для ВК; поля токенов обнуляются перед передачей в представление, в HTML выводятся только статусы |
| `POST` | `/AdminSettings` (`Index`) | Параметры `SiteSettings input`, `clearTelegramToken`, `clearVkToken`. Сохраняет **только** поля уведомлений: `TelegramEnabled`, `TelegramBotToken`, `TelegramChatId`, `VkEnabled`, `VkBotToken`, `VkChatId` (значения обрезаются `Trim()`). Пустое поле токена сохраняет текущее значение, непустое (до 500 символов) шифруется через `ITokenProtector`, чекбокс очистки удаляет токен; остальные поля `SiteSettings` формой не обновляются |
| `POST` | `/AdminSettings/TestTelegram` | Синхронная тестовая отправка через `ITelegramNotificationService`; расшифровывает токен через `ITokenProtector`, проверяет наличие токена и chat id, пишет `TempData["AdminMessage"]` / `AdminError` с результатом API |
| `POST` | `/AdminSettings/TestVk` | Синхронная тестовая отправка через `IVkNotificationService`; также расшифровывает токен и проверяет параметры |
| `POST` | `/AdminSettings/ChangePassword` | `ChangePasswordViewModel`: `CurrentPassword`, `NewPassword` (мин. 8), `ConfirmPassword`; проверяет текущий пароль, требует отличия нового от текущего, обновляет `Password`, сбрасывает `MustChangePassword`, генерирует новый `SecurityStamp` и переавторизует текущую сессию |
| `POST` | `/AdminSettings/CleanupUnusedUploads` | `IImageStorageService.CleanupUnusedUploadsAsync()`; удаляет из `wwwroot/uploads` файлы, на которые нет ссылок в БД; результат в `TempData["AdminMessage"]` |

Все POST защищены CSRF-токеном. Любой POST в этом контроллере сбрасывает кэш лендинга.

UI-детали:
- Поля токенов (`TelegramBotToken`, `VkBotToken`) рендерятся пустыми (`type="text"` с классом `is-masked` для вводимого значения и кнопкой «Показать/Скрыть»); сохранённые токены в HTML не выводятся. Под полем выводится `.token-status` («Токен сохранён в зашифрованном виде…», «Токен не задан.» или ошибка расшифровки), а при наличии сохранённого токена — чекбокс `clearTelegramToken`/`clearVkToken` для очистки.
- Парольные поля смены пароля — `type="password"` с `minlength="8"`.
- Форма очистки загрузок имеет `data-confirm`.
- При `ViewBag.MustChangePassword == true` выводится предупреждение `.alert-danger`: остальные разделы админки недоступны до смены временного пароля.
- На сенсорных/узких экранах переключатели, кнопки и поля имеют цели не меньше 44px и `font-size: 16px`; кнопка закрытия плашки `.admin-flash-close` также 44×44px.

## 5. Контент сайта (`AdminContentController`, `/AdminContent/*`)

Все `GET`-страницы доступны по `/AdminContent/{Action}`; все `POST` защищены `[ValidateAntiForgeryToken]`; любой POST сбрасывает кэш лендинга (через `AdminBaseController`).

### 5.1. Сводная таблица разделов

| Раздел (Action) | GET-представление | POST-действия | Основные поля/сущности |
| --- | --- | --- | --- |
| `Brand` | Бренд и метаданные | `SaveBrand` | `AdminBrandViewModel`: `BrandName`, `BrandAccent`, `BrandShortLetter`, `HeaderBookButtonText`, `PageTitle`, `MetaDescription`, `CopyrightText` |
| `Hero` | Главный экран (Hero) | `SaveHero`, `SaveStat`, `DeleteStat` | Тексты/фото Hero (`Hero*`, `RatingBadge*`, `HeroImageAlt`), список `StatItems` CRUD |
| `Services` | Услуги | `SaveServicesHeader`, `SaveService`, `DeleteService` | Шапка раздела (`Services*`), список `ServiceItem` (включая поля приоритетной услуги) |
| `About` | О нас | `SaveAbout` | `About*`: заголовок, описание, штамп, теги, кнопка, alt фото; сами фото загружаются через `UploadImage` (`aboutMain`, `aboutSmall`) |
| `Gallery` | Фото сервиса | `SaveGalleryHeader`, `SaveGalleryPhoto`, `DeleteGalleryPhoto` | Шапка раздела (`Gallery*`), список `GalleryPhoto`; загрузка/замена фото через `UploadImage` (`gallery`) |
| `Why` | Почему мы | `SaveWhyHeader`, `SaveAdvantage`, `DeleteAdvantage` | Шапка (`Why*`), `AdvantageItem` CRUD |
| `Faq` | Частые вопросы (FAQ) | `SaveFaqHeader`, `SaveFaq`, `DeleteFaq` | Шапка (`Faq*`), `FaqItem` CRUD (`IsOpenByDefault`) |
| `Reviews` | Отзывы | `SaveReviewsHeader`, `SaveReview`, `DeleteReview` | Шапка и рейтинг (`Reviews*`, `Rating*`, `ExternalReviewsUrl`), `ReviewItem` CRUD |
| `Contacts` | Контакты, CTA, форма записи, политика конфиденциальности и подписи | `SaveContacts`, `SavePrivacyPolicy`, `SaveCaptions` | `AdminContactsViewModel`: контакты, CTA, тексты модальной формы, доп. поле, success-тексты, поля политики и подписей; `AdminPrivacyPolicyViewModel`: `PrivacyPolicyTitle`, `PrivacyPolicyHtml`; `AdminPublicCaptionsViewModel`: `ContactAddressLabel`, `ContactWorkingHoursLabel`, `ContactCommunicationLabel`, `PrivacyLinkText`, `DeveloperCreditText`, `DeveloperCreditUrl` |
| `Socials` | Мессенджеры и соцсети | `DeleteSocialLink`, `SaveSocialLink` | `AdminSocialsViewModel`, `SocialLink` CRUD |

`UploadImage` — общее POST-действие `AdminContentController` (см. §5.3), а не действие раздела `Socials`; в разделе `Socials` загрузки изображений нет.

### 5.2. Особенности действий

- **`SaveService(ServiceItem input)`**: проверяет `ModelState`; в транзакции при `IsFeatured = true` снимает `IsFeatured` с других услуг и сохраняет изменения до записи выбранной услуги (чтобы не нарушить уникальный фильтруемый индекс `IX_Services_IsFeatured_True`). При `Id == 0` добавляет услугу; иначе обновляет поля существующей (`Title`, `Description`, `IsFeatured`, `Kicker`, `ImageAlt`, `ImageCaption`, факты, `ActionText`, `SortOrder`). `ImagePath` формой не обновляется — только через `UploadImage`.
- **`DeleteService` / `DeleteGalleryPhoto` / `DeleteAdvantage` / `DeleteFaq` / `DeleteReview` / `DeleteStat` / `DeleteSocialLink`**: удаляют запись по `id`, если найдена; файлы изображений не удаляются.
- **`SaveGalleryPhoto(int id, string altText, bool isLarge, int sortOrder)`**: обновляет только метаданные существующего фото; файл меняется через `UploadImage` (`target=gallery`, `id=...`).
- **`SaveSocialLink(SocialLink input)`**: `NetworkKey` нормализуется (`Trim().ToLowerInvariant()`, по умолчанию `telegram`); `Url` обрезается; пустой `Title` заменяется на название по умолчанию (`telegram`→Telegram, `vk`→ВКонтакте, `max`→MAX, `whatsapp`→WhatsApp, `youtube`→YouTube, `instagram`→Instagram, `ok`→Одноклассники, иначе «Соцсеть»). Если `IsActive = true` при пустом `Url`, ссылка принудительно деактивируется и в `TempData["AdminError"]` пишется сообщение.
- **`SaveFaq`**: при `IsOpenByDefault = true` снимает флаг «Открыт по умолчанию» с остальных вопросов; при рендере лендинга открытым выводится только первый отмеченный вопрос. **`SaveFaq` / `SaveReview` / `SaveStat` / `SaveAdvantage`**: при `Id == 0` добавляют запись, иначе обновляют; при невалидном `ModelState` возвращают редирект с первым сообщением ошибки (`SetFirstModelError`).
- **`SaveReview`**: при обновлении оценка дополнительно ограничивается `Math.Clamp(input.Rating, 1, 5)`; при добавлении действует `[Range(1, 5)]` модели.
- **`SaveHero`**: обновляет тексты и alt главного фото, но не `HeroImagePath` — путь меняется через `UploadImage(target=hero)`.
- **`SaveAbout`**: обновляет тексты, теги, штамп, кнопку и alt обоих фото; пути фото меняются через `UploadImage`.
- **`SavePrivacyPolicy(AdminPrivacyPolicyViewModel input)`**: обновляет `SiteSettings.PrivacyPolicyTitle` (пустое значение возвращает заголовок по умолчанию) и `SiteSettings.PrivacyPolicyHtml` (пустое значение возвращает HTML по умолчанию); в `TempData["AdminMessage"]` — сообщение об успехе, редирект на `Contacts`. `AdminContentController.Contacts` передаёт `PrivacyPolicyTitle`/`PrivacyPolicyHtml` в `AdminContactsViewModel`.
- **`SaveCaptions(AdminPublicCaptionsViewModel input)`**: проверяет `ModelState`, обновляет `SiteSettings.ContactAddressLabel`, `ContactWorkingHoursLabel`, `ContactCommunicationLabel`, `PrivacyLinkText`, `DeveloperCreditText`, `DeveloperCreditUrl` (значения обрезаются `Trim()`); в `TempData["AdminMessage"]` — сообщение об успехе, редирект на `Contacts`.

### 5.3. Загрузка изображений (`POST /AdminContent/UploadImage`)

Параметры формы: `target` (`hero` | `aboutMain` | `aboutSmall` | `service` | `gallery`), `id` (int), `file` (IFormFile), `altText` (string?), `sortOrder` (int). CSRF-токен обязателен.

| `target` | Требования | Что меняется в БД | Ответ |
| --- | --- | --- | --- |
| `hero` | — | `SiteSettings.HeroImagePath` | `{ ok: true, path, reload: false, message }` |
| `aboutMain` | — | `SiteSettings.AboutMainImagePath` | то же |
| `aboutSmall` | — | `SiteSettings.AboutSmallImagePath` | то же |
| `service` | услуга с `id` существует, иначе `404` | `ServiceItem.ImagePath` | то же |
| `gallery`, `id = 0` | — | создаётся `GalleryPhoto` (`ImagePath`, `AltText`, `SortOrder`) + `TempData["AdminMessage"]` | `{ ok: true, path, reload: true, message }` |
| `gallery`, `id != 0` | фото существует, иначе `404` | `GalleryPhoto.ImagePath` | `{ ok: true, path, reload: false, message }` |
| неизвестный `target` | — | — | `400 { ok: false, message }` |

Ошибки валидации `ImageStorageService.ValidateImageAsync`: пустой файл, > 10 МБ, недопустимое расширение, неверная сигнатура; возвращается `400 { ok: false, message }`. При ошибке сохранения — `400` с «Не удалось сохранить файл.».

### 5.4. Клиентское поведение (`wwwroot/js/content.js`)

- **Подтверждение удаления:** формы с `data-confirm` спрашивают подтверждение через `window.confirm`.
- **Связь label/input и ограничения длины:** поля разделов контента и загрузки файлов связаны через `for`/`id`; у текстовых полей задан `maxlength` по ограничениям моделей.
- **Приоритетная услуга:** переключатель `[data-featured-toggle]` показывает/скрывает блок `[data-featured-fields]` внутри `.content-item`.
- **Пароли/токены:** клик по `[data-toggle-password]` переключает `input.type` (`password`↔`text`), а для `[data-token-input]` — класс `is-masked` (управляет видимостью вновь вводимого токена; сохранённые токены в HTML не выводятся).
- **Смена пароля:** `content.js` проверяет совпадение `NewPassword` и `ConfirmPassword` (`setCustomValidity`) до отправки формы.
- **Загрузка:** для каждого `.upload-box` кнопка `[data-upload-button]` отправляет `FormData` на `uploadUrl` (из `data-upload-url`), показывает статус, обновляет `[data-upload-preview]` или перезагружает страницу при `reload` (перед перезагрузкой сохраняется позиция прокрутки).
- **Меню «Контент сайта»:** открытие/закрытие по клику, закрытие по клику вне меню и по Escape, синхронизация `aria-expanded` и `hidden`.
- **Несохранённые изменения:** `input`/`change` в формах `.admin-main` (кроме файлов загрузки) помечают форму изменённой; `beforeunload` предупреждает о потере правок; успешная отправка формы снимает пометку.
- **Прокрутка и сообщения после POST:** позиция прокрутки сохраняется в `sessionStorage` (`wl-admin-scroll:{path}`) и восстанавливается после перезагрузки; алерты `TempData` получают класс `.admin-flash` (фиксированная плашка, ошибки — `role="alert"`, успех автоскрывается через 6 с).

## 6. Сообщения и подтверждения

- `TempData["AdminMessage"]` — успешные операции; `TempData["AdminError"]` — ошибки (выводятся в представлениях разделов).
- Удаления подтверждаются `data-confirm` на форме.
- Редиректы после POST возвращают на исходную страницу раздела (или на `Index` заявок с сохранением `status`/`page`).
