using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Services
{
    //The assignment asks layer classes to be public: write public class ProductService
    internal class ProductService:IProductService
    {


        IProductRepository repository;

        public ProductService(IProductRepository productRepository)
        {
            repository = productRepository;
        }
        public async Task<(List<Product> Items, int TotalCount)> GetProduct(int minPrice, int maxPrice, int position, int skip, int?[] categoryIds, string? desc)
        {
            return await repository.GetProducts(minPrice, maxPrice, position, skip, categoryIds, desc);
        }
    }
}
