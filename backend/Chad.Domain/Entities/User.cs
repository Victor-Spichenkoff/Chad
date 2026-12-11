using Chad.Domain.Entities;
using Chad.Domain.ValueObjects;

namespace Chad.Domain.Entities;

public class User: BaseEntity
{
    public Email Email { get; protected set; }
    public string PasswordHash { get; protected set; } = null!;

    public User() { }

    public User(Email email, string passwordHash)
    {
        Email = email;
        PasswordHash = passwordHash;
    }

    public void UpdateEmail(Email email)
    {
        Email = email;
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
