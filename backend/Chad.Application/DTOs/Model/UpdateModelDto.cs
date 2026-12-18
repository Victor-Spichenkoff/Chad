namespace Chad.Application.DTOs.Model;

public class UpdateModelDto
{
    public string BaseUrl { get; set; }
    public string ModelName { get; set; }
    public string? ModelLabel { get; set; }
    public string ApiKey { get; set; }
    public int Priority { get; set; }
}


public record UpdatePriority(int NewPriority);
