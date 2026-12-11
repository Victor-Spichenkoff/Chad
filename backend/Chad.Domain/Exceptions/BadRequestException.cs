namespace Chad.Domain.Exceptions;

public class BadRequestException(string message): ChatException(message)
{ }
