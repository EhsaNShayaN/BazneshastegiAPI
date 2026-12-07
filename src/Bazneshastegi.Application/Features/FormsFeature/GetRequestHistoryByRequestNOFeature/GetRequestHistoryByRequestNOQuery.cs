using Bazneshastegi.Application.Services.Provider;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.GetRequestHistoryByRequestNOFeature;

public sealed record GetRequestHistoryByRequestNOQuery(string RequestNO) : IPrimitiveResultQuery<ProviderGetRequestHistoryByRequestNOResponse[]>;

sealed class GetRequestHistoryByRequestNOQueryHandler : IPrimitiveResultQueryHandler<GetRequestHistoryByRequestNOQuery, ProviderGetRequestHistoryByRequestNOResponse[]>
{
    private readonly IBazneshastegiService _bazneshastegiService;

    public GetRequestHistoryByRequestNOQueryHandler(
        IBazneshastegiService bazneshastegiService)
    {
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderGetRequestHistoryByRequestNOResponse[]>> Handle(GetRequestHistoryByRequestNOQuery request, CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetRequestHistoryByRequestNO(
            request.RequestNO,
            cancellationToken)
        .ConfigureAwait(false);
}