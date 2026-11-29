public class ErrorContextBuilder
{
    public ErrorContext Build(Exception ex, HttpContext http)
    {
        var firstFrame = ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim() ?? "";

        return new ErrorContext(
            ExceptionType: ex.GetType().Name,
            Message: ex.Message,
            StackTrace: ex.ToString(),
            Request: $"{http.Request.Method} {http.Request.Path}",
            Signature: $"{ex.GetType().Name}|{firstFrame}");
    }
}
