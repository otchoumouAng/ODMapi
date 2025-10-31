using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;
using System;
using System.Collections.Generic;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/emplacement")]
    public class EmplacementController : ControllerBase
    {
        private readonly EmplacementRepository _repository;

        public EmplacementController(EmplacementRepository repository)
        {
            _repository = repository;
        }

        // GET: /api/emplacement?status=0&magasinId=15
        [HttpGet]
        public IActionResult GetAll([FromQuery] int status = -1, [FromQuery] int magasinId = -1)
        {
            try
            {
                var emplacements = _repository.GetAll(status, magasinId);
                return Ok(emplacements);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }

        // GET: /api/emplacement/2
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var emplacement = _repository.GetById(id);
                if (emplacement == null)
                {
                    return NotFound(new { message = $"Aucun emplacement trouvé avec l'ID {id}" });
                }
                return Ok(emplacement);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
    }
}

