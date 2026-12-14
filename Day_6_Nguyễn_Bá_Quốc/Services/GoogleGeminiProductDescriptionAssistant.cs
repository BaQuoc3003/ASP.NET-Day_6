using System.Net.Http.Json;
using System.Text.Json;
using Day_6_Nguyễn_Bá_Quốc.Configuration;
using Microsoft.Extensions.Options;

namespace Day_6_Nguyễn_Bá_Quốc.Services;

public sealed class GoogleGeminiProductDescriptionAssistant : IProductDescriptionAssistant
{
    private readonly HttpClient _httpClient;
    private readonly GoogleAiOptions _options;

    public GoogleGeminiProductDescriptionAssistant(HttpClient httpClient, IOptions<GoogleAiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GenerateDescriptionAsync(
        string productName,
        decimal price,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("Google Gemini API key chưa được cấu hình.");
        }

        var endpoint = _options.Endpoint.Replace(
            "{model}", Uri.EscapeDataString(_options.Model), StringComparison.Ordinal);
        var requestUri = endpoint;
        var request = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new
                        {
                            text = $"Bạn là trợ lý viết nội dung bán hàng. Hãy trả lời bằng tiếng Việt, tạo một mô tả sản phẩm ngắn gọn, hấp dẫn, trung thực và không thêm thông tin kỹ thuật chưa được cung cấp.\n\nTên sản phẩm: {productName}\nGiá tham khảo: {price:N0} VNĐ\nHãy gợi ý mô tả sản phẩm dài 2-4 câu, phù hợp để đăng bán online."
                        }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.7,
                maxOutputTokens = 180
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = JsonContent.Create(request)
        };
        httpRequest.Headers.Add("x-goog-api-key", _options.ApiKey);

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Google Gemini trả về lỗi {(int)response.StatusCode}: {ExtractErrorMessage(responseBody)}");
        }

        using var document = JsonDocument.Parse(responseBody);
        if (!document.RootElement.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0
            || !candidates[0].TryGetProperty("content", out var contentElement)
            || !contentElement.TryGetProperty("parts", out var parts)
            || parts.GetArrayLength() == 0
            || !parts[0].TryGetProperty("text", out var textElement))
        {
            throw new InvalidOperationException("Google Gemini không trả về nội dung mô tả.");
        }

        var content = textElement.GetString();
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("Google Gemini không trả về nội dung mô tả.");
        }

        return content.Trim();
    }

    private static string ExtractErrorMessage(string responseBody)
    {
        try
        {
            using var document = JsonDocument.Parse(responseBody);
            if (document.RootElement.TryGetProperty("error", out var error)
                && error.TryGetProperty("message", out var message))
            {
                return message.GetString() ?? "Không xác định";
            }
        }
        catch (JsonException)
        {
        }

        return "Không xác định";
    }
}
