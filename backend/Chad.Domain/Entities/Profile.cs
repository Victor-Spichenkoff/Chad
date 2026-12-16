using Chad.Domain.Exceptions;

namespace Chad.Domain.Entities;

public class Profile: BaseEntity
{
    public string Name { get; private set; } = null!;

    public Profile() { }

    public Profile(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Profile cannot be null or empty.");

        Name = name;
    }

    public void Update(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Profile cannot be null or empty.");
        Name = name;
    }
}
