using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;

namespace Ecom.Api.Mapping
{
    public class ProductMapping :Profile
    {
        public ProductMapping() 
        {
            CreateMap<Product,ProductDto>()
                .ForMember(x=>x.CategoryName,op=>op.MapFrom(src=>src.Category.Name)).ReverseMap();
            CreateMap<Photo,PhotoDto>().ReverseMap();
            CreateMap<Product,AddProductDto>()
                .ForMember(x=>x.Photo,op=>op.Ignore()).ReverseMap();
            CreateMap<Product, UpdateProductDto>()
             .ForMember(x => x.Photo, op => op.Ignore()).ReverseMap();
        }
    }
}
