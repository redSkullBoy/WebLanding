# Прогресс разработки WebLanding (`PROGRESS.md`)

## Текущий статус

- **Текущий этап:** Этапы 1–4 завершены; **Этап 5** (ручная проверка готовности) — следующий шаг.
- **Последнее обновление:** 2026-12-25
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

## Что дальше (следующая задача)

- [ ] **Этап 5. Ручная проверка готовности:** пройти чек-лист из `PLAN.md` в браузере (ПК, планшет, телефон) и отметить результаты.
- [ ] После проверки — согласовать с владельцем задачи из Этапа 6 (бэклог техдолга, `docs/tech-debt.md`).

## План по этапам

- [x] **Этап 1.** Инфраструктура, база данных и модели
- [x] **Этап 2.** Публичный лендинг и приём заявок
- [x] **Этап 3.** Уведомления владельцу в Telegram и ВКонтакте
- [x] **Этап 4.** Личный кабинет администратора
- [ ] **Этап 5.** Ручная проверка готовности
- [ ] **Этап 6.** Техдолг и развитие (бэклог)
