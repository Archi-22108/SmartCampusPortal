using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceApiController : ControllerBase
    {
        private readonly ServiceRequestDAL _dal;

        public ServiceApiController(ServiceRequestDAL dal)
        {
            _dal = dal;
        }

        // GET: api/ServiceApi
        [HttpGet]
        public IActionResult GetRequests()
        {
            return Ok(_dal.GetAll());
        }

        // POST: api/ServiceApi
        [HttpPost]
        public IActionResult CreateRequest([FromBody] ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _dal.Insert(request);
            return Ok("Service request created successfully");
        }

        // PUT: api/ServiceApi/UpdateStatus/1
        [HttpPut("UpdateStatus/{id:int}")]
        public IActionResult UpdateStatus(int id, [FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest("Status is required.");
            }

            bool updated = _dal.UpdateStatus(id, status);
            if (!updated)
            {
                return NotFound();
            }

            return Ok("Status updated successfully");
        }
    }
}
