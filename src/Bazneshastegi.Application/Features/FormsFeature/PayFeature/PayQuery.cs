using Bazneshastegi.Application.Services.Provider;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.PayFeature;

public sealed record PayQuery(string PayId) : IPrimitiveResultQuery<ProviderPayResponse>;

sealed class PayQueryHandler : IPrimitiveResultQueryHandler<
    PayQuery,
    ProviderPayResponse>
{
    private readonly IBazneshastegiService _bazneshastegiService;

    public PayQueryHandler(
        IBazneshastegiService bazneshastegiService)
    {
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderPayResponse>> Handle(
        PayQuery request,
        CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetPay(request.PayId, cancellationToken)
        .ConfigureAwait(false);
}