using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/lottype")]
    public class LotTypeController : ControllerBase
    {
        private readonly LotTypeRepository _repository;

        public LotTypeController(LotTypeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var lotTypes = _repository.GetAllLotTypes();
            return Ok(lotTypes);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var lotType = _repository.GetLotTypeById(id);
            return lotType != null ? Ok(lotType) : NotFound();
        }
    }
}