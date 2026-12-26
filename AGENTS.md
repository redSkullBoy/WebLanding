# Инструкции для агента (`AGENTS.md`)

## 1. Обязательный порядок работы

При каждом запуске или новой задаче в этом проекте:

1. **Прочитать контекст:** `SPEC.md`, `PLAN.md`, `PROGRESS.md`, `GLOSSARY.md`, `docs/tech-debt.md`; при необходимости — `docs/architecture.md`, `docs/data-model.md`, `docs/admin-panel.md`, `docs/adr/`.
2. **Взять следующую задачу:** первую незавершённую из `PLAN.md` (сверяясь с `PROGRESS.md`) или явно поставленную пользователем.
3. **Соблюдать доменный язык:** использовать термины из `GLOSSARY.md`; новые термины и уточнения сразу фиксировать в глоссарии.
4. **Обновить документацию и прогресс:** после изменения кода синхронизировать затронутые документы; отметить выполненное в `PROGRESS.md` и указать следующий шаг. Для значимых решений — добавить ADR в `docs/adr/`, если решение трудно обратимо, неочевидно без контекста и является результатом реального компромисса. Новые риски/расхождения — в `docs/tech-debt.md`.
5. **Предложить отправку в Git:** после каждого успешного изменения спрашивать разрешение на commit & push.

> Не выходи за рамки `SPEC.md` без согласования. Если нужно выбрать между вариантами — объясни плюсы и минусы простыми словами и порекомендуй один.

## 2. Суть проекта

- **Продукт:** **WebLanding** — CMS для сайта-лендинга сферы услуг на **ASP.NET Core MVC (`.NET 10`)**, Razor Views, чистом CSS и Vanilla JS (без SPA и тяжёлых фронтенд-фреймворков).
- **Стартовое наполнение:** демо-автосервис «АВГ Сервис».
- **Универсальность:** весь основной контент (бренд, SEO, тексты, списки, изображения, контакты, соцсети, тексты формы и политика конфиденциальности) хранится в БД и редактируется через админку; исключения (подписи контактного блока, подпись разработчика) — см. `SPEC.md` и `docs/tech-debt.md`.

### Публичная часть
- Лендинг (`Home/Index`): Hero + полоса статистики, 7 блоков (Услуги с приоритетной карточкой, О нас, Фото сервиса с лайтбоксом, Почему мы, FAQ, Отзывы, Контакты и CTA), подвал с активными соцсетями, модальная форма записи (`POST /api/booking`, автозакрытие + toast), страница `/Home/Privacy`.
- Адаптивная вёрстка: десктоп, планшет, мобильные.

### Админка
- Cookie-авторизация (`/Account/Login`, `/Account/Logout`, 7 дней, скользящее продление), `SecurityStamp`-валидация на каждом запросе, rate limiting входа, пароль администратора хранится открытым текстом по решению владельца (см. `docs/adr/0007-plaintext-admin-password.md`; не «исправлять» без согласования).
- 3 пункта навигации: **Заявки** (`/AdminLeads`), **Настройки и боты** (`/AdminSettings`), **Контент сайта ▾** (выпадающий список из 10 разделов `/AdminContent/*`: Brand, Hero, Services, About, Gallery, Why, Faq, Reviews, Contacts, Socials).
- Контроллеры разделены: `AdminBaseController` (авторизация, сброс кэша на POST), `AdminLeadsController`, `AdminSettingsController`, `AdminContentController`; `AdminController` — редиректы совместимости.
- Уведомления владельцу: Telegram Bot API и VK API; очередь уведомлений хранится в БД (outbox-поля `LeadRequests`), `NotificationBackgroundService` опрашивает её и вызывает `NotificationService`; ошибки не мешают сохранению заявки.
- Изображения: `ImageStorageService`, AJAX-загрузка `POST /AdminContent/UploadImage` в `WebLanding/wwwroot/uploads/` (расширения JPG/PNG/WEBP/GIF, до 10 МБ, проверка сигнатуры, GUID-имена, старые файлы не удаляются; очистка неиспользуемых — вручную в настройках).
- Кэш лендинга: `LandingCacheService` (`IMemoryCache`, 30 минут) сверяет `SiteSettings.CacheVersion` в БД; `Invalidate()` после POST в `AdminSettingsController`/`AdminContentController` увеличивает версию в БД и сбрасывает локальный ключ.

### База данных и конфигурация
- **SQLite** по умолчанию (`Data Source=weblanding.db`), **PostgreSQL** — переключением `DatabaseProvider` в `appsettings.json`; 10 таблиц в `AppDbContext` (для PostgreSQL — производный `PostgreSqlAppDbContext`).
- `DbInitializer.InitializeAsync` при старте: для SQLite и PostgreSQL — `MigrateAsync` (у PostgreSQL отдельный контекст `PostgreSqlAppDbContext` и миграции `Migrations/PostgreSql`, legacy-БД без истории получают baseline первой миграции); доработки старых SQLite-БД; демо-данные только в пустые таблицы; администратор из `AdminDefaults` (если пароль не задан — генерируется временный и логируется).
- `TimeZoneId` (по умолчанию `Europe/Moscow`) + `AppTimeService`; rate limiting `booking` 3/мин и `login` 5/мин; заголовки безопасности; `UseForwardedHeaders`; `UseStaticFiles()` (все физические файлы `wwwroot`, включая `uploads`) + `MapStaticAssets()` (остальная статика).

## 3. Ключевые файлы

- `SPEC.md` — техническая спецификация текущего состояния и критерии готовности.
- `PLAN.md` — план, чек-лист ручной проверки (Этап 5) и бэклог (Этап 6).
- `PROGRESS.md` — текущий статус и журнал.
- `GLOSSARY.md` — доменные термины.
- `docs/architecture.md`, `docs/data-model.md`, `docs/admin-panel.md`, `docs/operations.md`, `docs/tech-debt.md`, `docs/adr/`.
- Код: `WebLanding/Controllers`, `WebLanding/Services`, `WebLanding/Data`, `WebLanding/Models`, `WebLanding/ViewModel`, `WebLanding/Views`, `WebLanding/wwwroot`.
- Тесты и CI: `WebLanding.Tests/` (xUnit + `WebApplicationFactory`), `.github/workflows/ci.yml`.

## 4. Проверка

- Автоматические интеграционные тесты: `dotnet test WebLanding.slnx` (проект `WebLanding.Tests`: booking, auth, админка); CI `.github/workflows/ci.yml` выполняет restore/build/test. Полная проверка готовности по-прежнему выполняется **вручную** по чек-листу `PLAN.md`.
- При изменении кода обязательно собирать проект (`dotnet build`), запускать тесты (`dotnet test WebLanding.slnx`) и проверять затронутые сценарии вручную.
