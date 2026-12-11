namespace Chad.Domain.Exceptions;

public class UnprocessableEntity(string message): ChatException(message)
{ }
