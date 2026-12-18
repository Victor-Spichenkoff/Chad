using Chad.Domain.Exceptions;

namespace Chad.Domain.Entities;

public class Model: BaseEntity
{
    public string BaseUrl { get; private set; } = null!;
    public string ModelName { get; private set; } = null!;
    public string? ModelLabel { get; private set; }
    public string EncryptedApiKey { get; private set; } = null!;
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }

    public bool IsUserExclusive { get; private set; }
    public Guid ProfileId { get; private set; }
    public Profile? Profile { get; private set; }



    public Model() { }

    public Model(string baseUrl, string modelName, string modelLabel, string encryptedApiKey, int priority, Guid? profileId)
    {
        BaseUrl = baseUrl;
        ModelName = modelName;
        ModelLabel = modelLabel;
        EncryptedApiKey = encryptedApiKey;
        Priority = priority;
        IsActive = true;
        if (profileId != null)
        {
            IsUserExclusive = true;
            ProfileId = profileId.Value;
        }
    }

    public void Update(string baseUrl, string modelName, string modelLabel, string apiKey, int priority)
    {
        BaseUrl = baseUrl;
        ModelName = modelName;
        ModelLabel = modelLabel;
        EncryptedApiKey = apiKey;
        Priority = priority;
    }

    public void SetPriority(int newPriority)
    {
        if(newPriority < 0)
            throw new BadRequestException("Priority cannot be negative");

        Priority = newPriority;
    }
}
