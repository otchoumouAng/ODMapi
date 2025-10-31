using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using System.Collections.Generic;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/mouvementstocktype")]
    public class MouvementStockTypeController : ControllerBase
    {
        private readonly MouvementStockTypeRepository _repository;

        public MouvementStockTypeController(MouvementStockTypeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var types = _repository.GetAllMouvementStockTypes();
            return Ok(types);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var type = _repository.GetMouvementStockTypeById(id);
            if (type == null)
            {
                return NotFound();
            }
            return Ok(type);
        }
    }
}
