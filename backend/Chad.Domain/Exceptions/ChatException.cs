namespace Chad.Domain.Exceptions;

// Exceção base
public abstract class ChatException: Exception
{
    protected ChatException(string message) : base(message)
    { }
}
