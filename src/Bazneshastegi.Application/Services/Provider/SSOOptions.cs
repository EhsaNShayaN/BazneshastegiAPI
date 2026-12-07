namespace Bazneshastegi.Application.Services.Provider;

public sealed class SSOOptions
{
    public string LoginUrl { get; set; } = string.Empty;
    public string LogoutUrl { get; set; } = string.Empty;
    public string AccessTokenUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ApiClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public string RedirectUrl { get; set; } = string.Empty;
    public string FrontRedirectUrl { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
}
