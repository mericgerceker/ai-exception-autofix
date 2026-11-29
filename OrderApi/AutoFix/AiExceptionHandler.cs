public class AiExceptionHandler(
    Channel<ErrorContext> channel,
    ErrorContextBuilder contextBuilder) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var context = contextBuilder.Build(exception, httpContext);
        await channel.Writer.WriteAsync(context, ct);

        return false; // Kullanıcıya standart hata yanıtı dönmeye devam etsin
    }
}
