using System.Text.Json;

namespace Bazneshastegi.Contracts.FormsContract.ActiveFacilitiesOfPersonContract;

public readonly record struct OpenRequestsApiResponse(
    string RequestID,
    string PersonID,
    JsonElement? PersonnelID,
    string NationalCode,
    string PersonFirstName,
    string PersonLastName,
    DateTime RequestDate,
    string RequestTypeID,
    string RequestText,
    JsonElement? InsertUserID,
    JsonElement? UpdateUserID,
    JsonElement? RequestFrom,
    int State,
    string StateName,
    string RequestTypeName,
    string RequestTypeNameFa,
    string RequestNO,
    JsonElement? ConditionValue,
    bool IsLocked,
    JsonElement? LockedUserID,
    string Page,
    string ExpertUserName,
    JsonElement[] Conditions,
    bool IsPrintable);