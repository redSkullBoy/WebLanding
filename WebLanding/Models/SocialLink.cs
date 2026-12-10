namespace WebLanding.Models;

/// <summary>
/// Ссылка на мессенджер или социальную сеть для отображения значка в подвале лендинга.
/// </summary>
public class SocialLink
{
    public int Id { get; set; }

    /// <summary>
    /// Ключ иконки: telegram, vk, max, whatsapp, youtube, instagram, ok, custom.
    /// </summary>
    public string NetworkKey { get; set; } = "telegram";

    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
