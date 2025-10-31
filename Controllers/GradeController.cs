using System;
using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/grade")]
    public class GradeController : ControllerBase
    {
        private readonly GradeRepository _repository;

        public GradeController(GradeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_repository.GetGrades());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}