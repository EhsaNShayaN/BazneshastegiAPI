namespace Bazneshastegi.Contracts.FormsContract.GetRequestHistoryByRequestNOContract;
public readonly record struct GetRequestHistoryByRequestNOApiResponse(
    string RequestID,
    string StateName,
    string Accept,
    DateTime? Date,
    string Description,
    string FirstName,
    string LastName,
    string RoleName);