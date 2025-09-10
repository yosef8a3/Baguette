
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.ActionResults;

public class BaguetteBackendResult : IActionResult
{
    private readonly object _result;
    private readonly int _statusCode;

    public BaguetteBackendResult(string message, int statusCode = 200)
    {
        _statusCode = statusCode;
        _result = new BaguetteBackendResultBodyStructure
        {
            Result = new { },
            Messages = new string[] { message },
        };
    }

    public BaguetteBackendResult(object result, int statusCode = 200)
    {
        _statusCode = statusCode;
        _result = new BaguetteBackendResultBodyStructure
        {
            Result = result ?? new { },
            Messages = new string[] { },
        };
    }

    public BaguetteBackendResult(string[] messages, int statusCode = 200)
    {
        _statusCode = statusCode;
        _result = new BaguetteBackendResultBodyStructure
        {
            Result = new { },
            Messages = messages,
        };
    }

    public BaguetteBackendResult(object result, string[] messages, int statusCode)
    {
        _statusCode = statusCode;
        _result = new BaguetteBackendResultBodyStructure
        {
            Result = result ?? new { },
            Messages = messages,
        };
    }

    public BaguetteBackendResult(object result, string message, int statusCode = 200)
    {
        _statusCode = statusCode;
        _result = new BaguetteBackendResultBodyStructure
        {
            Result = result ?? new { },
            Messages = new string[] { message },
        };
    }

    public async Task ExecuteResultAsync(ActionContext context)
    {
        var objectResult = new ObjectResult(_result)
        {
            StatusCode = _statusCode
        };

        await objectResult.ExecuteResultAsync(context);
    }
}