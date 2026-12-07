namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderPayRequest(string PayId);

public readonly record struct ProviderPayResponse(
    string PayId,
    string PayType,
    string PensionaryId,
    string PersonId,
    bool? PensionaryIsRetired,
    string RetirementStatementId,
    decimal? PayAmount,
    decimal? PayDebitAmount,
    decimal? PayCreditAmount,
    DateTime? PayDate,
    DateTime? PayConfirmDate,
    int? CurrentYear,
    int? CurrentMonth,
    string RequestId,
    string PersonNationalCode,
    string PersonFirstName,
    string PersonLastName,
    string PersonEmploymentTypeName,
    string PersonBankName,
    string PersonBankBranchName,
    string PersonAccount,
    ProviderPensionaryPayItemResponse[] PayItemList);

public readonly record struct ProviderPensionaryPayItemResponse(
    string PayItemId,
    decimal? PayItemAmount,
    DateTime? PayItemDate,
    string PayId,
    string PayItemTypeId,
    string PayItemTypeName,
    string FinancialItemId,
    decimal? RemainedAmount,
    decimal? FinancialItemAmount);