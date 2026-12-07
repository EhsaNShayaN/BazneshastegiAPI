using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Application.Services.UserContextAccessorServices;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.PayListForPortalFeature;

public sealed record PayListForPortalQuery(string PayType) : IPrimitiveResultQuery<ProviderPayListForPortalResponse[]>;

sealed class PayListForPortalQueryHandler : IPrimitiveResultQueryHandler<
    PayListForPortalQuery,
    ProviderPayListForPortalResponse[]>
{
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly IBazneshastegiService _bazneshastegiService;

    public PayListForPortalQueryHandler(
            IUserContextAccessor userContextAccessor,
        IBazneshastegiService bazneshastegiService)
    {
        this._userContextAccessor = userContextAccessor;
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderPayListForPortalResponse[]>> Handle(
        PayListForPortalQuery request,
        CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetPayListForPortal(_userContextAccessor.CurrentPersonId, request.PayType, cancellationToken)
        .ConfigureAwait(false);
}