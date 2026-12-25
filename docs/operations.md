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

### Учётная запись администратора по умолчанию

Берётся из `AdminDefaults`:

```json
"AdminDefaults": {
  "Username": "admin",
  "Password": "Admin123!"
}
```

- Значения есть в `WebLanding/appsettings.json` и `WebLanding/appsettings.Development.json`. **Смените пароль после первого входа** в `/AdminSettings`.
- Администратор создаётся только если таблица `AdminUsers` пуста.
- Если `AdminDefaults:Password` отсутствует/пуст, `DbInitializer` генерирует случайный пароль, сохраняет его и пишет предупреждение в лог (`AdminDefaults:Password не задан. Сгенерирован временный пароль ...`).
- Ограничение входа: 5 попыток в минуту с IP.

## 3. Конфигурация (`WebLanding/appsettings.json`)

| Ключ | По умолчанию | Назначение |
| --- | --- | --- |
| `DatabaseProvider` | `Sqlite` | Провайдер БД: `Sqlite` или `PostgreSQL` (регистронезависимо) |
| `ConnectionStrings:Sqlite` | `Data Source=weblanding.db` | Строка подключения SQLite; файл создаётся в рабочем каталоге приложения (`WebLanding/weblanding.db` при запуске `dotnet run --project WebLanding`) |
| `ConnectionStrings:PostgreSQL` | `Host=localhost;Port=5432;Database=weblanding;Username=postgres;Password=postgres` | Строка подключения PostgreSQL |
| `AdminDefaults:Username` | `admin` | Логин создаваемого администратора (только при первом сидировании) |
| `AdminDefaults:Password` | `Admin123!` | Пароль создаваемого администратора (только при первом сидировании) |
| `TimeZoneId` | `Europe/Moscow` | Часовой пояс отображения времени заявок; при ненайденном ID используются `Europe/Moscow`, `Russian Standard Time`, затем фиксированный UTC+3 |
| `Logging:LogLevel:*` | `Default=Information`, `Microsoft.AspNetCore=Warning` | Уровни логирования |
| `AllowedHosts` | `*` | Стандартная настройка ASP.NET Core |

Провайдер выбирается в `Program.cs`: при `PostgreSQL` используется `UseNpgsql`, иначе `UseSqlite`. Секреты (пароль администратора, токены ботов) в репозитории не защищены — см. `tech-debt.md`.

## 4. База данных

### 4.1. Инициализация при старте

- **SQLite:** `Database.MigrateAsync()` применяет EF-миграцию `20261213154619_InitialCreate` (создаёт 10 таблиц и индексы); затем `DbInitializer` выполняет идемпотентные доработки (`EnsureSecurityStampAndIndexesAsync`, объединение устаревших колонок `SiteSettings`) и сидирование.
- **PostgreSQL:** `Database.EnsureCreatedAsync()` создаёт схему по текущей модели; EF-миграции не применяются; доработки колонок и индексов выполняются SQL-командами в `DbInitializer`.

Файл SQLite `*.db` (а также `-shm`, `-wal`, `*.sqlite`, `*.sqlite3`) исключён из Git в корневом `.gitignore`.

### 4.2. Переключение на PostgreSQL

1. Создать базу и пользователя в PostgreSQL.
2. Задать строку подключения `ConnectionStrings:PostgreSQL` (например, через переменные окружения `ConnectionStrings__PostgreSQL` или `appsettings.Production.json`).
3. Установить `DatabaseProvider` = `PostgreSQL`.
4. Запустить приложение — `EnsureCreatedAsync` создаст таблицы, `DbInitializer` выполнит доработки и сидирование.

Ограничения:
- EF-миграции для PostgreSQL не ведутся; при изменении модели схемы необходимо вручную синхронизировать существующую БД (или пересоздать её).
- Данные из SQLite в PostgreSQL приложением не переносятся.

### 4.3. Добавление EF-миграции (SQLite)

Команды выполняются из корня репозитория (где находится манифест `.config/dotnet-tools.json`):

```powershell
dotnet tool restore
dotnet ef migrations add <Name> --project WebLanding
```

После этого миграция применится автоматически при следующем старте SQLite-версии. Для PostgreSQL соответствующее изменение схемы нужно продублировать в `DbInitializer` (как это сделано для `SecurityStamp`, индексов и объединённых колонок).

### 4.4. Бэкапы

- **SQLite:** копировать файл `weblanding.db` (лучше при остановленном приложении или через `sqlite3 .backup`, чтобы не поймать незавершённую транзакцию WAL).
- **PostgreSQL:** `pg_dump` базы `weblanding`.
- **Изображения:** отдельно копировать каталог `WebLanding/wwwroot/uploads/`.
- БД хранит пути к изображениям (`/uploads/...`), поэтому БД и `uploads` нужно бэкапить согласованно.

## 5. Загруженные изображения

- Каталог: `WebLanding/wwwroot/uploads/` (создаётся при первой загрузке; исключён из Git).
- Имена: `{Guid:N}{ext}`; путь в БД: `/uploads/{fileName}`.
- Ограничения: `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif`; размер до 10 МБ; проверка сигнатуры файла.
- Старые файлы при замене не удаляются; в `/AdminSettings` отображается количество файлов/размер и доступна очистка неиспользуемых (`CleanupUnusedUploads`): удаляется всё, что лежит в `wwwroot/uploads`, но не упоминается в `SiteSettings` (`HeroImagePath`, `AboutMainImagePath`, `AboutSmallImagePath`), `Services.ImagePath`, `GalleryPhotos.ImagePath`.
- При переносе на другую машину/в контейнер каталог `uploads` нужно сохранять/монтировать как постоянный том; иначе изображения, загруженные через админку, пропадут.

## 6. Логи и диагностика

- Логи пишутся стандартным `ILogger` ASP.NET Core в консоль/вывод процесса. Уровни — в секции `Logging`.
- Ошибки отправки логируются (`TelegramNotificationService`, `VkNotificationService`, `NotificationBackgroundService`); при неуспешном результате хотя бы одного включённого канала или исключении `NotificationBackgroundService` повторяет отправку всех включённых каналов (до 2 попыток с паузой 2 с; уже доставленное в один канал уведомление может прийти повторно). На сохранение заявки ошибки не влияют.
- Тестовые кнопки в `/AdminSettings` доступны при заполненных токене и ID получателя/чата и работают независимо от флагов `TelegramEnabled`/`VkEnabled`: флаги управляют только фоновыми уведомлениями о новых заявках. Кнопки показывают результат или текст ошибки API.
- Отдельного health-check endpoint нет.

## 7. Production-рекомендации (без привязки к площадке)

- Работать только по HTTPS; за reverse proxy сохранять `UseForwardedHeaders` и передавать `X-Forwarded-For`/`X-Forwarded-Proto`.
- Сменить пароль администратора и убрать дефолтный `AdminDefaults:Password` из конфигурации; значения лучше передавать через переменные окружения (`AdminDefaults__Password`, `ConnectionStrings__PostgreSQL` и т. п.).
- Ограничить доступ к файлам конфигурации и каталогу БД; настроить бэкапы БД и `wwwroot/uploads`.
- Учитывать `SecurePolicy=SameAsRequest` для cookie: за HTTPS-прокси cookie будет `Secure` при корректном `X-Forwarded-Proto`; при необходимости ужесточить до `Always` (см. `tech-debt.md`).
- Помнить, что кэш лендинга и очередь уведомлений находятся в памяти одного процесса: при нескольких экземплярах приложения инвалидация кэша и очередь не будут общими.
- Проверить права записи процесса на `wwwroot/uploads` и каталог файла SQLite (при использовании SQLite).
