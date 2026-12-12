using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repository.Models;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        MyDataBaseContext db;


        public ProductRepository(MyDataBaseContext db)
        {
            this.db = db;
        }

        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int? minPrice, int? maxPrice, int position, int skip, int?[] categoryIds, string? desc)
        {
            bool filterByCategory = categoryIds != null && categoryIds.Length > 0;

            var query = db.Products.Where(product =>
                (desc == null || product.Description.Contains(desc))
                && (minPrice == null || product.Price >= minPrice)
                && (maxPrice == null || product.Price <= maxPrice)
                && (!filterByCategory || categoryIds.Contains(product.CategoryId)))
                .OrderBy(product => product.Price);

            List<Product> products = await query.Skip((position - 1) * skip)
                .Take(skip).Include(product => product.Category).ToListAsync();
            int total = await query.CountAsync();
            return (products, total);
        }

    }
}
