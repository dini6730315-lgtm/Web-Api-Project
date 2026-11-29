using System;

public class Mapper:Profile
{
	protected Mapper()
	{
		CreateMap<User, UserDTO>();
        CreateMap<Order, OrderDTO>();
        CreateMap<Product, ProductDTO>();
        Reverse Map;
		
	}
}
