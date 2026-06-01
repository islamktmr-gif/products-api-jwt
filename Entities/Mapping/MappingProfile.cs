using AutoMapper;
using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //CreateMap<Product, ProductDto>();
            //CreateMap<ProductDto, Product>();

            //CreateMap<List<Product>, List<ProductDto>>();
            //CreateMap<List<ProductDto>, List<Product>>();

            //CreateMap<User, UserDto>();
            //CreateMap<UserDto, User>();

            //CreateMap<Role, RoleDto>();
            //CreateMap<RoleDto, Role>();

            //CreateMap<List<Role>, List<RoleDto>>();
            //CreateMap<List<RoleDto>, List<Role>>();

            //CreateMap<List<User>, List<UserDto>>();
            //CreateMap<List<UserDto>, List<User>>();

            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<RegisterRequest, User>().ReverseMap();
        }
    }
}
