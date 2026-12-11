namespace Chad.Domain.Exceptions;

public class InternalServerException(string message): ChatException(message)
{ }
