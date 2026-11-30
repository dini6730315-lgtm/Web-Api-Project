using Entities;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int minPrice, int maxPrice, int position, int skip, int?[] categoryIds, string? desc);



    }
}
