namespace Chad.Application.DTOs.Model;


public record ModelResponse
{
    public Guid Id { get; set; }
    public string BaseUrl { get; set; }
    public string ModelName { get; set; }
    public string ModelLabel { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; }
    public bool IsUserExclusive { get; set; }
    public Guid? ProfileId { get; set; }
    Guid? Profile { get; set; }
}


public record ModelResponseWithApiKey
{
    public Guid Id { get; set; }
    public string BaseUrl { get; set; }
    public string ModelName { get; set; }
    public string? ModelLabel { get; set; }
    public string ApiKey { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; }
    public bool IsUserExclusive { get; set; }
    public Guid? ProfileId { get; set; }
    Guid? Profile { get; set; }
}
