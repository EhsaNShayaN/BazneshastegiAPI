using Bazneshastegi.Application.Features.FormsFeature.PayListForPortalFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.PayListForPortalContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.PayListForPortal;

sealed class PayListForPortalEndpoint : EndpointHandlerBase<
    PayListForPortalApiRequest,
    PayListForPortalQuery,
    ProviderPayListForPortalResponse[],
    PayListForPortalApiResponse[]>
{
    protected override bool NeedTaxPayerFile => true;

    public PayListForPortalEndpoint(
        IPresentationMapper<PayListForPortalApiRequest, PayListForPortalQuery> requestMapper,
        IPresentationMapper<ProviderPayListForPortalResponse[], PayListForPortalApiResponse[]> responseMapper)
        : base(
            Endpoints.Forms.GetPayListForPortal,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] PayListForPortalApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new PayListForPortalQuery(request.PayType))),
            cancellationToken);

}
sealed class GetPayListForPortalApiRequestMapper : IPresentationMapper<
    PayListForPortalApiRequest,
    PayListForPortalQuery>
{
    public ValueTask<PrimitiveResult<PayListForPortalQuery>> Map(
        PayListForPortalApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new PayListForPortalQuery(src.PayType)));
    }
}
sealed class GetPayListForPortalApiResponseMapper : IPresentationMapper<
    ProviderPayListForPortalResponse[],
    PayListForPortalApiResponse[]>
{
    public ValueTask<PrimitiveResult<PayListForPortalApiResponse[]>> Map(
        ProviderPayListForPortalResponse[] src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(
                src.Select(data => new PayListForPortalApiResponse(
                    data.PayId,
                    data.PayType,
                    data.PensionaryId,
                    data.PersonId,
                    data.PensionaryIsRetired,
                    data.RetirementStatementId,
                    data.PayAmount,
                    data.PayDebitAmount,
                    data.PayCreditAmount,
                    data.PayDate,
                    data.PayConfirmDate,
                    data.CurrentYear,
                    data.CurrentMonth,
                    data.RequestId,
                    data.PersonNationalCode,
                    data.PersonFirstName,
                    data.PersonLastName,
                    data.PersonEmploymentTypeName,
                    data.PersonBankName,
                    data.PersonBankBranchName,
                    data.PersonAccount))
                .ToArray()));
    }
}