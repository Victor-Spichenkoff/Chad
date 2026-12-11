using Chad.Domain.Exceptions;

namespace Chad.Domain.Entities;

public class Profile: BaseEntity
{
    public string Name { get; private set; }

    public Profile(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Profile cannot be null or empty.");
        
        Name = name;
    }
}
