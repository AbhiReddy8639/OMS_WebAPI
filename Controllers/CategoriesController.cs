using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    


public class CategoriesController : Controller
   {
        private readonly Mediator _mediator;

        public CategoriesController(Mediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCategory")]
        public async Task<List<CategoriesModel>> GetAllCategory()
        {
            List<CategoriesModel> list = new List<CategoriesModel>();

            return await _mediator.GetAllCategories();
        }


        [HttpGet("GetCategoryById")]

        public async Task<List<CategoriesModel>> GetCategoryById(int iCategoryId)
        {
            List<CategoriesModel> list = new List<CategoriesModel>();
            return await _mediator.GetCategoriesById(iCategoryId);
        }

    }

}
