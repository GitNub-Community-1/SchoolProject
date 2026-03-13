using AutoMapper;
using Domain.Dtos;
using Models;

namespace Infastructure.AutoMapper;


public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<ListingCreatDto,Listing>().ReverseMap();
        CreateMap<ListingDto,Listing>().ReverseMap();
        CreateMap<MainCategoryCreatDto,MainCategory>().ReverseMap();
        CreateMap<MainCategoryDto,MainCategory>().ReverseMap();
        CreateMap<SubcategoryCreatDto,Subcategory>().ReverseMap();
        CreateMap<SubcategoryDto,Subcategory>().ReverseMap();
        CreateMap<UserDto,User>().ReverseMap();
    }
}