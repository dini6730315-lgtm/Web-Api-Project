using System;

public class Mapper:Profile
{
	protected Mapper()
	{
		CreateMap<User, UserDTO>();
        CreateMap<Order, OrderDTO>();
        CreateMap<Product, ProductDTO>();
        //Is 'Reverse Map;' a typo? It isn't valid C#. Should it be ReverseMap() on the CreateMap calls?
        Reverse Map;
		
	}
}
