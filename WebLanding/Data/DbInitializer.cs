using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using WebLanding.Models;
using WebLanding.Services;

namespace WebLanding.Data;

/// <summary>
/// Первичная инициализация базы данных и наполнение стартовыми демо-данными автосервиса.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
        var tokenProtector = serviceProvider.GetRequiredService<ITokenProtector>();

        if (context.Database.IsSqlite())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();

        await EnsureSecurityStampAndIndexesAsync(context);
        await MergeHeroTitleColumnsAsync(context);
        await MergeServicesTitleColumnsAsync(context);
        await MergeAboutColumnsAsync(context);
        await MergeGalleryTitleColumnsAsync(context);
        await EnsurePostgreSqlMergedColumnsAsync(context);
        await EnsurePostgreSqlTokenColumnsAsync(context);
        await EnsurePostgreSqlConstraintsAsync(context);
        await SeedAdminUserAsync(context, configuration, logger);
        await SeedSiteSettingsAsync(context);
        await EncryptLegacyBotTokensAsync(context, tokenProtector, logger);
        await SeedStatsAsync(context);
        await SeedServicesAsync(context);
        await SeedGalleryAsync(context);
        await SeedAdvantagesAsync(context);
        await SeedFaqsAsync(context);
        await SeedReviewsAsync(context);
        await EnsureSocialLinksTableAsync(context);
        await SeedSocialLinksAsync(context);
    }

    private static async Task SeedAdminUserAsync(AppDbContext context, IConfiguration configuration, ILogger logger)
    {
        if (await context.AdminUsers.AnyAsync())
            return;

        var username = configuration["AdminDefaults:Username"];
        if (string.IsNullOrWhiteSpace(username))
            username = "admin";

        var password = configuration["AdminDefaults:Password"];
        var generated = false;
        if (string.IsNullOrWhiteSpace(password))
        {
            password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(12))
                .Replace("+", "A").Replace("/", "B").TrimEnd('=');
            generated = true;
        }

        var admin = new AdminUser
        {
            Username = username,
            Password = password,
            SecurityStamp = Guid.NewGuid().ToString("N"),
            MustChangePassword = generated,
            CreatedAtUtc = DateTime.UtcNow
        };

        context.AdminUsers.Add(admin);
        await context.SaveChangesAsync();

        if (generated)
            logger.LogWarning("AdminDefaults:Password не задан. Сгенерирован временный пароль для '{Username}': {Password}. При первом входе потребуется сменить пароль.", username, password);
    }

    /// <summary>
    /// Шифрует токены ботов, сохранённые ранее открытым текстом (без префикса Data Protection).
    /// </summary>
    private static async Task EncryptLegacyBotTokensAsync(AppDbContext context, ITokenProtector tokenProtector, ILogger logger)
    {
        var settings = await context.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
            return;

        var changed = false;

        var telegramToken = settings.TelegramBotToken?.Trim();
        if (!string.IsNullOrWhiteSpace(telegramToken) && !tokenProtector.IsProtected(telegramToken))
        {
            settings.TelegramBotToken = tokenProtector.Protect(telegramToken);
            changed = true;
        }

        var vkToken = settings.VkBotToken?.Trim();
        if (!string.IsNullOrWhiteSpace(vkToken) && !tokenProtector.IsProtected(vkToken))
        {
            settings.VkBotToken = tokenProtector.Protect(vkToken);
            changed = true;
        }

        if (!changed)
            return;

        await context.SaveChangesAsync();
        logger.LogInformation("Открытые токены ботов в SiteSettings зашифрованы через Data Protection.");
    }

    private static async Task SeedSiteSettingsAsync(AppDbContext context)
    {
        if (await context.SiteSettings.AnyAsync())
            return;

        context.SiteSettings.Add(new SiteSettings
        {
            PageTitle = "АВГ Сервис — автотехцентр в Казани, ул. Родины, 4к1",
            MetaDescription = "АВГ Сервис в Казани — диагностика и ремонт автомобилей: подвеска, ТО, АКПП и МКПП, двигатель, сход-развал. Честные цены без скрытых услуг, качественные запчасти, гарантия до 2 лет.",
            BrandName = "АВГ",
            BrandAccent = "СЕРВИС",
            BrandShortLetter = "А",
            HeaderBookButtonText = "Записаться",
            CopyrightText = "© 2026 АВГ Сервис",

            HeroEyebrow = "АВТОТЕХЦЕНТР",
            HeroEyebrowLocation = "КАЗАНЬ",
            HeroTitle = "Ремонт автомобилей по честной цене без наценок",
            HeroLead = "Диагностируем на оборудовании дилерского уровня, согласуем каждую работу до начала ремонта и даём гарантию до 2 лет. Оригинальные запчасти в наличии — без скрытых услуг и наценок.",
            HeroPrimaryButtonText = "Записаться на диагностику",
            HeroCallButtonText = "Позвонить",
            HeroNote = "Бесплатно проверим подвеску и все технические жидкости",
            HeroImagePath = "/img/hero.jpg",
            HeroImageAlt = "Автомобили на подъёмниках в ремонтном цехе автосервиса",
            HeroSideCaption = "СЕРВИС, КОТОРОМУ МОЖНО ДОВЕРЯТЬ — 01 / 06",
            RatingBadgeValue = "4,9 ★",
            RatingBadgeLabel = "рейтинг клиентов",

            ServicesEyebrow = "01 / УСЛУГИ",
            ServicesToplineNote = "ТЕХНИЧЕСКОЕ ОБСЛУЖИВАНИЕ И РЕМОНТ",
            ServicesTitle = "Всё для вашей машины — под одной крышей.",
            ServicesSubtitle = "Диагностика, ТО, подвеска, двигатель, АКПП и МКПП, тормоза, охлаждение, кондиционер, рулевое управление и выхлоп. Нажмите на услугу, чтобы записаться.",

            AboutEyebrow = "02 / О НАС",
            AboutToplineNote = "ЗАБОТА О ВАШЕМ АВТО",
            AboutTitle = "Знаем, как позаботиться о вашем авто.",
            AboutDescription = "Добро пожаловать в наш автосервис! Профессионально обслуживаем и ремонтируем Mercedes-Benz, Volkswagen, Audi, Porsche, Skoda, Subaru, а также китайские, европейские, японские и корейские автомобили.\n\nИспользуем оборудование дилерского уровня, оригинальные запчасти в наличии и выполняем ремонт разной сложности: двигатель, АКПП и МКПП, подвеска, тормоза, охлаждение и кондиционирование. Заменённые детали возвращаем владельцу.",
            AboutMainImagePath = "/img/about-main.jpg",
            AboutMainImageAlt = "Автомобили BMW в ремонтном цехе автосервиса",
            AboutSmallImagePath = "/img/about-small.jpg",
            AboutSmallImageAlt = "Проточка тормозного диска",
            AboutStampNumber = "224",
            AboutStampLabel = "ФОТО РАБОТ",
            AboutTagsRaw = "Mercedes-Benz|Volkswagen|Audi|Porsche|Skoda|Subaru|Toyota|Kia|Hyundai|Renault|Nissan|+ китайские авто",
            AboutLinkText = "Задать вопрос",

            GalleryEyebrow = "03 / ФОТО СЕРВИСА",
            GalleryToplineNote = "РАБОТАЕМ КАЖДЫЙ ДЕНЬ",
            GalleryTitle = "Наш цех в работе.",
            GallerySubtitle = "Реальные снимки автосервиса: подъёмники, 3D-стенд развал-схождения и работы по ходовой части.",

            WhyEyebrow = "04 / ПОЧЕМУ МЫ",
            WhyToplineNote = "ЧЕСТНАЯ ЦЕНА — СПОКОЙНЫЙ ВОДИТЕЛЬ",
            WhyTitle = "Честный ремонт",
            WhyTitleAccent = "без скрытых услуг.",
            WhySubtitle = "Объясняем, что происходит с автомобилем, и не начинаем дополнительные работы без согласования. Цена — без наценок.",

            FaqEyebrow = "05 / FAQ",
            FaqTitle = "Частые вопросы",
            FaqTitleMuted = "перед визитом.",
            FaqSubtitle = "Не нашли ответ? Позвоните — расскажем по телефону.",
            FaqButtonText = "Позвонить в автосервис",

            ReviewsEyebrow = "06 / ОТЗЫВЫ",
            ReviewsToplineNote = "ОПЫТ НАШИХ КЛИЕНТОВ",
            ReviewsTitle = "Что говорят",
            ReviewsTitleMuted = "клиенты.",
            ReviewsSubtitle = "Реальные отзывы об АВГ Сервисе с Яндекс.Карт.",
            RatingScore = "4,9",
            RatingSummaryText = "1 109 оценок · 596 отзывов",
            RatingSourceText = "на Яндекс.Картах",
            ExternalReviewsUrl = "https://yandex.ru/maps/org/avg_servis/191671526055/reviews/",
            ReviewsBottomNote = "ОТЗЫВЫ КЛИЕНТОВ — ЛУЧШАЯ ОЦЕНКА НАШЕЙ РАБОТЫ",
            ReviewsBottomLinkText = "Все отзывы на Яндекс.Картах",

            CtaEyebrow = "ОСТАЛИСЬ ВОПРОСЫ?",
            CtaTitle = "Мы поможем",
            CtaDescription = "Оставьте заявку — специалисты свяжутся с вами, ответят на вопросы и помогут подобрать удобное время. Стоимость работ согласуем после диагностики — без скрытых услуг и наценок.",
            CtaButtonText = "Оставить заявку",
            CtaOrbitCaption = "CARE FOR YOUR CAR",
            Address = "Казань, ул. Родины, 4, корп. 1",
            AddressShort = "ул. Родины, 4к1",
            MapUrl = "https://yandex.ru/map-widget/v1/?oid=191671526055&ol=biz&z=17",
            WorkingHours = "ежедневно 08:00–20:00 без выходных",
            Phone = "+7 (953) 899-49-96",
            PhoneRaw = "+79538994996",
            WebsiteText = "авгсервис.рф",
            WebsiteUrl = "https://авгсервис.рф/",
            ContactBookButtonText = "Записаться",

            ModalKicker = "ЗАПИСЬ В АВТОСЕРВИС",
            ModalTitle = "Запишитесь",
            ModalTitleMuted = "на обслуживание.",
            ModalDescription = "Оставьте контакты — специалист свяжется с вами и поможет выбрать удобное время. Стоимость работ согласуем после диагностики.",
            ExtraFieldLabel = "Марка и модель",
            ExtraFieldPlaceholder = "Например, Audi Q5",
            ModalSuccessTitle = "Спасибо!",
            ModalSuccessMessage = "Заявка принята! Специалист свяжется с вами в ближайшее время.",

            TelegramEnabled = false,
            VkEnabled = false
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedStatsAsync(AppDbContext context)
    {
        if (await context.StatItems.AnyAsync())
            return;

        context.StatItems.AddRange(
            new StatItem { Value = "4,9", ValueSuffix = "★", Label = "рейтинг на Яндекс.Картах", SortOrder = 1 },
            new StatItem { Value = "1 109", ValueSuffix = "", Label = "оценок клиентов", SortOrder = 2 },
            new StatItem { Value = "596", ValueSuffix = "", Label = "отзывов клиентов", SortOrder = 3 },
            new StatItem { Value = "до 2", ValueSuffix = "лет", Label = "гарантия на работы", SortOrder = 4 }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedServicesAsync(AppDbContext context)
    {
        if (await context.Services.AnyAsync())
            return;

        context.Services.AddRange(
            new ServiceItem
            {
                Title = "Диагностика и ремонт подвески",
                Description = "Выполняем диагностику и ремонт подвески автомобилей различных марок: амортизаторы, шаровые опоры, сайлентблоки, ступичные подшипники, рычаги, ШРУСы и другие элементы. Бесплатно проверим подвеску и технические жидкости, а заменённые детали вернём владельцу.",
                IsFeatured = true,
                Kicker = "ПРИОРИТЕТНОЕ НАПРАВЛЕНИЕ",
                ImagePath = "/img/feature.jpg",
                ImageAlt = "BMW на подъёмнике в ремонтном цехе",
                ImageCaption = "РЕМОНТ ХОДОВОЙ",
                Fact1Value = "от 30 мин",
                Fact1Label = "ремонт",
                Fact2Value = "224",
                Fact2Label = "фото работ",
                Fact3Value = "до 2 лет",
                Fact3Label = "гарантия на работы",
                ActionText = "Записаться на диагностику",
                SortOrder = 1
            },
            new ServiceItem
            {
                Title = "Комплексное ТО",
                Description = "Замена масла и фильтров, свечей, проверка технических жидкостей, тормозной системы и подвески.",
                IsFeatured = false,
                SortOrder = 2
            },
            new ServiceItem
            {
                Title = "Ремонт АКПП и МКПП",
                Description = "Диагностика и ремонт автоматических и механических коробок, замена масла, обслуживание сцепления.",
                IsFeatured = false,
                SortOrder = 3
            },
            new ServiceItem
            {
                Title = "Диагностика и ремонт двигателя",
                Description = "Компьютерная диагностика, замер компрессии, поиск течей, ремонт ГРМ и генератора.",
                IsFeatured = false,
                SortOrder = 4
            }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedGalleryAsync(AppDbContext context)
    {
        if (await context.GalleryPhotos.AnyAsync())
            return;

        context.GalleryPhotos.AddRange(
            new GalleryPhoto { ImagePath = "/img/gallery-1.jpg", AltText = "Ремонтный цех автосервиса с автомобилями на подъёмниках", IsLarge = true, SortOrder = 1 },
            new GalleryPhoto { ImagePath = "/img/gallery-2.jpg", AltText = "Автомобили Volkswagen в ремонтном цехе", IsLarge = false, SortOrder = 2 },
            new GalleryPhoto { ImagePath = "/img/gallery-3.jpg", AltText = "Mercedes-AMG на подъёмнике", IsLarge = false, SortOrder = 3 },
            new GalleryPhoto { ImagePath = "/img/gallery-4.jpg", AltText = "Ремонт двигателя автомобиля", IsLarge = false, SortOrder = 4 }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdvantagesAsync(AppDbContext context)
    {
        if (await context.Advantages.AnyAsync())
            return;

        context.Advantages.AddRange(
            new AdvantageItem { Title = "Диагностика", Description = "Ищем причину неисправности, а не меняем детали наугад. Бесплатно проверяем подвеску и технические жидкости.", SortOrder = 1 },
            new AdvantageItem { Title = "Согласование", Description = "Дополнительные работы и замены — только после вашего согласия. Стоимость фиксируем до начала ремонта.", SortOrder = 2 },
            new AdvantageItem { Title = "Запчасти", Description = "Держим оригинальные запчасти в наличии и возвращаем заменённые детали владельцу.", SortOrder = 3 },
            new AdvantageItem { Title = "Гарантия", Description = "На выполненные работы даём гарантию до 2 лет. Простые работы — от 30 минут.", SortOrder = 4 }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedFaqsAsync(AppDbContext context)
    {
        if (await context.Faqs.AnyAsync())
            return;

        context.Faqs.AddRange(
            new FaqItem { Question = "Какие автомобили обслуживает автосервис?", Answer = "Mercedes-Benz, Volkswagen, Audi, Porsche, Skoda, Subaru, Toyota, Kia, Hyundai, Renault, Nissan, а также другие европейские, японские, корейские и китайские автомобили.", IsOpenByDefault = true, SortOrder = 1 },
            new FaqItem { Question = "Нужно ли записываться заранее?", Answer = "Да, рекомендуем предварительно записаться на удобное время. Это помогает спланировать работы и сократить ожидание.", SortOrder = 2 },
            new FaqItem { Question = "Можно ли приехать со своей запчастью?", Answer = "Возможность установки самостоятельно приобретённых запчастей лучше заранее согласовать с мастером-приёмщиком.", SortOrder = 3 },
            new FaqItem { Question = "Как часто нужно проходить ТО?", Answer = "Периодичность зависит от марки, модели, пробега и условий эксплуатации. Ориентируйтесь на регламент производителя и фактическое состояние автомобиля.", SortOrder = 4 },
            new FaqItem { Question = "Что входит в комплексное ТО?", Answer = "Замена масла и масляного фильтра, воздушного и салонного фильтров, проверка уровня технических жидкостей, диагностика тормозной системы, подвески, рулевого управления, освещения и давления в шинах. Точный перечень зависит от регламента и состояния автомобиля.", SortOrder = 5 },
            new FaqItem { Question = "Нужно ли менять масло в автоматической коробке?", Answer = "Трансмиссионное масло со временем теряет свойства. Обслуживаем АКПП, вариаторы и роботизированные трансмиссии DSG: выполняем частичную и полную замену масла, диагностику и ремонт. Периодичность зависит от типа коробки и условий эксплуатации.", SortOrder = 6 },
            new FaqItem { Question = "Как понять, что двигателю требуется ремонт?", Answer = "Поводом для диагностики могут быть повышенный расход масла, снижение мощности, посторонние звуки, нестабильная работа, повышенный расход топлива или дым из выхлопа. Точную причину покажет диагностика.", SortOrder = 7 },
            new FaqItem { Question = "Сколько времени занимает ремонт?", Answer = "Простые работы выполняем от 30 минут. Срок сложного ремонта зависит от неисправности и наличия запчастей — после диагностики согласуем точные сроки.", SortOrder = 8 },
            new FaqItem { Question = "Можно ли определить стоимость до начала работ?", Answer = "Да, после диагностики. Если при разборке обнаружим дополнительные неисправности, согласуем работы и стоимость с вами. Без скрытых услуг и наценок.", SortOrder = 9 }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedReviewsAsync(AppDbContext context)
    {
        if (await context.Reviews.AnyAsync())
            return;

        context.Reviews.AddRange(
            new ReviewItem
            {
                AuthorName = "Данил Гаврилов",
                AuthorInitials = "ДГ",
                AvatarColorClass = "",
                DateText = "21 сентября",
                Rating = 5,
                Text = "Обращался в сервис с проблемой по автомобилю. Провели диагностику, всё подробно объяснили и сразу озвучили, что нужно заменить. Работу сделали аккуратно и достаточно быстро. Отдельно понравилось хорошее отношение к клиенту и адекватные цены. После ремонта машина работает отлично. Спасибо, буду обращаться ещё! 👍",
                SortOrder = 1
            },
            new ReviewItem
            {
                AuthorName = "Лиза Куторкина",
                AuthorInitials = "ЛК",
                AvatarColorClass = "avatar-peach",
                DateText = "29 июня · Kia Ceed",
                Rating = 5,
                Text = "Очень понравился этот автосервис. Приехала сюда по совету друзей. Проблема была в том, что при холодном запуске сильно скакали обороты. Здесь сделали полную диагностику, выявили причину — заменили свечи. Персонал вежливый, чувствуется, что все работники — профессионалы своего дела. Время ожидания прошло незаметно в комфортной зоне ожидания.",
                SortOrder = 2
            },
            new ReviewItem
            {
                AuthorName = "Рома Бе",
                AuthorInitials = "РБ",
                AvatarColorClass = "avatar-blue",
                DateText = "25 июня",
                Rating = 5,
                Text = "У меня провалилась педаль тормоза: под передним колесом были подтёки, порвался тормозной шланг. Благо, был рядом. Сразу приняли машину в работу, оперативно провели диагностику, доставили необходимые материалы — и через час я уже уезжал на полностью исправном автомобиле! Благодарю автомеханика Дмитрия за оперативный ремонт и качество!",
                SortOrder = 3
            },
            new ReviewItem
            {
                AuthorName = "Лилия Р.",
                AuthorInitials = "ЛР",
                AvatarColorClass = "avatar-green",
                DateText = "8 февраля",
                Rating = 5,
                Text = "Обратилась сюда по рекомендации, и осталась очень довольна качеством работы. Мастер Данияр быстро провел диагностику и четко обозначил все проблемы. Профессионализм сотрудников впечатляет, все работы выполняются качественно. Цены адекватные, всё согласовывается заранее, без скрытых платежей. Используются качественные запчасти с гарантией. Рекомендую этот автосервис всем автовладельцам!",
                SortOrder = 4
            }
        );
        await context.SaveChangesAsync();
    }

    private static async Task EnsureSocialLinksTableAsync(AppDbContext context)
    {
        if (context.Database.IsSqlite())
        {
            await context.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "SocialLinks" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_SocialLinks" PRIMARY KEY AUTOINCREMENT,
                    "NetworkKey" TEXT NOT NULL,
                    "Title" TEXT NOT NULL,
                    "Url" TEXT NOT NULL,
                    "IsActive" INTEGER NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                """);
        }
        else if (context.Database.IsNpgsql())
        {
            await context.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "SocialLinks" (
                    "Id" SERIAL PRIMARY KEY,
                    "NetworkKey" TEXT NOT NULL,
                    "Title" TEXT NOT NULL,
                    "Url" TEXT NOT NULL,
                    "IsActive" BOOLEAN NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                """);
        }
    }

    private static async Task SeedSocialLinksAsync(AppDbContext context)
    {
        if (await context.SocialLinks.AnyAsync())
            return;

        context.SocialLinks.AddRange(
            new SocialLink { NetworkKey = "telegram", Title = "Telegram", Url = "", IsActive = false, SortOrder = 1 },
            new SocialLink { NetworkKey = "vk", Title = "ВКонтакте", Url = "", IsActive = false, SortOrder = 2 },
            new SocialLink { NetworkKey = "max", Title = "MAX", Url = "", IsActive = false, SortOrder = 3 }
        );
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Для уже созданных БД объединяет HeroTitleMuted и HeroTitleEnding в HeroTitle и удаляет лишние колонки.
    /// </summary>
    private static async Task MergeHeroTitleColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsSqlite())
            return;

        var conn = context.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            await conn.OpenAsync();

        try
        {
            var hasMuted = false;
            var hasEnding = false;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('SiteSettings');";
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var colName = reader.GetString(1);
                    if (string.Equals(colName, "HeroTitleMuted", StringComparison.OrdinalIgnoreCase))
                        hasMuted = true;
                    else if (string.Equals(colName, "HeroTitleEnding", StringComparison.OrdinalIgnoreCase))
                        hasEnding = true;
                }
            }

            if (!hasMuted && !hasEnding)
                return;

            if (hasMuted && hasEnding)
            {
                await context.Database.ExecuteSqlRawAsync("""
                    UPDATE "SiteSettings"
                    SET "HeroTitle" = TRIM(
                        COALESCE(TRIM("HeroTitle"), '')
                        || CASE WHEN COALESCE(TRIM("HeroTitleMuted"), '') <> '' THEN ' ' || TRIM("HeroTitleMuted") ELSE '' END
                        || CASE WHEN COALESCE(TRIM("HeroTitleEnding"), '') <> '' THEN ' ' || TRIM("HeroTitleEnding") ELSE '' END
                    )
                    WHERE COALESCE(TRIM("HeroTitleMuted"), '') <> '' OR COALESCE(TRIM("HeroTitleEnding"), '') <> '';
                    """);
            }
            else if (hasMuted)
            {
                await context.Database.ExecuteSqlRawAsync("""
                    UPDATE "SiteSettings"
                    SET "HeroTitle" = TRIM(COALESCE(TRIM("HeroTitle"), '') || ' ' || TRIM("HeroTitleMuted"))
                    WHERE COALESCE(TRIM("HeroTitleMuted"), '') <> '';
                    """);
            }
            else if (hasEnding)
            {
                await context.Database.ExecuteSqlRawAsync("""
                    UPDATE "SiteSettings"
                    SET "HeroTitle" = TRIM(COALESCE(TRIM("HeroTitle"), '') || ' ' || TRIM("HeroTitleEnding"))
                    WHERE COALESCE(TRIM("HeroTitleEnding"), '') <> '';
                    """);
            }

            if (hasMuted)
                await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "HeroTitleMuted";""");
            if (hasEnding)
                await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "HeroTitleEnding";""");
        }
        finally
        {
            if (shouldClose)
                await conn.CloseAsync();
        }
    }

    /// <summary>
    /// Для уже созданных БД объединяет ServicesTitleMuted в ServicesTitle и удаляет лишнюю колонку.
    /// </summary>
    private static async Task MergeServicesTitleColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsSqlite())
            return;

        var conn = context.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            await conn.OpenAsync();

        try
        {
            var hasMuted = false;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('SiteSettings');";
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    if (string.Equals(reader.GetString(1), "ServicesTitleMuted", StringComparison.OrdinalIgnoreCase))
                    {
                        hasMuted = true;
                        break;
                    }
                }
            }

            if (!hasMuted)
                return;

            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "ServicesTitle" = TRIM(COALESCE(TRIM("ServicesTitle"), '') || ' ' || TRIM("ServicesTitleMuted"))
                WHERE COALESCE(TRIM("ServicesTitleMuted"), '') <> '';
                """);

            await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "ServicesTitleMuted";""");
        }
        finally
        {
            if (shouldClose)
                await conn.CloseAsync();
        }
    }

    /// <summary>
    /// Для уже созданных БД объединяет AboutTitleMuted в AboutTitle и AboutLead в AboutDescription, удаляя лишние колонки.
    /// </summary>
    private static async Task MergeAboutColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsSqlite())
            return;

        var conn = context.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            await conn.OpenAsync();

        try
        {
            var hasTitleMuted = false;
            var hasLead = false;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('SiteSettings');";
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var col = reader.GetString(1);
                    if (string.Equals(col, "AboutTitleMuted", StringComparison.OrdinalIgnoreCase))
                        hasTitleMuted = true;
                    else if (string.Equals(col, "AboutLead", StringComparison.OrdinalIgnoreCase))
                        hasLead = true;
                }
            }

            if (!hasTitleMuted && !hasLead)
                return;

            if (hasTitleMuted)
            {
                await context.Database.ExecuteSqlRawAsync("""
                    UPDATE "SiteSettings"
                    SET "AboutTitle" = TRIM(COALESCE(TRIM("AboutTitle"), '') || ' ' || TRIM("AboutTitleMuted"))
                    WHERE COALESCE(TRIM("AboutTitleMuted"), '') <> '';
                    """);
                await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "AboutTitleMuted";""");
            }

            if (hasLead)
            {
                await context.Database.ExecuteSqlRawAsync("""
                    UPDATE "SiteSettings"
                    SET "AboutDescription" = CASE
                        WHEN COALESCE(TRIM("AboutDescription"), '') = '' THEN TRIM("AboutLead")
                        ELSE TRIM("AboutLead") || char(10) || char(10) || TRIM("AboutDescription")
                    END
                    WHERE COALESCE(TRIM("AboutLead"), '') <> '';
                    """);
                await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "AboutLead";""");
            }
        }
        finally
        {
            if (shouldClose)
                await conn.CloseAsync();
        }
    }

    /// <summary>
    /// Для уже созданных БД объединяет GalleryTitleMuted в GalleryTitle и удаляет лишнюю колонку.
    /// </summary>
    private static async Task MergeGalleryTitleColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsSqlite())
            return;

        var conn = context.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            await conn.OpenAsync();

        try
        {
            var hasMuted = false;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('SiteSettings');";
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    if (string.Equals(reader.GetString(1), "GalleryTitleMuted", StringComparison.OrdinalIgnoreCase))
                    {
                        hasMuted = true;
                        break;
                    }
                }
            }

            if (!hasMuted)
                return;

            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "GalleryTitle" = TRIM(COALESCE(TRIM("GalleryTitle"), '') || ' ' || TRIM("GalleryTitleMuted"))
                WHERE COALESCE(TRIM("GalleryTitleMuted"), '') <> '';
                """);

            await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" DROP COLUMN "GalleryTitleMuted";""");
        }
        finally
        {
            if (shouldClose)
                await conn.CloseAsync();
        }
    }

    private static async Task EnsureSecurityStampAndIndexesAsync(AppDbContext context)
    {
        if (context.Database.IsSqlite())
        {
            var conn = context.Database.GetDbConnection();
            var shouldClose = conn.State != System.Data.ConnectionState.Open;
            if (shouldClose)
                await conn.OpenAsync();
            try
            {
                var hasStamp = false;
                var hasMustChange = false;
                await using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info('AdminUsers');";
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var colName = reader.GetString(1);
                        if (string.Equals(colName, "SecurityStamp", StringComparison.OrdinalIgnoreCase))
                            hasStamp = true;
                        else if (string.Equals(colName, "MustChangePassword", StringComparison.OrdinalIgnoreCase))
                            hasMustChange = true;
                    }
                }

                if (!hasStamp)
                    await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "AdminUsers" ADD COLUMN "SecurityStamp" TEXT NOT NULL DEFAULT '';""");
                if (!hasMustChange)
                    await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "AdminUsers" ADD COLUMN "MustChangePassword" INTEGER NOT NULL DEFAULT 0;""");
            }
            finally
            {
                if (shouldClose)
                    await conn.CloseAsync();
            }

            await context.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_LeadRequests_CreatedAtUtc" ON "LeadRequests" ("CreatedAtUtc");""");
            await context.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_LeadRequests_Status" ON "LeadRequests" ("Status");""");
        }
        else if (context.Database.IsNpgsql())
        {
            await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "AdminUsers" ADD COLUMN IF NOT EXISTS "SecurityStamp" character varying(64) NOT NULL DEFAULT '';""");
            await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "AdminUsers" ADD COLUMN IF NOT EXISTS "MustChangePassword" boolean NOT NULL DEFAULT FALSE;""");
            await context.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_LeadRequests_CreatedAtUtc" ON "LeadRequests" ("CreatedAtUtc");""");
            await context.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_LeadRequests_Status" ON "LeadRequests" ("Status");""");
        }

        var usersWithoutStamp = await context.AdminUsers.Where(u => u.SecurityStamp == "").ToListAsync();
        if (usersWithoutStamp.Count > 0)
        {
            foreach (var u in usersWithoutStamp)
                u.SecurityStamp = Guid.NewGuid().ToString("N");
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Для PostgreSQL увеличивает колонки токенов под зашифрованные значения Data Protection.
    /// </summary>
    private static async Task EnsurePostgreSqlTokenColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsNpgsql())
            return;

        await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" ALTER COLUMN "TelegramBotToken" TYPE character varying(2000);""");
        await context.Database.ExecuteSqlRawAsync("""ALTER TABLE "SiteSettings" ALTER COLUMN "VkBotToken" TYPE character varying(2000);""");
    }

    /// <summary>
    /// Для PostgreSQL создаёт ограничения singleton SiteSettings и единственной приоритетной услуги.
    /// На SQLite эти ограничения создаются EF-миграцией.
    /// </summary>
    private static async Task EnsurePostgreSqlConstraintsAsync(AppDbContext context)
    {
        if (!context.Database.IsNpgsql())
            return;

        await context.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Services_IsFeatured_True"
            ON "Services" ("IsFeatured")
            WHERE "IsFeatured" = TRUE;
            """);

        await context.Database.ExecuteSqlRawAsync("""
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1
                    FROM pg_constraint
                    WHERE conname = 'CK_SiteSettings_Singleton'
                      AND conrelid = '"SiteSettings"'::regclass
                ) THEN
                    ALTER TABLE "SiteSettings"
                    ADD CONSTRAINT "CK_SiteSettings_Singleton" CHECK ("Id" = 1);
                END IF;
            END $$;
            """);
    }

    /// <summary>
    /// Для уже созданных БД PostgreSQL переносит и удаляет объединённые колонки SiteSettings.
    /// </summary>
    private static async Task EnsurePostgreSqlMergedColumnsAsync(AppDbContext context)
    {
        if (!context.Database.IsNpgsql())
            return;

        var conn = context.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            await conn.OpenAsync();

        var existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT column_name
                FROM information_schema.columns
                WHERE table_schema = current_schema() AND table_name = 'SiteSettings';
                """;
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                existingCols.Add(reader.GetString(0));
        }
        finally
        {
            if (shouldClose)
                await conn.CloseAsync();
        }

        if (existingCols.Contains("HeroTitleMuted"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "HeroTitle" = TRIM(COALESCE(TRIM("HeroTitle"), '') || ' ' || TRIM("HeroTitleMuted"))
                WHERE COALESCE(TRIM("HeroTitleMuted"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "HeroTitleMuted";
                """);
        }

        if (existingCols.Contains("HeroTitleEnding"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "HeroTitle" = TRIM(COALESCE(TRIM("HeroTitle"), '') || ' ' || TRIM("HeroTitleEnding"))
                WHERE COALESCE(TRIM("HeroTitleEnding"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "HeroTitleEnding";
                """);
        }

        if (existingCols.Contains("ServicesTitleMuted"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "ServicesTitle" = TRIM(COALESCE(TRIM("ServicesTitle"), '') || ' ' || TRIM("ServicesTitleMuted"))
                WHERE COALESCE(TRIM("ServicesTitleMuted"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "ServicesTitleMuted";
                """);
        }

        if (existingCols.Contains("AboutTitleMuted"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "AboutTitle" = TRIM(COALESCE(TRIM("AboutTitle"), '') || ' ' || TRIM("AboutTitleMuted"))
                WHERE COALESCE(TRIM("AboutTitleMuted"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "AboutTitleMuted";
                """);
        }

        if (existingCols.Contains("AboutLead"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "AboutDescription" = CASE
                    WHEN COALESCE(TRIM("AboutDescription"), '') = '' THEN TRIM("AboutLead")
                    ELSE TRIM("AboutLead") || E'\n\n' || TRIM("AboutDescription")
                END
                WHERE COALESCE(TRIM("AboutLead"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "AboutLead";
                """);
        }

        if (existingCols.Contains("GalleryTitleMuted"))
        {
            await context.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "GalleryTitle" = TRIM(COALESCE(TRIM("GalleryTitle"), '') || ' ' || TRIM("GalleryTitleMuted"))
                WHERE COALESCE(TRIM("GalleryTitleMuted"), '') <> '';
                ALTER TABLE "SiteSettings" DROP COLUMN "GalleryTitleMuted";
                """);
        }
    }
}
