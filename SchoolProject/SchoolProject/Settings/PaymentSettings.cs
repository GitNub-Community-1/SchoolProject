namespace SchoolProject.Settings;

public class PaymentSettings
{
    public string Provider { get; set; } = "dummy";
    public SberbankSettings Sberbank { get; set; } = new();
    public TinkoffSettings Tinkoff { get; set; } = new();
    public YooKassaSettings YooKassa { get; set; } = new();
}

public class SberbankSettings
{
    public string ApiUrl { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string FailUrl { get; set; } = string.Empty;
}

public class TinkoffSettings
{
    public string ApiUrl { get; set; } = string.Empty;
    public string TerminalKey { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string FailUrl { get; set; } = string.Empty;
}

public class YooKassaSettings
{
    public string ApiUrl { get; set; } = string.Empty;
    public string ShopId { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
}