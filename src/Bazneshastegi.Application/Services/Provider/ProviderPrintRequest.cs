namespace Bazneshastegi.Application.Services.Provider;

public readonly record struct ProviderPrintRequest(string RequestID);

public readonly record struct ProviderPrintResponse(
    string PrintTemplate,
    string DocumentSignature);