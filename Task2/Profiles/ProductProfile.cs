using AutoMapper;
using Task2.Data.Models;
using Task2.Models.DTOs;

namespace Task2.API.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductCreateDto, Product>();
        }
    }
}
