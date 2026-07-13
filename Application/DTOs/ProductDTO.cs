namespace Application.DTOs;

public record ProductDto(int Id, string Name, decimal Price, string Description);
public record CreateProductDto(string Name, decimal Price, string Description);
public record UpdateProductDto(int Id, string Name, decimal Price, string Description);
