namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderRetirementStatementListForPortalRequest(string PersonId);

public readonly record struct ProviderRetirementStatementListForPortalResponse(
    string RetirementStatementId,
    string PensionaryId,
    string PersonId,
    DateTime? PersonDeathDate,
    DateTime? DeathTimeForTemplate,
    DateTime? RetirementStatementIssueDate,
    DateTime? RetirementStatementIssueConfirmDate,
    DateTime? RetirementStatementRunDate,
    DateTime? RetirementStatementPayConfirmDate,
    string RetirementStatementNo,
    int? RetirementStatementSerial,
    string RetirementStatementTypeId,
    string RetirementStatementTypeName,
    bool? RetirementStatementIsLast);