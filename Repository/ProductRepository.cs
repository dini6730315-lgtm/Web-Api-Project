using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Repository.Models;

namespace Repository
{
    //The assignment asks repository classes to be public: write public class ProductRepository
    internal class ProductRepository : IProductRepository
    {
        MyDataBaseContext db;


        public ProductRepository(MyDataBaseContext db)
        {
            this.db = db;
        }

        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int minPrice, int maxPrice,int position, int skip, int?[] categoryIds, string? desc)
        {

            var query =db.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
            .OrderBy(product => product.Price);
            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip)
            .Take(skip).Include(product => product.Category).ToListAsync();
            var total = await query.CountAsync();
            return

            (products, total);
        }

    }
    }

