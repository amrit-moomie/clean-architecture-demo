using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _productService.GetAllProductsAsync());

    [HttpGet("page/{pageNumber}/size/{pageSize}")]
    public async Task<IActionResult> GetProducts(int pageNumber, int pageSize)
    {
        var products = await _productService.GetProductsAsync(pageNumber, pageSize);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _productService.GetProductByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = await _productService.CreateProductAsync(dto);
        return Ok(product);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProductDto dto)
    {
        var product = await _productService.UpdateProductAsync(dto);
        return Ok(product);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> changePrice(int id, [FromBody] decimal newPrice)
    {
        await _productService.UpdateProductAsync(new UpdateProductDto
        {
            Id = id,
            Price = newPrice
        });

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok();
    }
}
