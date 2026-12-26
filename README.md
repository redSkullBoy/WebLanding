# WebLanding

**WebLanding** — CMS для сайта-лендинга сферы услуг на **ASP.NET Core MVC (`.NET 10`)**. Контент публичной страницы хранится в базе данных и редактируется через админку без изменения кода. Стартовое наполнение — демо-автосервис «АВГ Сервис».

## Возможности

- **Публичный лендинг:** hero с полосой статистики, услуги (приоритетная карточка + сетка), «О нас», фото сервиса с лайтбоксом, «Почему мы», FAQ, отзывы со сводным рейтингом, контакты, CTA, подвал с активными соцсетями и страница политики конфиденциальности.
- **Форма записи:** модальная форма с валидацией, CSRF-защитой, honeypot-полем и ограничением частоты запросов; заявка сохраняется в БД, форма закрывается, показывается toast.
- **Админка:** cookie-авторизация, заявки (фильтр, статусы, пагинация, удаление), настройки уведомлений Telegram/ВКонтакте, смена пароля, очистка неиспользуемых изображений и 10 разделов управления контентом.
- **Уведомления владельцу:** Telegram Bot API и VK API; очередь уведомлений хранится в БД (outbox-поля `LeadRequests`), переживает перезапуск и распределяется между экземплярами через атомарный захват. Токены ботов хранятся в БД зашифрованными (ASP.NET Core Data Protection) и не выводятся в HTML админки.
- **Изображения:** AJAX-загрузка в `wwwroot/uploads` с проверкой расширения, размера и сигнатуры файла.
- **База данных:** SQLite по умолчанию, переключение на PostgreSQL через `appsettings.json`; EF-миграции для обоих провайдеров (SQLite — `WebLanding/Migrations/`, PostgreSQL — `WebLanding/Migrations/PostgreSql/`).

## Быстрый старт

Требования: **.NET SDK 10.0**.

```powershell
dotnet restore
dotnet run --project WebLanding
dotnet test WebLanding.slnx
```

Профили запуска из `WebLanding/Properties/launchSettings.json`:

- HTTP: `http://localhost:5179`
- HTTPS: `https://localhost:7275`

При первом запуске `DbInitializer` создаёт/обновляет базу, применяет EF-миграции (SQLite — `Migrations/`, PostgreSQL — `Migrations/PostgreSql/`), наполняет её демо-контентом и создаёт администратора из секции `AdminDefaults`.

- Админка: `http://localhost:5179/Account/Login` (или `/Admin` → редирект на страницу входа).
- Логин администратора по умолчанию — `admin`. Пароль в репозитории не хранится: задайте его через переменную окружения `AdminDefaults__Password` или User Secrets (`dotnet user-secrets set "AdminDefaults:Password" "<пароль>" --project WebLanding`, в проекте задан `UserSecretsId`). Если пароль не задан, при первом запуске генерируется временный пароль и пишется в лог; после входа с ним потребуется сменить пароль в `/AdminSettings` — до смены остальные разделы админки недоступны. Смените пароль после первого входа.
- Загруженные изображения сохраняются в `WebLanding/wwwroot/uploads/` (каталог исключён из Git).

## Структура репозитория

```text
WebLanding.slnx
WebLanding/
  Controllers/       Home, Account, Admin, AdminLeads, AdminSettings, AdminContent, AdminBase
  Data/              AppDbContext, PostgreSqlAppDbContext, AppDbContextFactory, PostgreSqlAppDbContextFactory, DbInitializer
  Migrations/        EF Core миграции SQLite; PostgreSql/ — миграции PostgreSQL
  Models/            10 сущностей БД
  Services/          уведомления, очередь, кэш лендинга, изображения, время, авторизация
  ViewModel/         модели представлений публичной части и админки
  Views/             Razor-представления (Home, Account, AdminLeads, AdminSettings, AdminContent, Shared)
  wwwroot/           css/, js/, img/, uploads/ (не в Git)
  Program.cs         DI, аутентификация, rate limiting, безопасность, static files
  appsettings*.json  конфигурация
WebLanding.Tests/    xUnit интеграционные тесты (booking, auth, админка)
.github/workflows/ci.yml  CI: restore, build, test
```

## Документация

| Документ | Назначение |
| --- | --- |
| `SPEC.md` | Актуальная техническая спецификация и критерии готовности |
| `PLAN.md` | План работ, чек-лист ручной проверки и бэклог |
| `PROGRESS.md` | Текущий статус проекта и журнал изменений |
| `AGENTS.md` | Правила работы AI-агента в репозитории |
| `GLOSSARY.md` | Глоссарий доменных терминов проекта |
| `docs/architecture.md` | Архитектура, компоненты, потоки данных, безопасность |
| `docs/data-model.md` | Модель данных: 10 таблиц, связи, инварианты, инициализация |
| `docs/admin-panel.md` | Технический справочник по админке: маршруты, экраны, действия |
| `docs/operations.md` | Запуск, конфигурация, БД, миграции, загрузки, бэкапы |
| `docs/tech-debt.md` | Известные расхождения, риски и технический долг |
| `docs/adr/` | Архитектурные решения (ADR) |
