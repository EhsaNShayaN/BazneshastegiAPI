namespace Bazneshastegi.Contracts.FormsContract.PrintContract;

public readonly record struct PrintApiResponse(
    string PrintTemplate,
    string DocumentSignature);