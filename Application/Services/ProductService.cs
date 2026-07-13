using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Interfaces;
using Domain.Entities;
public class ProductService : IProductService
{
    public readonly IProductRepository _productRepository;
    public readonly IMapper _mapper;
    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto productDto)
    {
        var product = _mapper.Map<Product>(productDto);
        await _productRepository.AddAsync(product);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        await _productRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return _mapper.Map<ProductDto>(product);
    }

    public Task<IEnumerable<ProductDto>> GetProductsAsync(int pageNumber, int pageSize)
    {
        var products = _productRepository.GetProducts(pageNumber, pageSize);
        return products.ContinueWith(t => _mapper.Map<IEnumerable<ProductDto>>(t.Result));
    }

    public async Task<ProductDto> UpdateProductAsync(UpdateProductDto productDto)
    {
        var product = _mapper.Map<Product>(productDto);
        await _productRepository.UpdateAsync(product);
        return _mapper.Map<ProductDto>(product);
    }
}