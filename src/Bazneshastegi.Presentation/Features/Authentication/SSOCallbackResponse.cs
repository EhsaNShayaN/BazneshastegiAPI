namespace Bazneshastegi.Presentation.Features.Authentication;

public sealed class SSOCallbackResponse
{
    public string id_token { get; set; } = string.Empty;
    public string access_token { get; set; } = string.Empty;
    public int expires_in { get; set; }
    public string token_type { get; set; } = string.Empty;
    public string scope { get; set; } = string.Empty;
}
