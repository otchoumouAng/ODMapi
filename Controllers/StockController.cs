using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;
using System;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/stock")]
    public class StockController : ControllerBase
    {
        private readonly StockRepository _repository;

        public StockController(StockRepository repository)
        {
            _repository = repository;
        }

        // GET: /api/stock/lots?magasinId=15&campagneId=2023/2024&exportateurId=2
        [HttpGet("lots")]
        public IActionResult GetStockLots(
            [FromQuery] int magasinID,
            [FromQuery] string campagneID = null,
            [FromQuery] int? exportateurID = null,
            [FromQuery] int? produitID = null,
            [FromQuery] int? certificationID = null,
            [FromQuery] int? typeLotID = null,
            [FromQuery] int? gradeLotID = null)
        {
            if (magasinID <= 0)
            {
                return BadRequest(new { message = "Le paramètre magasinId est obligatoire." });
            }

            try
            {
                var stockLots = _repository.GetStockLots(
                    magasinID.ToString(),
                    campagneID,
                    exportateurID,                 
                    produitID,
                    certificationID,
                    typeLotID,
                    gradeLotID 
                );
                return Ok(stockLots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
    }
}

