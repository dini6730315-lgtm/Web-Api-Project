using System;
using AutoMapper;
using DTOs;
using Entities;
using Repository.Models;

public class Mapper:Profile
{
	public Mapper()
	{

        CreateMap<Category, CategoryDTO>().ReverseMap();
        CreateMap<UserRequestDTO, User>().ReverseMap();
        CreateMap<User, UserResponseDTO>().ReverseMap();
        CreateMap<LoginUserRequestDTO, Login>().ReverseMap();
        CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
        CreateMap<Order, OrderDTOResponse>().ReverseMap();
        CreateMap<OrderItemRequestDTO, OrderItem>().ReverseMap();
        CreateMap<OrderItem, OrderItemResponseDTO>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
        CreateMap<OrderDTORequest, Order>().ReverseMap();

    }
}
