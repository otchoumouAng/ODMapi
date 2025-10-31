using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using odm_api.Models.DTOs;
using System;
using System.Data;
using System.Text.Json;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/transfertlot")]
    public class TransfertLotController : ControllerBase
    {
        private readonly TransfertLotRepository _repository;
        private readonly ILogger<TransfertLotController> _logger; 


        public TransfertLotController(TransfertLotRepository repository,ILogger<TransfertLotController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var transferts = _repository.GetAllTransferts();
            return Ok(transferts);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var transfert = _repository.GetTransfertById(id);
            if (transfert == null)
            {
                return NotFound();
            }
            return Ok(transfert);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TransfertLotDto dto)
        {
            //_logger.LogInformation("Réception d'une requête de création de transfert : {TransfertDto}", JsonSerializer.Serialize(dto));

            try
            {
                if (string.IsNullOrEmpty(dto.CreationUtilisateur))
                {
                    return BadRequest("CreationUtilisateur est requis pour la création.");
                }

                var transfert = new TransfertLot
                {
                    // Mappage des propriétés du DTO vers le modèle
                    CampagneID = dto.CampagneID,
                    SiteID = dto.SiteID,
                    LotID = dto.LotID,
                    NumeroLot = dto.NumeroLot,
                    NumBordereauExpedition = dto.NumBordereauExpedition,
                    MagasinExpeditionID = dto.MagasinExpeditionID,
                    NombreSacsExpedition = dto.NombreSacsExpedition,
                    NombrePaletteExpedition = dto.NombrePaletteExpedition,
                    TareSacsExpedition = dto.TareSacsExpedition,
                    TarePaletteExpedition = dto.TarePaletteExpedition,
                    PoidsBrutExpedition = dto.PoidsBrutExpedition,
                    PoidsNetExpedition = dto.PoidsNetExpedition,
                    ImmTracteurExpedition = dto.ImmTracteurExpedition,
                    ImmRemorqueExpedition = dto.ImmRemorqueExpedition,
                    DateExpedition = dto.DateExpedition,
                    CommentaireExpedition = dto.CommentaireExpedition,
                    Statut = dto.Statut,
                    MagReceptionTheoID = dto.MagReceptionTheoID,
                    CreationUtilisateur = dto.CreationUtilisateur,
                    ModeTransfertID = dto.ModeTransfertID,
                    TypeOperationID = dto.TypeOperationID
                };

                _repository.AddTransfert(transfert);
                return CreatedAtAction(nameof(GetById), new { id = transfert.ID }, transfert);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }


        [HttpPut("{id}/reception")]
        public IActionResult UpdateReception(Guid id, [FromBody] ReceptionDto dto)
        {
            try
            {
                _repository.UpdateReception(id, dto);
                return Ok(new { 
                    message = "Réception du lot validée avec succès.",
                    newRowVersionKey = dto.RowVersionKey
                });
            }
            catch (DBConcurrencyException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }


        [HttpGet("entransit")]
        public IActionResult GetEnTransit([FromQuery] int magasinId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var transferts = _repository.GetTransfertsFiltres(magasinId, startDate, endDate);
                return Ok(transferts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }


    }
}
