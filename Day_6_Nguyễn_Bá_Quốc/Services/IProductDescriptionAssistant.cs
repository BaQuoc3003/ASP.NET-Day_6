namespace Day_6_Nguyễn_Bá_Quốc.Services;

public interface IProductDescriptionAssistant
{
    Task<string> GenerateDescriptionAsync(string productName, decimal price, CancellationToken cancellationToken = default);
}
