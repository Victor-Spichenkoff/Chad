namespace Chad.Application.Utils.Format;

public static class FormatApiKey
{
    public static string FromPlaiToFirst6Digits(string apiKey)
    {
        return apiKey.Length <= 6 ? "******" : apiKey.Substring(0, 6) + "***********";
    }
}
