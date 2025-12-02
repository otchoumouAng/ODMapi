using Microsoft.AspNetCore.Mvc;
using api_poc.Models;
using api_poc.Repositories;

namespace api_poc.Controllers
{
    [ApiController]
    [Route("/api/mouvement_stock")]
    public class mouvementStockController : ControllerBase
    {
        private readonly mouvementStockRepository _repository;

        public mouvementStockController(mouvementStockRepository repository)
        {
            _repository = repository;
        }

        /*[HttpGet]
        public IActionResult GetAll()
        {
            var mouvementStocks = _repository.GetAllmouvementStocks();
            return Ok(mouvementStocks);
        }*/

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var mouvementStock = _repository.GetmouvementStockById(id);
            return mouvementStock != null ? Ok(mouvementStock) : NotFound();
        }

        [HttpPost]
        public IActionResult Create([FromBody] MouvementStock mouvementStock)
        {
            try
            {
                _repository.AddmouvementStock(mouvementStock);
                return CreatedAtAction(nameof(GetById), new { id = mouvementStock.Id }, mouvementStock);
            }
            catch (Exception ex)
            {
                // Handle specific error cases
                if (ex.Message.Contains("already exists"))
                {
                    return Conflict(new { message = "mouvementStock already exists" });
                }
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] MouvementStock mouvementStock)
        {
            if (mouvementStock == null || mouvementStock.Id != id)
                return BadRequest("Invalid mouvementStock data or ID mismatch.");

            var existingmouvementStock = _repository.GetmouvementStockById(id);
            if (existingmouvementStock == null)
                return NotFound();

            _repository.UpdatemouvementStock(mouvementStock);
            return NoContent(); // 204
        }
    }
}