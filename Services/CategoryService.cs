using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    //The assignment asks layer classes to be public: write public class CategoryService
    //The assignment asks service classes to implement an interface (ICategoryService)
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
