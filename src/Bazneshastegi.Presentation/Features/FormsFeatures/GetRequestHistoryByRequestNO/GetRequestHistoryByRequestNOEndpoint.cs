using Bazneshastegi.Application.Features.FormsFeature.GetRequestHistoryByRequestNOFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.GetRequestHistoryByRequestNOContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.GetRequestHistoryByRequestNO;

sealed class GetRequestHistoryByRequestNOEndpoint : EndpointHandlerBase<
    GetRequestHistoryByRequestNOApiRequest,
    GetRequestHistoryByRequestNOQuery,
    ProviderGetRequestHistoryByRequestNOResponse[],
    GetRequestHistoryByRequestNOApiResponse[]>
{
    protected override bool NeedTaxPayerFile => true;

    public GetRequestHistoryByRequestNOEndpoint(
        IPresentationMapper<GetRequestHistoryByRequestNOApiRequest, GetRequestHistoryByRequestNOQuery> requestMapper,
        IPresentationMapper<ProviderGetRequestHistoryByRequestNOResponse[], GetRequestHistoryByRequestNOApiResponse[]> responseMapper)
        : base(
            Endpoints.Forms.GetRequestHistoryByRequestNO,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] GetRequestHistoryByRequestNOApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new GetRequestHistoryByRequestNOQuery(request.RequestNO))),
            cancellationToken);

}
sealed class GetGetRequestHistoryByRequestNOApiRequestMapper : IPresentationMapper<
    GetRequestHistoryByRequestNOApiRequest,
    GetRequestHistoryByRequestNOQuery>
{
    public ValueTask<PrimitiveResult<GetRequestHistoryByRequestNOQuery>> Map(
        GetRequestHistoryByRequestNOApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new GetRequestHistoryByRequestNOQuery(src.RequestNO)));
    }
}
sealed class GetGetRequestHistoryByRequestNOApiResponseMapper : IPresentationMapper<
    ProviderGetRequestHistoryByRequestNOResponse[],
    GetRequestHistoryByRequestNOApiResponse[]>
{
    public ValueTask<PrimitiveResult<GetRequestHistoryByRequestNOApiResponse[]>> Map(
        ProviderGetRequestHistoryByRequestNOResponse[] src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(
                src.Select(data => new GetRequestHistoryByRequestNOApiResponse(
                    data.RequestID,
                    data.StateName,
                    data.Accept,
                    data.Date,
                    data.Description,
                    data.FirstName,
                    data.LastName,
                    data.RoleName)).ToArray()));
    }
}