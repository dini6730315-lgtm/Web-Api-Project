using System;
using AutoMapper;
using Entities;
using Repository.Models;

public class Mapper:Profile
{
	protected Mapper()
	{
		
		CreateMap<User, UserDTO>().ReverseMap();
        CreateMap<Order, OrderDTO>().ReverseMap();
        CreateMap<Product, ProductDTO>().ReverseMap();
		CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
        CreateMap<Category, CategoryDTO>().ReverseMap();


    }
}
