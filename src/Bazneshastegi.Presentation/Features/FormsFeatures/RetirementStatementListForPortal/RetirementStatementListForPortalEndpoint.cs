using Bazneshastegi.Application.Features.FormsFeature.RetirementStatementListForPortalFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.RetirementStatementListForPortalContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.RetirementStatementListForPortal;

sealed class RetirementStatementListForPortalEndpoint : EndpointHandlerBase<
    RetirementStatementListForPortalApiRequest,
    RetirementStatementListForPortalQuery,
    ProviderRetirementStatementListForPortalResponse[],
    RetirementStatementListForPortalApiResponse[]>
{
    protected override bool NeedTaxPayerFile => true;

    public RetirementStatementListForPortalEndpoint(
        IPresentationMapper<RetirementStatementListForPortalApiRequest, RetirementStatementListForPortalQuery> requestMapper,
        IPresentationMapper<ProviderRetirementStatementListForPortalResponse[], RetirementStatementListForPortalApiResponse[]> responseMapper)
        : base(
            Endpoints.Forms.GetRetirementStatementListForPortal,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] RetirementStatementListForPortalApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new RetirementStatementListForPortalQuery())),
            cancellationToken);

}
sealed class GetRetirementStatementListForPortalApiRequestMapper : IPresentationMapper<
    RetirementStatementListForPortalApiRequest,
    RetirementStatementListForPortalQuery>
{
    public ValueTask<PrimitiveResult<RetirementStatementListForPortalQuery>> Map(
        RetirementStatementListForPortalApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new RetirementStatementListForPortalQuery()));
    }
}
sealed class GetRetirementStatementListForPortalApiResponseMapper : IPresentationMapper<
    ProviderRetirementStatementListForPortalResponse[],
    RetirementStatementListForPortalApiResponse[]>
{
    public ValueTask<PrimitiveResult<RetirementStatementListForPortalApiResponse[]>> Map(
        ProviderRetirementStatementListForPortalResponse[] src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(
                src.Select(data => new RetirementStatementListForPortalApiResponse(
                    data.RetirementStatementId,
                    data.PensionaryId,
                    data.PersonId,
                    data.PersonDeathDate,
                    data.DeathTimeForTemplate,
                    data.RetirementStatementIssueDate,
                    data.RetirementStatementIssueConfirmDate,
                    data.RetirementStatementRunDate,
                    data.RetirementStatementPayConfirmDate,
                    data.RetirementStatementNo,
                    data.RetirementStatementSerial,
                    data.RetirementStatementTypeId,
                    data.RetirementStatementTypeName,
                    data.RetirementStatementIsLast)).ToArray()));
    }
}