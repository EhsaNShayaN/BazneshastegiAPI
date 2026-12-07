namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderGetRequestHistoryByRequestNORequest(string RequestNO);

public readonly record struct ProviderGetRequestHistoryByRequestNOResponse(
    string RequestID,
    string StateName,
    string Accept,
    DateTime? Date,
    string Description,
    string FirstName,
    string LastName,
    string RoleName);
