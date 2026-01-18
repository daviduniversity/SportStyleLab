using AutoMapper;
using SportStyle.Catalog.DTOs;
using SportStyle.Catalog.Models;

namespace SportStyle.Catalog.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand.Name));
            
            CreateMap<CreateProductDto, Product>();
        }
    }
}