namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderRetirementStatementRequest(string RetirementStatementId);

public readonly record struct ProviderRetirementStatementResponse(
    string DeathTimeForTemplate,
    string RetirementStatementID,
    string PensionaryID,
    string PersonID,
    string PensionaryStatusID,
    DateTime? RetirementStatementIssueDate,
    DateTime? RetirementStatementIssueConfirmDate,
    DateTime? RetirementStatementRunDate,
    DateTime? RetirementStatementPayConfirmDate,
    DateTime? RetirementStatementRedirectDate,
    int? RetirementStatementBaseDivisionCount,
    int? RetirementStatementSpouseCount,
    int? RetirementStatementChildrenThatGetRightCount,
    int? RetirementStatementChildrenCount,
    int? RetirementStatementRelatedCount,
    int? RetirementStatementSerial,
    string RetirementStatementNo,
    string RetirementStatementDesc,
    string RetirementStatementTypeID,
    string RetirementDocumentID,
    bool? RetirementStatementIsLast,
    bool? RetirementStatementIsLockedForPayment,
    string PensionaryStatusName,
    string RetirementStatementTypeName,
    string RetirementDocumentName,
    decimal? SumRetirementStatementAmount,
    string DocumentSignature,
    decimal? RetiredGroup,
    DateTime? RetirementDate,
    ProviderRetirementStatementRelatedResponse[] RetirementStatementRelatedList,
    ProviderRetirementStatementAmountResponse[] RetirementStatementAmountList);
public readonly record struct ProviderRetirementStatementRelatedResponse
(
    string RetirementStatementRelatedID,
    string RetirementStatementID,
    string PensionaryID,
    string PersonNationalCode,
    string PersonFirstName,
    string PersonLastName,
    string PersonFatherName,
    DateTime? PersonBirthDate,
    string RelationshipWithParentID,
    string RelationshipWithParentName,
    bool? RetirementStatemenRelatedtIsLockedForPayment,
    decimal? HeirRight,
    decimal? MaritalRight,
    decimal? ChildRight,
    decimal? SupplementaryRight,
    decimal? MotenasebSazi);
public readonly record struct ProviderRetirementStatementAmountResponse(
    string RetirementStatementItemId,
    string RetirementStatementItemName,
    decimal? RetirementStatementItemAmount);