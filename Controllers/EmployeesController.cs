using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : Controller
    {


        private readonly Mediator _mediator;

        public EmployeesController(Mediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllEmployee")]
        public async Task<List<EmployeesModel>> GetAllEmployee()
        {
            List<EmployeesModel> list = new List<EmployeesModel>();
            return await _mediator.GetAllEmployees();
        }




        [HttpGet("GetEmployeeById")]

        public async Task<List<EmployeesModel>> GetEmployeeById(int iEmployeeId)
        {
            List<EmployeesModel> list = new List<EmployeesModel>();
            return await _mediator.GetEmployeesById(iEmployeeId);
        }

    }
}
