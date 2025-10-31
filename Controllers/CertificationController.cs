using System;
using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/certification")]
    public class CertificationController : ControllerBase
    {
        private readonly CertificationRepository _repository;

        public CertificationController(CertificationRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_repository.GetCertifications());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}