using System.Net;
using System.Text.RegularExpressions;
using WebLanding.ViewModel;

namespace WebLanding.Services;

/// <summary>
/// Текст политики конфиденциальности по умолчанию и подстановка токенов
/// ({{brand}}, {{extra_field_label}}, {{contacts}}) в HTML из настроек сайта.
/// </summary>
public static class PrivacyPolicyContent
{
    public const string DefaultTitle = "Политика конфиденциальности";

    public const string DefaultHtml = """
        <p class="privacy-meta">Оператор персональных данных: <strong>{{brand}}</strong></p>

        <p>
          Настоящая Политика конфиденциальности определяет порядок обработки и защиты персональных данных пользователей сайта
          <strong>{{brand}}</strong> в соответствии с требованиями Федерального закона от 27.07.2006 № 152-ФЗ «О персональных данных».
        </p>

        <h2>1. Какие данные мы собираем</h2>
        <p>При заполнении формы записи или обратной связи на сайте пользователь добровольно предоставляет:</p>
        <ul>
          <li>Имя;</li>
          <li>Контактный номер телефона;</li>
          <li>Выбранную услугу, дополнительную информацию (например, {{extra_field_label}}) и комментарий к заявке.</li>
        </ul>
        <p>
          Для обеспечения работы панели администратора и защиты от автоматических атак (CSRF, ограничение частоты запросов)
          сайт использует технические cookie-файлы.
        </p>

        <h2>2. Цели обработки персональных данных</h2>
        <ul>
          <li>Обработка заявок и обращений клиентов;</li>
          <li>Связь с пользователем по телефону или в мессенджерах для согласования времени и деталей оказания услуги;</li>
          <li>Улучшение качества обслуживания и работы сервиса.</li>
        </ul>

        <h2>3. Хранение и защита данных</h2>
        <p>
          Персональные данные хранятся в защищённой базе данных сайта и не передаются третьим лицам, за исключением случаев,
          предусмотренных законодательством Российской Федерации, а также использования защищённых каналов уведомления администратора сайта.
        </p>

        <h2>4. Права пользователя и контакты</h2>
        <p>
          Пользователь вправе запросить уточнение, блокирование или удаление своих персональных данных, а также отозвать согласие на их обработку,
          обратившись к оператору:
        </p>
        {{contacts}}
        """;

    private static readonly Regex TokenPattern = new(
        @"\{\{(?<token>brand|extra_field_label|contacts)\}\}",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string Render(string? template, SiteSettingsViewModel settings)
    {
        var html = string.IsNullOrWhiteSpace(template) ? DefaultHtml : template;
        var brand = $"{settings.BrandName} {settings.BrandAccent}".Trim();
        if (string.IsNullOrWhiteSpace(brand))
            brand = "WebLanding";

        var contacts = BuildContactsHtml(settings);
        return TokenPattern.Replace(html, match => match.Groups["token"].Value switch
        {
            "brand" => Encode(brand),
            "extra_field_label" => Encode(settings.ExtraFieldLabel),
            "contacts" => contacts,
            _ => match.Value
        });
    }

    private static string BuildContactsHtml(SiteSettingsViewModel settings)
    {
        var items = new List<string>();

        if (!string.IsNullOrWhiteSpace(settings.Address))
            items.Add($"<li>Адрес: {Encode(settings.Address)}</li>");

        if (!string.IsNullOrWhiteSpace(settings.Phone))
        {
            var phone = Encode(settings.Phone);
            if (!string.IsNullOrWhiteSpace(settings.PhoneRaw))
                items.Add($"<li>Телефон: <a href=\"tel:{Encode(settings.PhoneRaw)}\">{phone}</a></li>");
            else
                items.Add($"<li>Телефон: {phone}</li>");
        }

        if (!string.IsNullOrWhiteSpace(settings.WorkingHours))
            items.Add($"<li>График работы: {Encode(settings.WorkingHours)}</li>");

        return items.Count == 0 ? string.Empty : $"<ul>{string.Join(string.Empty, items)}</ul>";
    }

    private static string Encode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);
}
