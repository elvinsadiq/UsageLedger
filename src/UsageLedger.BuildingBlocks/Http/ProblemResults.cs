using Microsoft.AspNetCore.Http;
using UsageLedger.BuildingBlocks.Results;

namespace UsageLedger.BuildingBlocks.Http;

public static class ProblemResults
{
    public static IResult ToProblem(Error error)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation failed"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict detected"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected failure")
        };

        return Microsoft.AspNetCore.Http.Results.Problem(
            title: title,
            detail: error.Detail,
            statusCode: statusCode,
            extensions: new Dictionary<string, object?>
            {
                ["errorCode"] = error.Code
            });
    }
}
