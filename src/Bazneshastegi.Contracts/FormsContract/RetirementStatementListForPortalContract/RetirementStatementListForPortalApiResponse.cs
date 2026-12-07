namespace Bazneshastegi.Contracts.FormsContract.RetirementStatementListForPortalContract;
public readonly record struct RetirementStatementListForPortalApiResponse(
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