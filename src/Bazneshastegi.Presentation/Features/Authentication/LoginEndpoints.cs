using Bazneshastegi.Application.Features.FormsFeature.LoginForPortalFeature;
using Bazneshastegi.Application.Services.Provider;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using System.Web;

namespace Bazneshastegi.Presentation.Features.Authentication;
public static partial class LoginEndpoints
{
    const string TagName = "Authentication";

    static List<Func<IEndpointRouteBuilder, RouteHandlerBuilder>> _routeHandlerBuilders = new();
    static string GetPath() => Path.Combine(AppContext.BaseDirectory, $"response.txt");
    static string GetRequestPath() => Path.Combine(AppContext.BaseDirectory, $"request.txt");
    static string GetResultPath() => Path.Combine(AppContext.BaseDirectory, $"result.txt");
    static LoginEndpoints()
    {
        SSOLogin();
        SSOLoginRedirect();
        SSOTest();
        SSOTest2();
        SSOLogout();
    }
    public static void AddAllEndpoitnts(WebApplication app, RouteGroupBuilder? group = null)
    {
        IEndpointRouteBuilder routeBuilder = group ?? (IEndpointRouteBuilder)app;

        foreach (var route in _routeHandlerBuilders)
        {
            route.Invoke(routeBuilder);
        }
    }
    static void SSOLogin()
    {
        _routeHandlerBuilders.Add((app) =>
        {
            var builder = app.MapGet("api/v1/sso/login",
                async (
                    ISender sender,
                    IHttpContextAccessor httpContextAccessor,
                    IOptionsSnapshot<SSOOptions> opts,
                    CancellationToken cancellationToken) =>
                {
                    //return await SSOAuthenticate(httpContextAccessor, sender, opts, string.Empty, cancellationToken);
                    var optsValue = opts.Value;
                    var state = Guid.NewGuid().ToString("N");
                    var queryBuilder = new UriBuilder(optsValue.LoginUrl);
                    queryBuilder.AddQuery("response_type", "code");
                    queryBuilder.AddQuery("client_id", optsValue.ClientId);
                    queryBuilder.AddQuery("redirect_uri", optsValue.RedirectUrl);
                    queryBuilder.AddQuery("scope", optsValue.Scope);
                    queryBuilder.AddQuery("state", state);
                    return TypedResults.Redirect(queryBuilder.Uri.ToString());
                }).WithTags(TagName);
            return builder;
        });
    }
    static void SSOLoginRedirect()
    {
        _routeHandlerBuilders.Add((app) =>
        {
            var builder = app.MapGet("api/v1/sso/callback",
                async (
                    IOptionsSnapshot<SSOOptions> opts,
                    IHttpClientFactory httpClientFactory,
                    IHttpContextAccessor httpContextAccessor,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    if (!httpContextAccessor.HttpContext!.Request.Query.TryGetValue("state", out var state))
                    {

                    }
                    if (!httpContextAccessor.HttpContext!.Request.Query.TryGetValue("code", out var code))
                    {

                    }
                    using var client = httpClientFactory.CreateClient();
                    var request = new HttpRequestMessage(HttpMethod.Post, opts.Value.AccessTokenUrl);
                    var parameters = new Dictionary<string, string>
                    {
                        ["grant_type"] = "authorization_code",
                        ["code"] = code!,
                        ["redirect_uri"] = opts.Value.RedirectUrl,
                        ["client_id"] = opts.Value.ClientId,
                        ["client_secret"] = opts.Value.ClientSecret,
                        //["Address"] = opts.Value.AccessTokenUrl,
                    };
                    request.Content = new FormUrlEncodedContent(parameters);
                    try
                    {
                        var response = await client.SendAsync(
                            request,
                            cancellationToken).ConfigureAwait(false);
                        var content = await response.Content.ReadAsStringAsync(cancellationToken);

                        using StreamWriter outputFile2 = new(GetRequestPath());
                        await outputFile2.WriteAsync(DateTime.Now + Environment.NewLine + JsonSerializer.Serialize(parameters));
                        outputFile2.Close();

                        if (!response.IsSuccessStatusCode)
                        {
                            throw new Exception($"Token request failed: {response.StatusCode} - {content}");
                        }
                        using StreamWriter outputFile = new(GetPath());
                        await outputFile.WriteAsync(DateTime.Now + Environment.NewLine + content);
                        outputFile.Close();

                        return await SSOAuthenticate(httpContextAccessor, sender, opts, content, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        using StreamWriter outputFile = new(GetPath());
                        await outputFile.WriteAsync("Error at " + DateTime.Now + Environment.NewLine + ex.GetBaseException().Message);
                        outputFile.Close();
                    }
                    return TypedResults.Redirect(opts.Value.FrontRedirectUrl);
                }).WithTags(TagName);
            return builder;
        });
    }
    static void SSOLogout()
    {
        _routeHandlerBuilders.Add((app) =>
        {
            var builder = app.MapGet("api/v1/sso/logout",
                async (
                    IHttpContextAccessor httpContextAccessor,
                    CancellationToken cancellationToken) =>
                {
                    const string ServerCookieName = "baz";
                    httpContextAccessor.HttpContext!.Response.Cookies.Delete(ServerCookieName);

                    return DefaultResponseFactory.Instance.CreateOk(PrimitiveResult.Success(true));
                }).WithTags(TagName);
            return builder;
        });
    }
    static async Task<IResult> SSOAuthenticate(
        IHttpContextAccessor httpContextAccessor,
        ISender sender,
        IOptionsSnapshot<SSOOptions> opts,
        string content,
        CancellationToken cancellationToken)
    {
        /*var hasContent = !string.IsNullOrWhiteSpace(content);
        if (!hasContent)
        {
            content = "{\"id_token\":\"eyJhbGciOiJSUzI1NiIsImtpZCI6IkVCMUY1QzY5NTM0MDgyRkNCMkJDRDIxOEVDNzE0MTY4QkEzRDgwRDZSUzI1NiIsInR5cCI6IkpXVCIsIng1dCI6IjZ4OWNhVk5BZ3Z5eXZOSVk3SEZCYUxvOWdOWSJ9.eyJuYmYiOjE3ODk5OTUzNTYsImV4cCI6MTc5MDA4MTc1NiwiaXNzIjoiaHR0cHM6Ly9hY2NvdW50MTY1LWFwaWdhdGV3YXkudGVocmFuLmlyL2FwaWNvbnRhaW5lci5zc28ucmNsMiIsImF1ZCI6InRlc3Rfc3NvIiwiaWF0IjoxNzg5OTk1MzU2LCJhdF9oYXNoIjoiNFExVHFvR1JhZnNOcDBBVFBJUHlfQSIsInNfaGFzaCI6InM3OVl5TDhEVnFSUXRvaERHam1ESXciLCJzaWQiOiJBMzYxQTZDNzVCM0MyMzNFMzk3MTYwOTJCMDFCMjg1MCIsInN1YiI6Im1oZHNockBteXRlaHJhbi5pciIsImF1dGhfdGltZSI6MTc4OTk4NzM3MywiaWRwIjoiaXJhbm1hbiIsImFtciI6WyJleHRlcm5hbCJdfQ.cjP4fQmE2wd0wvWw_vbUpSsCm-VpVb0aUuDaZcCf5K2eYOmstlxxxiJupS2kp-JbkTzSry4iR3IBd6fgEh3hvNJFH4tkpww7aQ4W_q9QMcV89p4LHlLryyPiLi-B0i4l4PROmyrw_ezWHCyC_ewlWC1U6tgsjZXfs6LAryTabT3ihb-7ew3tfzN_0QeWVcUp0DrYizZ0f0gZIx2qZ7umZJjiZKuLceOG_r2AXEMufQ9mjYgGqku3aVkMFzP9dqNqWU0F0x0gEBueNc9IFevWMx70SEqPUAb-XmFUYvCCgbcryn10aaFwPGDbrypJsvyWHnNWShcKwo_6Oi8FQhB5_g\",\"access_token\":\"eyJhbGciOiJSUzI1NiIsImtpZCI6IkVCMUY1QzY5NTM0MDgyRkNCMkJDRDIxOEVDNzE0MTY4QkEzRDgwRDZSUzI1NiIsInR5cCI6ImF0K2p3dCIsIng1dCI6IjZ4OWNhVk5BZ3Z5eXZOSVk3SEZCYUxvOWdOWSJ9.eyJuYmYiOjE3ODk5OTUzNTYsImV4cCI6MTc5MDAwMjU1NiwiaXNzIjoiaHR0cHM6Ly9hY2NvdW50MTY1LWFwaWdhdGV3YXkudGVocmFuLmlyL2FwaWNvbnRhaW5lci5zc28ucmNsMiIsImNsaWVudF9pZCI6InRlc3Rfc3NvIiwic3ViIjoibWhkc2hyQG15dGVocmFuLmlyIiwiYXV0aF90aW1lIjoxNzg5OTg3MzczLCJpZHAiOiJpcmFubWFuIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjpbImluZGl2aWR1YWwiLCJsZXZlbDIiLCJzdGFmZjpyZWZhaCJdLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjQwNjE4IiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6Im1oZHNociIsImdpdmVuX25hbWUiOiLZhdit2YXYr9mF2YfYr9uMIiwiZmFtaWx5X25hbWUiOiLYtNi52KfYsduMIiwiZW1haWwiOiIiLCJEaXNwbGF5TmFtZSI6ItmF2K3Zhdiv2YXZh9iv24wg2LTYudin2LHbjCIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvdXNlcmRhdGEiOiI0MDYxOCIsIkRvbWFpbiI6Im15dGVocmFuLmlyIiwiTmF0aW9uYWxDb2RlIjoiMDAxMDMwMzExMSIsIkdlbmRlciI6InRydWUiLCJQZXJzaWFuQmlydGhEYXRlIjoiMTM2OC8wMi8yOSIsIk1vYmlsZSI6IjA5MTI2MDM3MDMxIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvZGF0ZW9mYmlydGgiOiI1LzE5LzE5ODkgMTI6MDA6MDAgQU0iLCJJUCI6IioiLCJJUEdXIjoiKiIsImp0aSI6IjNDNjdBNTNFNzc1QjJDQzRDOUY1RTYxNUVEOThFNTQwIiwic2lkIjoiQTM2MUE2Qzc1QjNDMjMzRTM5NzE2MDkyQjAxQjI4NTAiLCJpYXQiOjE3ODk5OTUzNTYsInNjb3BlIjpbIm9wZW5pZCIsInByb2ZpbGUiXSwiYW1yIjpbImV4dGVybmFsIl19.oZXYcQI5UjSkhtopFfQ9SayuqCoVIwIcEyYfLCbVQh1gsd954C0b6kzO2rbEu8vCSgQ3joe2FRFSm-HQIcPssmMBV9YmKfK8Da9op1xMkatUP7MbkxDafCcOaw9pviZXsMmLoAil3aPRwz9b2F3aKmQ9k7K2vAvqAoiaovBWB6Kot-h4g-K1S8f2OHr149SB42_zNI_1oGOHzDp2Ho8gaN9JkAQmHrWUlMlNCacIWocZX0QWisAqaljYsBSZSmS_qVXohNe7ec7uWv6qw8TEO75MN3-c6FGlUBnBaVhYnqbaQ92fn_73iOglGDp5GQgMQ7V30H1nrs6ZEi3cp5NBAw\",\"expires_in\":7200,\"token_type\":\"Bearer\",\"scope\":\"openid profile\"}";
        }*/
        var ssoCallbackResponse = JsonSerializer.Deserialize<SSOCallbackResponse>(content, new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        });
        if (ssoCallbackResponse is null) return TypedResults.Redirect($"{opts.Value.FrontRedirectUrl}");
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(ssoCallbackResponse.access_token);
        var domain = jwt.Claims.FirstOrDefault(c => c.Type.Equals("domain", StringComparison.OrdinalIgnoreCase))?.Value;
        var nationalCode = jwt.Claims.FirstOrDefault(c => c.Type.Equals("nationalcode", StringComparison.OrdinalIgnoreCase))?.Value;
        var mobile = jwt.Claims.FirstOrDefault(c => c.Type.Equals("mobile", StringComparison.OrdinalIgnoreCase))?.Value;
        /*if (!hasContent)
        {
            mobile = "09121017503";
            nationalCode = "0045723702";
        }*/
        var result = await sender.Send(new LoginForPortalQuery(nationalCode, mobile), cancellationToken);
        var error = string.Empty;
        if (result.IsFailure)
        {
            //return DefaultResponseFactory.Instance.CreateOk(result);
            error = $"?error={HttpUtility.UrlEncode(result.Error.Code)}";
        }

        using StreamWriter outputFile3 = new(GetResultPath());
        await outputFile3.WriteAsync(DateTime.Now + Environment.NewLine + JsonSerializer.Serialize(result));
        outputFile3.Close();

        return TypedResults.Redirect($"{opts.Value.FrontRedirectUrl}{error}");
    }
    static void SSOTest()
    {
        _routeHandlerBuilders.Add((app) =>
        {
            var builder = app.MapGet("api/v1/sso/test",
                async (CancellationToken cancellationToken) =>
                {
                    var result = string.Empty;
                    result += File.Exists(GetRequestPath()) ? "درخواست: " + File.ReadAllText(GetRequestPath()) : "";
                    result += Environment.NewLine + Environment.NewLine;
                    result += File.Exists(GetPath()) ? "پاسخ: " + File.ReadAllText(GetPath()) : "";
                    return TypedResults.Ok(result);
                }).WithTags(TagName);
            return builder;
        });
    }
    static void SSOTest2()
    {
        _routeHandlerBuilders.Add((app) =>
        {
            var builder = app.MapGet("api/v1/sso/test2",
                async (CancellationToken cancellationToken) =>
                {
                    var result = File.Exists(GetResultPath()) ? File.ReadAllText(GetResultPath()) : "";
                    return TypedResults.Ok(result);
                }).WithTags(TagName);
            return builder;
        });
    }
}
static class UrlBuilderExtensions
{
    public static UriBuilder AddQuery(this UriBuilder src, string key, object value)
    {
        var query = System.Web.HttpUtility.ParseQueryString(src.Query);

        if (value is not null)
            query[key] = value.ToString();

        src.Query = query.ToString();

        return src;
    }
}


