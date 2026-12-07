using Bazneshastegi.Application.Services.Provider;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.RetirementStatementFeature;

public sealed record RetirementStatementQuery(string RetirementStatementId) : IPrimitiveResultQuery<ProviderRetirementStatementResponse>;

sealed class RetirementStatementQueryHandler : IPrimitiveResultQueryHandler<RetirementStatementQuery, ProviderRetirementStatementResponse>
{
    private readonly IBazneshastegiService _bazneshastegiService;

    public RetirementStatementQueryHandler(
        IBazneshastegiService bazneshastegiService)
    {
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderRetirementStatementResponse>> Handle(RetirementStatementQuery request, CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetRetirementStatement(request.RetirementStatementId, cancellationToken)
        .ConfigureAwait(false);
}