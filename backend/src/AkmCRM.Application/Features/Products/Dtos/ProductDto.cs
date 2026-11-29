namespace AkmCRM.Application.Features.Products;

public record ProductDto(int Id, string ProductName, int Stock, int Order, bool Status);
