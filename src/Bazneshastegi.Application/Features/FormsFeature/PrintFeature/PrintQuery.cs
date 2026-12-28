using Bazneshastegi.Application.Services.Provider;
using SRH.MediatRMessaging.Queries;

namespace Bazneshastegi.Application.Features.FormsFeature.PrintFeature;

public sealed record PrintQuery(string RequestID) : IPrimitiveResultQuery<ProviderPrintResponse>;

sealed class PrintQueryHandler : IPrimitiveResultQueryHandler<
    PrintQuery,
    ProviderPrintResponse>
{
    private readonly IBazneshastegiService _bazneshastegiService;

    public PrintQueryHandler(
        IBazneshastegiService bazneshastegiService)
    {
        this._bazneshastegiService = bazneshastegiService;
    }
    public async Task<PrimitiveResult<ProviderPrintResponse>> Handle(
        PrintQuery request,
        CancellationToken cancellationToken) =>
        await this._bazneshastegiService.GetPrint(request.RequestID, cancellationToken)
        .ConfigureAwait(false);
}