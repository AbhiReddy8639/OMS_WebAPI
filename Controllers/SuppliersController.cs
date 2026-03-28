using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : Controller
    {



        private readonly Mediator _mediator;

        public SuppliersController (Mediator mediator)
        {
            _mediator = mediator;
        }




        [HttpGet("GetAllSupplier")]
        public async Task<List<SuppliersModel>> GetAllSupplier()
        {
            List<SuppliersModel> list = new List<SuppliersModel>();
            return await _mediator.GetAllSuppliers();
        }



        [HttpGet("GetSupplierById")]

        public async Task<List<SuppliersModel>> GetSupplierById(int iSupplierId)
        {
            List<SuppliersModel> list = new List<SuppliersModel>();
            return await _mediator.GetSuppliersById(iSupplierId);
        }
    }
}
