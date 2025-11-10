using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using odm_api.Models.DTOs;
using System;
using System.Data;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/mouvementstock")]
    public class MouvementStockController : ControllerBase
    {
        private readonly MouvementStockRepository _repository;

        public MouvementStockController(MouvementStockRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] MouvementStockFilterDto filters)
        {
            // La version simple et directe qui fonctionne avec votre frontend
            var mouvements = _repository.GetAllMouvements(filters);
            return Ok(mouvements);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var mouvement = _repository.GetMouvementById(id);
            if (mouvement == null)
            {
                return NotFound();
            }
            return Ok(mouvement);
        }

        [HttpPost]
        public IActionResult Create([FromBody] MouvementStockDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.CreationUtilisateur))
                {
                    return BadRequest("CreationUtilisateur est requis pour la création.");
                }
                if (!string.IsNullOrEmpty(dto.ModificationUtilisateur) || dto.RowVersionKey != null)
                {
                    return BadRequest("Les champs de modification ne doivent pas être inclus pour la création.");
                }

                var mouvement = new MouvementStock
                {
                    MagasinID = dto.MagasinID,
                    CampagneID = dto.CampagneID,
                    ExportateurID = dto.ExportateurID,
                    MouvementTypeID = dto.MouvementTypeID,
                    ObjetEnStockID = dto.ObjetEnStockID,
                    ObjetEnStockType = dto.ObjetEnStockType,
                    EmplacementID = dto.EmplacementID,
                    SiteID = dto.SiteID,
                    Reference1 = dto.Reference1,
                    Reference2 = dto.Reference2,
                    DateMouvement = dto.DateMouvement,
                    Sens = dto.Sens,
                    Quantite = dto.Quantite,
                    PoidsBrut = dto.PoidsBrut,
                    TareSacs = dto.TareSacs,
                    TarePalettes = dto.TarePalettes,
                    PoidsNetLivre = dto.PoidsNetLivre,
                    RetentionPoids = dto.RetentionPoids,
                    PoidsNetAccepte = dto.PoidsNetAccepte,
                    NombrePalette = dto.NombrePalette,
                    Statut = dto.Statut,
                    Commentaire = dto.Commentaire,
                    CreationUtilisateur = dto.CreationUtilisateur,
                    ProduitID = dto.ProduitID,
                    CertificationID = dto.CertificationID,
                    SacTypeID = dto.SacTypeID,
                    LotID = dto.LotID
                };

                _repository.AddMouvement(mouvement);
                return CreatedAtAction(nameof(GetById), new { id = mouvement.ID }, mouvement);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
        
    }
}