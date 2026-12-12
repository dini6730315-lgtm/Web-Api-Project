using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        ICategoryService categoryService;
        IMapper _mapper;
        ILogger<CategoryController> _logger;
        public CategoryController(ICategoryService _categoryServices, ILogger<CategoryController> logger,IMapper mapper)
        {
            categoryService = _categoryServices;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<List<CategoryDTO>> GetCategory()
        {

            IEnumerable<Category> categories = await categoryService.GetCategory();
            IEnumerable<CategoryDTO> categoriesDTOs = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(categories);
            return (List<CategoryDTO>)categoriesDTOs;

        }

    }
}
