using AutoMapper;
using Application.DTOs;
using Domain.Entities;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>(); //  When Data is fetched from the database, it will be mapped to ProductDto
        CreateMap<CreateProductDto, Product>(); // When a new product is created, the CreateProductDto will be mapped to Product entity
        CreateMap<UpdateProductDto, Product>(); // When a product is updated, the UpdateProductDto will be mapped to Product entity
    }
}