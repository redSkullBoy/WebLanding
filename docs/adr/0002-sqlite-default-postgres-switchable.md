# SQLite по умолчанию и переключаемый PostgreSQL

Чтобы проект запускался «из коробки» без установки СУБД, по умолчанию используется SQLite (`Data Source=weblanding.db`). Для эксплуатации с PostgreSQL предусмотрен переключатель `DatabaseProvider` и отдельная строка подключения в `appsettings.json`; бизнес-логика работает через EF Core и не зависит от провайдера.

**Considered Options:** только SQLite — не подходит для многопользовательской нагрузки и масштабирования; только PostgreSQL — усложняет первый запуск и тестирование.

**Consequences:** для SQLite при старте применяются EF-миграции (`MigrateAsync`, `AppDbContext`), для PostgreSQL — тоже EF-миграции (`MigrateAsync` через `PostgreSqlAppDbContext`, отдельный набор `Migrations/PostgreSql`, см. ADR 0009); ручные PostgreSQL-доработки схемы больше не используются. Автоматического переноса данных между провайдерами нет.
