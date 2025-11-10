using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using odm_api.Models.DTOs;
using System;
using System.Data;
using System.Text.Json;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/transfertlot")]
    public class TransfertLotController : ControllerBase
    {
        private readonly TransfertLotRepository _repository;
        private readonly ILogger<TransfertLotController> _logger;

        private readonly IMouvementStockRepository _mouvementRepository;
        private readonly DatabaseService _dbService;

        private const int OBJET_TYPE_TRANSFERT = 2;
        private const int DEFAULT_EMPLACEMENT_ID = 1;


        public TransfertLotController(
            TransfertLotRepository repository,
            ILogger<TransfertLotController> logger,
            IMouvementStockRepository mouvementRepository,
            DatabaseService dbService
            )
        {
            _repository = repository;
            _logger = logger;
            _mouvementRepository = mouvementRepository;
            _dbService = dbService;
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
            // Note : cet endpoint est probablement peu utilisé si l'ID principal est le LotID.
            // Il recherche un Transfert par son ID de Transfert.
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
            if (string.IsNullOrEmpty(dto.CreationUtilisateur))
            {
                return BadRequest("CreationUtilisateur est requis pour la création.");
            }

            var transfert = new TransfertLot
            {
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
                Statut = dto.Statut ?? "NA", // Assurer une valeur par défaut
                MagReceptionTheoID = dto.MagReceptionTheoID,
                CreationUtilisateur = dto.CreationUtilisateur,
                ModeTransfertID = dto.ModeTransfertID,
                TypeOperationID = dto.TypeOperationID,
                ExportateurID = dto.ExportateurID,
                ProduitID = dto.ProduitID,
                CertificationID = dto.CertificationID,
                SacTypeID = dto.SacTypeID
            };

            // Validation des données nullables
            if (!transfert.MagasinExpeditionID.HasValue ||
                !transfert.NombreSacsExpedition.HasValue ||
                !transfert.PoidsBrutExpedition.HasValue ||
                !transfert.PoidsNetExpedition.HasValue ||
                !transfert.DateExpedition.HasValue ||
                !transfert.TypeOperationID.HasValue)
            {
                return BadRequest("Des champs requis (MagasinExpeditionID, NombreSacs, Poids, Date, TypeOperation) sont manquants.");
            }

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Étape A: Appeler la SP de Transfert
                        // Ceci remplit transfert.ID et transfert.NumeroExpedition
                        _repository.AddTransfert(transfert, conn, tran);

                        // Étape B: Créer l'objet Mouvement de Stock (Sortie)
                        var mouvementSortie = new MouvementStock
                        {
                            MagasinID = transfert.MagasinExpeditionID.Value,
                            CampagneID = transfert.CampagneID,
                            ExportateurID = transfert.ExportateurID,
                            CertificationID = transfert.CertificationID,
                            DateMouvement = transfert.DateExpedition.Value,
                            Sens = -1, // SORTIE
                            ObjetEnStockID = transfert.ID, // ID du transfert créé
                            ObjetEnStockType = OBJET_TYPE_TRANSFERT,
                            MouvementTypeID = dto.MouvementTypeID.Value,
                            Quantite = transfert.NombreSacsExpedition.Value,
                            Statut = "AP", // Approuvé
                            Reference1 = transfert.NumeroExpedition, 
                            Reference2 = transfert.NumeroLot,
                            PoidsBrut = transfert.PoidsBrutExpedition.Value,
                            TareSacs = transfert.TareSacsExpedition.Value,
                            TarePalettes = transfert.TarePaletteExpedition.Value,
                            PoidsNetLivre = transfert.PoidsBrutExpedition.Value,
                            NombrePalette = transfert.NombrePaletteExpedition,
                            RetentionPoids = 0,
                            PoidsNetAccepte = transfert.PoidsNetExpedition.Value,
                            CreationUtilisateur = transfert.CreationUtilisateur,
                            EmplacementID = DEFAULT_EMPLACEMENT_ID,
                            SacTypeID = transfert.SacTypeID,
                            Commentaire = "Mouvement de sortie (transfert) généré par API Mobil",
                            SiteID = transfert.SiteID,
                            ProduitID = transfert.ProduitID,
                            LotID = transfert.LotID
                        };

                        _mouvementRepository.AddMouvementTransactionnel(mouvementSortie, conn, tran);

                        tran.Commit();

                        return CreatedAtAction(nameof(GetById), new { id = transfert.ID }, transfert);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        _logger.LogError(ex, "Erreur lors de la création du transfert (Dual-Step)");
                        return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
                    }
                }
            }
        }


        // =================================================================
        // CORRECTION MAJEURE CI-DESSOUS
        // =================================================================
        /// <summary>
        /// Met à jour un transfert en statut 'Réceptionné'.
        /// </summary>
        /// <param name="id">L'ID (GUID) du *LOT* (ltID) à réceptionner.</param>
        /// <param name="dto">Les données de la réception.</param>
        [HttpPut("{id}/reception")] // {id} est l'ID du LOT
        public IActionResult UpdateReception(Guid id, [FromBody] ReceptionDto dto)
        {
            // 'id' qui arrive ici est le LotID, comme défini par la logique de l'API
            // (GetEnTransit -> GetLotDetailForReception -> UpdateReception)

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Étape 0: Récupérer les détails de réception (y compris l'ID Transfert) en utilisant l'ID du Lot
                        var lotDetail = _repository.GetLotDetailForReception(id);
                        if (lotDetail == null)
                        {
                            // C'est ici que le 404 aurait dû se produire s'il était légitime
                            return NotFound("Le lot à réceptionner est introuvable (LotID: " + id + ").");
                        }
                        if (lotDetail.IdTransfert == Guid.Empty)
                        {
                            return BadRequest("Lot trouvé, mais l'ID de transfert associé est manquant.");
                        }

                        // Étape 0.5: Récupérer l'objet TransfertLot *complet* en utilisant l'ID de Transfert
                        // C'est nécessaire pour obtenir tous les champs requis pour le MouvementStock
                        // (ExportateurID, CertificationID, ProduitID, SacTypeID)
                        // que GetLotDetailForReception ne fournit pas.
                        var transfertRef = _repository.GetTransfertById(lotDetail.IdTransfert);
                        if (transfertRef == null)
                        {
                            // Le 404 original venait d'ici, car l'ID de lot était passé.
                            return NotFound("L'enregistrement de transfert est introuvable (TransfertID: " + lotDetail.IdTransfert + ").");
                        }

                        // *** LA CORRECTION EST ICI ***
                        // Nous ne devons pas faire confiance au RowVersionKey du client (dto.RowVersionKey),
                        // car il pourrait être obsolète (stale) et causer une erreur de concurrence.
                        // Nous devons utiliser le RowVersionKey que nous venons de lire de la base de données,
                        // qui se trouve dans lotDetail.RowVersionKey.
                        dto.RowVersionKey = lotDetail.RowVersionKey;


                        // Étape A: Appeler la SP de Réception
                        // On utilise l'ID du Transfert et le RowVersionKey (maintenant à jour) du DTO
                        _repository.UpdateReception(lotDetail.IdTransfert, dto, transfertRef, conn, tran);

                        // Étape B: Créer l'objet Mouvement de Stock (Entrée)
                        // On utilise 'transfertRef' qui contient toutes les données.
                        var mouvementEntree = new MouvementStock
                        {
                            MagasinID = dto.DestinationID,
                            CampagneID = transfertRef.CampagneID,
                            ExportateurID = transfertRef.ExportateurID,
                            CertificationID = transfertRef.CertificationID,
                            DateMouvement = dto.DateReception,
                            Sens = 1, // ENTREE
                            MouvementTypeID = dto.MouvementTypeID.Value,
                            ObjetEnStockID = transfertRef.ID, // ID du Transfert
                            ObjetEnStockType = OBJET_TYPE_TRANSFERT,
                            Quantite = dto.NombreSac,
                            Statut = "AP", // Approuvé
                            Reference1 = transfertRef.NumeroExpedition,
                            Reference2 = transfertRef.NumeroLot,
                            PoidsBrut = dto.PoidsBrut,
                            TareSacs = dto.TareSacRecu,
                            TarePalettes = dto.TarePaletteArrive,
                            PoidsNetLivre = dto.PoidsBrut,
                            NombrePalette = dto.NombrePalette,
                            RetentionPoids = 0,
                            PoidsNetAccepte = dto.PoidsNetRecu,
                            CreationUtilisateur = dto.ModificationUser,
                            EmplacementID = DEFAULT_EMPLACEMENT_ID,
                            SacTypeID = transfertRef.SacTypeID,
                            Commentaire = "Mouvement d'entrée (réception) généré par API Mobil",
                            SiteID = transfertRef.SiteID,
                            ProduitID = transfertRef.ProduitID,
                            LotID = transfertRef.LotID
                        };

                        _mouvementRepository.AddMouvementTransactionnel(mouvementEntree, conn, tran);

                        tran.Commit();

                        return Ok(new
                        {
                            message = "Réception du lot validée avec succès.",
                            newRowVersionKey = dto.RowVersionKey
                        });
                    }
                    catch (DBConcurrencyException ex)
                    {
                        tran.Rollback();
                        _logger.LogWarning(ex, "Conflit de concurrence lors de la réception");
                        return Conflict(new { message = "Conflit de concurrence: " + ex.Message });
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        _logger.LogError(ex, "Erreur lors de la réception du transfert (Dual-Step)");
                        return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
                    }
                }
            }
        }


        [HttpGet("entransit")]
        public IActionResult GetEnTransit([FromQuery] int magasinId, [FromQuery] string? campagne, [FromQuery] int? siteId)
        {
            try
            {
                // 1. Gérer les valeurs null pour correspondre aux valeurs par défaut de la PS
                string campagneFiltre = campagne ?? "{Tous}";
                int siteIdFiltre = siteId ?? -1;

                // 2. Appeler le repository avec les BONS paramètres
                // La méthode renvoie maintenant List<LotPourReceptionDto>
                var lots = _repository.GetTransitForConnectedMagasin(magasinId, campagneFiltre, siteIdFiltre);
                
                return Ok(lots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des lots en transit.");
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
        
        // =================================================================
        // NOUVEL ENDPOINT AJOUTÉ
        // =================================================================

        /// <summary>
        /// Récupère les détails d'un lot spécifique en attente de réception, en utilisant l'ID du lot.
        /// </summary>
        /// <param name="id">L'ID (GUID) du lot (ltID)</param>
        [HttpGet("reception-detail/{id}")]
        public IActionResult GetLotDetailForReception(Guid id)
        {
            try
            {
                var lotDetail = _repository.GetLotDetailForReception(id);
                if (lotDetail == null)
                {
                    return NotFound(new { message = "Aucun détail de lot trouvé pour cet ID en attente de réception." });
                }
                return Ok(lotDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des détails du lot {id} pour la réception.");
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
    }
}