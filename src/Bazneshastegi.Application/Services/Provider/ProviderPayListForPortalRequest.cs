namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderPayListForPortalRequest(string PersonId, string PayType);

public readonly record struct ProviderPayListForPortalResponse(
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
    string PersonAccount);