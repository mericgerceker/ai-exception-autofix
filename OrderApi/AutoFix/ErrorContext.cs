public record ErrorContext(
    string ExceptionType,
    string Message,
    string StackTrace,
    string Request,
    string Signature);
