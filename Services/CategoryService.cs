using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    //The assignment asks service classes to be public and to implement an interface: write public class CategoryService : ICategoryService
    internal class CategoryService
    {
        ICategoryRepository repository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            repository = categoryRepository;
        }
        public async Task<List<Category>> GetCategory()
        {
            return await repository.GetCategory();
        }
    }
}
