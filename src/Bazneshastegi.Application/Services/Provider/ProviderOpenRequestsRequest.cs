using System.Text.Json;

namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderOpenRequestsRequest(
    string PersonID,
    string RequestID,
    string RequestDateFrom,
    string RequestDateTo,
    string RequestNO);

public readonly record struct ProviderOpenRequestsResponse(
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