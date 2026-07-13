namespace Application.Interfaces;

using Application.DTOs;

public interface IProductService
{
    Task<ProductDto> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto> CreateProductAsync(CreateProductDto productDto);
    Task<ProductDto> UpdateProductAsync(UpdateProductDto productDto);
    Task DeleteProductAsync(int id);
    Task<IEnumerable<ProductDto>> GetProductsAsync(int pageNumber, int pageSize);
}