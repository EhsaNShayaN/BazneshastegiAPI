using Bazneshastegi.Application.Features.FormsFeature.PrintFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.PrintContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.Print;

sealed class PrintEndpoint : EndpointHandlerBase<
    PrintApiRequest,
    PrintQuery,
    ProviderPrintResponse,
    PrintApiResponse>
{
    protected override bool NeedTaxPayerFile => true;

    public PrintEndpoint(
        IPresentationMapper<PrintApiRequest, PrintQuery> requestMapper,
        IPresentationMapper<ProviderPrintResponse, PrintApiResponse> responseMapper)
        : base(
            Endpoints.Forms.GetPrint,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] PrintApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new PrintQuery(request.RequestID))),
            cancellationToken);

}
sealed class GetPrintApiRequestMapper : IPresentationMapper<
    PrintApiRequest,
    PrintQuery>
{
    public ValueTask<PrimitiveResult<PrintQuery>> Map(
        PrintApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new PrintQuery(src.RequestID)));
    }
}
sealed class GetPrintApiResponseMapper : IPresentationMapper<
    ProviderPrintResponse,
    PrintApiResponse>
{
    public ValueTask<PrimitiveResult<PrintApiResponse>> Map(
        ProviderPrintResponse src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(
                new PrintApiResponse(
                    src.PrintTemplate,
                    src.DocumentSignature)));
    }
}