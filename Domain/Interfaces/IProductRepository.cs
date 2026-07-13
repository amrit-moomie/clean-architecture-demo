namespace Domain.Interfaces;

using Domain.Entities;

public interface IProductRepository
{
    Task<Product> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);

    Task<IEnumerable<Product>> GetProducts(int pageNumber, int pageSize);
}