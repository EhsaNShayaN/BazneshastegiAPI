using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Application.Services.UserContextAccessorServices;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.GetAllRequestsForPortalFeature;

public sealed record GetOpenRequestsForPortalQuery() : IPrimitiveResultQuery<ProviderOpenRequestsResponse[]>;

sealed class GetAllRequestsForPortalQueryHandler : IPrimitiveResultQueryHandler<GetOpenRequestsForPortalQuery, ProviderOpenRequestsResponse[]>
{
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly IBazneshastegiService _bazneshastegiService;

    public GetAllRequestsForPortalQueryHandler(
            IUserContextAccessor userContextAccessor,
        IBazneshastegiService bazneshastegiService)
    {
        this._userContextAccessor = userContextAccessor;
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderOpenRequestsResponse[]>> Handle(GetOpenRequestsForPortalQuery request, CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetOpenRequests(_userContextAccessor.CurrentPersonId, cancellationToken)
        .ConfigureAwait(false);
}