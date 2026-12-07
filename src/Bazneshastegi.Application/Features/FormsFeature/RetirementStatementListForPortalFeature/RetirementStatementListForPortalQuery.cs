using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Application.Services.UserContextAccessorServices;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.RetirementStatementListForPortalFeature;

public sealed record RetirementStatementListForPortalQuery() : IPrimitiveResultQuery<ProviderRetirementStatementListForPortalResponse[]>;

sealed class RetirementStatementListForPortalQueryHandler : IPrimitiveResultQueryHandler<RetirementStatementListForPortalQuery, ProviderRetirementStatementListForPortalResponse[]>
{
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly IBazneshastegiService _bazneshastegiService;

    public RetirementStatementListForPortalQueryHandler(
            IUserContextAccessor userContextAccessor,
        IBazneshastegiService bazneshastegiService)
    {
        this._userContextAccessor = userContextAccessor;
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderRetirementStatementListForPortalResponse[]>> Handle(RetirementStatementListForPortalQuery request, CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetRetirementStatementListForPortal(_userContextAccessor.CurrentPersonId, cancellationToken)
        .ConfigureAwait(false);
}