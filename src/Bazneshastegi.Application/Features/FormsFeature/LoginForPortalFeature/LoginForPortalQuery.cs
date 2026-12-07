using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Application.Services.UserAuthenticationServices;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.LoginForPortalFeature;

public sealed record LoginForPortalQuery(string NationalCode, string CellPhone) : IPrimitiveResultQuery<ProviderLoginForPortalResponse>;

sealed class LoginForPortalQueryHandler : IPrimitiveResultQueryHandler<LoginForPortalQuery, ProviderLoginForPortalResponse>
{
    const string ServerCookieName = "baz";

    private readonly IBazneshastegiService _bazneshastegiService;
    private readonly IUserAuthenticationTokenService _userAuthenticationTokenService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IOptionsSnapshot<SSOOptions> _opts;
    public LoginForPortalQueryHandler(
        IBazneshastegiService bazneshastegiService,
        IUserAuthenticationTokenService userAuthenticationTokenService,
        IHttpContextAccessor httpContextAccessor,
        IOptionsSnapshot<SSOOptions> opts)
    {
        this._bazneshastegiService = bazneshastegiService;
        this._userAuthenticationTokenService = userAuthenticationTokenService;
        this._httpContextAccessor = httpContextAccessor;
        this._opts = opts;
    }
    public async Task<PrimitiveResult<ProviderLoginForPortalResponse>> Handle(
        LoginForPortalQuery request,
        CancellationToken cancellationToken)
    {
        return await this._bazneshastegiService.LoginForPortal(
            request.NationalCode,
            request.CellPhone,
            cancellationToken)


            .Map(proxyData => this._userAuthenticationTokenService.GenerateToken(proxyData.PersonID))
            .Map(token =>
            {
                if (!string.IsNullOrWhiteSpace(token))
                {
                    var cookieDomain = _opts.Value.Domain;
                    this._httpContextAccessor.HttpContext!.Response.Cookies.Delete(ServerCookieName);
                    this._httpContextAccessor.HttpContext!.Response.Cookies.Append(ServerCookieName, token, new CookieOptions
                    {
                        Path = "/",
                        HttpOnly = true,
                        Secure = true,
                        Domain = string.IsNullOrWhiteSpace(cookieDomain) ? null : cookieDomain,
                        SameSite = SameSiteMode.Lax
                    });
                }
                return string.Empty;
            })
            .Map(proxyData => this._userAuthenticationTokenService.GenerateClientToken())
            .Map(token => new ProviderLoginForPortalResponse(token))
         .ConfigureAwait(false);
    }
}