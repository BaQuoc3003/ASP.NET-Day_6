namespace Day_6_Nguyễn_Bá_Quốc.Configuration;

public sealed class GoogleAiOptions
{
    public const string SectionName = "GoogleAI";

    public string ApiKey { get; set; } = string.Empty;

    public string Model { get; set; } = "gemini-2.0-flash";

    public string Endpoint { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
}
