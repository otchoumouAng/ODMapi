using System;
using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/produit")]
    public class ProduitController : ControllerBase
    {
        private readonly ProduitRepository _repository;

        public ProduitController(ProduitRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_repository.GetProduits());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}