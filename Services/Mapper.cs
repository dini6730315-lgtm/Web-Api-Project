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
        CreateMap<UserRequestDTO, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Orders, opt => opt.Ignore())
            .ReverseMap();
        CreateMap<User, UserResponseDTO>().ReverseMap();
        CreateMap<LoginUserRequestDTO, Login>().ReverseMap();
        CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
        // The entity has OrderSum (money) and Date (DateOnly); the DTOs have TotalSum and Date (DateTime).
        CreateMap<Order, OrderResponseDTO>()
            .ForCtorParam("TotalSum", opt => opt.MapFrom(src => src.OrderSum))
            .ForCtorParam("Date", opt => opt.MapFrom(src => src.Date.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToDateTime(TimeOnly.MinValue)))
            .ReverseMap();
        CreateMap<OrderItemRequestDTO, OrderItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.OrderId, opt => opt.Ignore())
            .ForMember(dest => dest.Order, opt => opt.Ignore())
            .ForMember(dest => dest.Product, opt => opt.Ignore())
            .ReverseMap();
        CreateMap<OrderItem, OrderItemResponseDTO>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
        CreateMap<OrderRequestDTO, Order>()
            .ForMember(dest => dest.OrderSum, opt => opt.MapFrom(src => src.TotalSum))
            .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.Date)))
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ReverseMap();

    }
}
