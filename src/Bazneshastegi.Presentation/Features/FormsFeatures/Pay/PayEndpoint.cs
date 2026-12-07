using Bazneshastegi.Application.Features.FormsFeature.PayFeature;
using Bazneshastegi.Application.Services.Provider;
using Bazneshastegi.Contracts;
using Bazneshastegi.Contracts.FormsContract.PayContract;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bazneshastegi.Presentation.Features.FormsFeatures.Pay;

sealed class PayEndpoint : EndpointHandlerBase<
    PayApiRequest,
    PayQuery,
    ProviderPayResponse,
    PayApiResponse>
{
    protected override bool NeedTaxPayerFile => true;

    public PayEndpoint(
        IPresentationMapper<PayApiRequest, PayQuery> requestMapper,
        IPresentationMapper<ProviderPayResponse, PayApiResponse> responseMapper)
        : base(
            Endpoints.Forms.GetPay,
            HttpMethod.Get,
            requestMapper,
            responseMapper,
            DefaultResponseFactory.Instance.CreateOk)
    { }

    protected override Delegate EndpointDelegate =>
    (
            [AsParameters] PayApiRequest request,
            ISender sender,
            CancellationToken cancellationToken) => this.CallMediatRHandler(
            sender,
            () => ValueTask.FromResult(PrimitiveResult.Success(new PayQuery(request.PayId))),
            cancellationToken);

}
sealed class GetPayApiRequestMapper : IPresentationMapper<
    PayApiRequest,
    PayQuery>
{
    public ValueTask<PrimitiveResult<PayQuery>> Map(
        PayApiRequest src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(PrimitiveResult.Success(new PayQuery(src.PayId)));
    }
}
sealed class GetPayApiResponseMapper : IPresentationMapper<
    ProviderPayResponse,
    PayApiResponse>
{
    public ValueTask<PrimitiveResult<PayApiResponse>> Map(
        ProviderPayResponse src,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(
            PrimitiveResult.Success(
                new PayApiResponse(
                    src.PayId,
                    src.PayType,
                    src.PensionaryId,
                    src.PersonId,
                    src.PensionaryIsRetired,
                    src.RetirementStatementId,
                    src.PayAmount,
                    src.PayDebitAmount,
                    src.PayCreditAmount,
                    src.PayDate,
                    src.PayConfirmDate,
                    src.CurrentYear,
                    src.CurrentMonth,
                    src.RequestId,
                    src.PersonNationalCode,
                    src.PersonFirstName,
                    src.PersonLastName,
                    src.PersonEmploymentTypeName,
                    src.PersonBankName,
                    src.PersonBankBranchName,
                    src.PersonAccount,
                    src.PayItemList.Select(s => new PensionaryPayItemApiResponse(
                        s.PayItemId,
                        s.PayItemAmount,
                        s.PayItemDate,
                        s.PayId,
                        s.PayItemTypeId,
                        s.PayItemTypeName,
                        s.FinancialItemId,
                        s.RemainedAmount,
                        s.FinancialItemAmount))
                    .ToArray())));
    }
}