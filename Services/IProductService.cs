using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;

namespace Services
{
    public interface IProductService
    {
     Task<(List<Product> Items, int TotalCount)> GetProduct(int minPrice, int maxPrice, int position, int skip, int?[] categoryIds, string? desc);
    }
}
