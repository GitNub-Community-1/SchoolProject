using AutoMapper;
using Domain.DTOs;
using Domain.Entities;

namespace Infrastructure.AutoMapper;

public class MapperProfile: Profile
{
    public  MapperProfile()
    {
        CreateMap<Category, CategoryDto>().ReverseMap();
    }
}