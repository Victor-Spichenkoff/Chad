namespace Chad.Domain.Exceptions;

public class NotFoundException(string message) : ChatException(message)
{ }
