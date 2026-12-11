namespace Chad.Domain.ValueObjects;

public readonly record struct Email
{
    public string Value { get; init; }

    public Email(string value)
    {
        if(string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException($"Invalid email value: {value}");

        Value = value;
    }
}
