using Bazneshastegi.Application.Features.FormsFeature.GetAllRequestsForPortalFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.ActiveFacilitiesOfPersonContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.OpenRequests;

sealed class OpenRequestsEndpoint : EndpointHandlerBase<
    OpenRequestsApiRequest,
    GetOpenRequestsForPortalQuery,
    ProviderOpenRequestsResponse[],
    OpenRequestsApiResponse[]>
{
    protected override bool NeedTaxPayerFile => true;

    public OpenRequestsEndpoint(
        IPresentationMapper<OpenRequestsApiRequest, GetOpenRequestsForPortalQuery> requestMapper,
        IPresentationMapper<ProviderOpenRequestsResponse[], OpenRequestsApiResponse[]> responseMapper)
        : base(
            Endpoints.Forms.GetAllRequestsForPortal,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] OpenRequestsApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new GetOpenRequestsForPortalQuery())),
            cancellationToken);

}
sealed class GetOpenRequestsApiRequestMapper : IPresentationMapper<
    OpenRequestsApiRequest,
    GetOpenRequestsForPortalQuery>
{
    public ValueTask<PrimitiveResult<GetOpenRequestsForPortalQuery>> Map(
        OpenRequestsApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new GetOpenRequestsForPortalQuery()));
    }
}
sealed class GetOpenRequestsApiResponseMapper : IPresentationMapper<
    ProviderOpenRequestsResponse[],
    OpenRequestsApiResponse[]>
{
    public ValueTask<PrimitiveResult<OpenRequestsApiResponse[]>> Map(
        ProviderOpenRequestsResponse[] src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(src.Select(s => new OpenRequestsApiResponse(
                s.RequestID,
                s.PersonID,
                s.PersonnelID,
                s.NationalCode,
                s.PersonFirstName,
                s.PersonLastName,
                s.RequestDate,
                s.RequestTypeID,
                s.RequestText,
                s.InsertUserID,
                s.UpdateUserID,
                s.RequestFrom,
                s.State,
                s.StateName,
                s.RequestTypeName,
                s.RequestTypeNameFa,
                s.RequestNO,
                s.ConditionValue,
                s.IsLocked,
                s.LockedUserID,
                s.Page,
                s.ExpertUserName,
                s.Conditions,
                s.IsPrintable)).ToArray()));
    }
}