using DB_WebAPI_lib;
using DB_WebAPI_lib.Models;
using Microsoft.AspNetCore.Mvc;

namespace DBWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientRegistrationController : ControllerBase
    {
        private readonly Mediator _mediator;

        public PatientRegistrationController(Mediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/PatientRegistration/GetAllPatientRegistration
        [HttpGet("GetAllPatientRegistration")]
        public async Task<IActionResult> GetAllPatientRegistration()
        {
            var patients = await _mediator.GetAllPatientRegistrations();
            return Ok(patients);
        }

        // GET: api/PatientRegistration/GetPatientRegistrationById?iPatientId=1
        //[HttpGet("GetPatientRegistrationById")]
        //public async Task<IActionResult> GetPatientRegistrationById(int iPatientId)
        //{
        //    var patient = await _mediator.GetPatientRegistrationsById(iPatientId);
        //    return Ok(patient);
        //}


        //[HttpPost("AddPatientRegistration")]
        //public async Task<IActionResult> AddPatientRegistration(
        //    PatientRegistrationModel model)
        //{
        //    await _mediator.AddPatientRegistration(model);
        //    return Ok("Patient registered successfully");
        //}



        [HttpPost("AddPatientRegistration")]
        public async Task<IActionResult> AddPatientRegistration(
    PatientRegistrationCreateModel model)
        {
            await _mediator.AddPatientRegistration(model);
            return Ok("Patient registered successfully");
        }



    }
}
