namespace BlogCoreBack.Application.Configuration;

public class AesSettings
{
    public const string SectionName = "Aes";

    public string Key { get; set; } = string.Empty;
    public string Iv { get; set; } = "0000000000000000";
}
