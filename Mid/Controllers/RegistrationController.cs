using Microsoft.AspNetCore.Mvc;
using UMS.BLL.Dto;
using UMS.BLL.Services;
using UMS.DAL.Models;

namespace Mid.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpPost("AddOrUpdate")]
        public async Task<IActionResult> AddOrUpdate(
            RegistrationRequestDto request)
        {
            var response = await _service
                .AddOrUpdateRegistration(request);

            return StatusCode((int)response.Status, response);
        }

        [HttpPut("Withdraw/{id}")]
        public async Task<IActionResult> Withdraw(int id)
        {
            var response = await _service
                .WithdrawRegistration(id);

            return StatusCode((int)response.Status, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetRegistrations(
            int? id = null,
            int? studentId = null,
            int? courseId = null,
            int? semesterId = null,
            RegistrationStatus? status = null,
            bool matchAll = true)
        {
            var response = await _service.GetRegistrations(
                id, studentId, courseId,
                semesterId, status, matchAll);

            return StatusCode((int)response.Status, response);
        }
    }
}