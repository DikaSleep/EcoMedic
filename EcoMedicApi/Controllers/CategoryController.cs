using EcoMedicApi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcoMedicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly EcoContext dbc;
        public CategoryController(EcoContext context)
        {
            dbc = context;
        }

        [HttpGet("category")] 
        public IActionResult Get()
        {
            var category = dbc.Categories.Select(u => new
            {
                u.CategoryName,
                u.Description
            }).ToList();

            return Ok(category);
        }

    }
}
