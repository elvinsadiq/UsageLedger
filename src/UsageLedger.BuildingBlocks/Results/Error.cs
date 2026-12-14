namespace UsageLedger.BuildingBlocks.Results;

public sealed record Error(string Code, string Detail, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Validation(string code, string detail) =>
        new(code, detail, ErrorType.Validation);

    public static Error NotFound(string code, string detail) =>
        new(code, detail, ErrorType.NotFound);

    public static Error Conflict(string code, string detail) =>
        new(code, detail, ErrorType.Conflict);

    public static Error Failure(string code, string detail) =>
        new(code, detail, ErrorType.Failure);
}
