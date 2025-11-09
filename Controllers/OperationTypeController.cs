using System;
using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/operationType")]
    public class OperationTypeController : ControllerBase
    {
        private readonly operationTypeRepository _repository;

        public OperationTypeController(operationTypeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_repository.GetoperationTypes());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}