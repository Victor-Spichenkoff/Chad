namespace Chad.Domain.Entities;

public class Model: BaseEntity
{
    public string BaseUrl { get; private set; }
    public string ModelName { get; private set; }
    public string? ModelLabel { get; private set; }
    public string ApiKey { get; private set; }
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }

    public Model(string baseUrl, string modelName, string modelLabel, string apiKey, int priority)
    {
        BaseUrl = baseUrl;
        ModelName = modelName;
        ModelLabel = modelLabel;
        ApiKey = apiKey;
        Priority = priority;
        IsActive = true;
    }
}
