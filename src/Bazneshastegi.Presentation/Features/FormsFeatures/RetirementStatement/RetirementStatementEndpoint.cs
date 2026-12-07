using Bazneshastegi.Application.Features.FormsFeature.RetirementStatementFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.RetirementStatementContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.RetirementStatement;

sealed class RetirementStatementEndpoint : EndpointHandlerBase<
    RetirementStatementApiRequest,
    RetirementStatementQuery,
    ProviderRetirementStatementResponse,
    RetirementStatementApiResponse>
{
    protected override bool NeedTaxPayerFile => true;

    public RetirementStatementEndpoint(
        IPresentationMapper<RetirementStatementApiRequest, RetirementStatementQuery> requestMapper,
        IPresentationMapper<ProviderRetirementStatementResponse, RetirementStatementApiResponse> responseMapper)
        : base(
            Endpoints.Forms.GetRetirementStatement,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] RetirementStatementApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new RetirementStatementQuery(request.RetirementStatementId))),
            cancellationToken);

}
sealed class GetRetirementStatementApiRequestMapper : IPresentationMapper<
    RetirementStatementApiRequest,
    RetirementStatementQuery>
{
    public ValueTask<PrimitiveResult<RetirementStatementQuery>> Map(
        RetirementStatementApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new RetirementStatementQuery(src.RetirementStatementId)));
    }
}
sealed class GetRetirementStatementApiResponseMapper : IPresentationMapper<
    ProviderRetirementStatementResponse,
    RetirementStatementApiResponse>
{
    public ValueTask<PrimitiveResult<RetirementStatementApiResponse>> Map(
        ProviderRetirementStatementResponse src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(new RetirementStatementApiResponse(
                src.DeathTimeForTemplate,
                src.RetirementStatementID,
                src.PensionaryID,
                src.PersonID,
                src.PensionaryStatusID,
                src.RetirementStatementIssueDate,
                src.RetirementStatementIssueConfirmDate,
                src.RetirementStatementRunDate,
                src.RetirementStatementPayConfirmDate,
                src.RetirementStatementRedirectDate,
                src.RetirementStatementBaseDivisionCount,
                src.RetirementStatementSpouseCount,
                src.RetirementStatementChildrenThatGetRightCount,
                src.RetirementStatementChildrenCount,
                src.RetirementStatementRelatedCount,
                src.RetirementStatementSerial,
                src.RetirementStatementNo,
                src.RetirementStatementDesc,
                src.RetirementStatementTypeID,
                src.RetirementDocumentID,
                src.RetirementStatementIsLast,
                src.RetirementStatementIsLockedForPayment,
                src.PensionaryStatusName,
                src.RetirementStatementTypeName,
                src.RetirementDocumentName,
                src.SumRetirementStatementAmount,
                src.DocumentSignature,
                src.RetiredGroup,
                src.RetirementDate,
                src.RetirementStatementRelatedList.Select(s => new RetirementStatementRelatedApiResponse(
                    s.RetirementStatementRelatedID,
                    s.RetirementStatementID,
                    s.PensionaryID,
                    s.PersonNationalCode,
                    s.PersonFirstName,
                    s.PersonLastName,
                    s.PersonFatherName,
                    s.PersonBirthDate,
                    s.RelationshipWithParentID,
                    s.RelationshipWithParentName,
                    s.RetirementStatemenRelatedtIsLockedForPayment,
                    s.HeirRight,
                    s.MaritalRight,
                    s.ChildRight,
                    s.SupplementaryRight,
                    s.MotenasebSazi)).ToArray(),
                src.RetirementStatementAmountList.Select(s => new RetirementStatementAmountApiResponse(
                    s.RetirementStatementItemId,
                    s.RetirementStatementItemName,
                    s.RetirementStatementItemAmount)).ToArray())));
    }
}