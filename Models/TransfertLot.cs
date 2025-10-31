using System;
using System.ComponentModel.DataAnnotations;

namespace odm_api.Models
{
    public class TransfertLot
    {
        public Guid ID { get; set; }
        public string CampagneID { get; set; }
        public int SiteID { get; set; }
        public string SiteNom { get; set; }
        public Guid LotID { get; set; }
        public string NumeroLot { get; set; }
        public int ExportateurID { get; set; }
        public string ExportateurNom { get; set; }
        public string NumeroExpedition { get; set; }
        public string NumBordereauExpedition { get; set; }
        public int? MagasinExpeditionID { get; set; }
        public string MagasinExpeditionNom { get; set; }
        public int? NombreSacsExpedition { get; set; }
        public int? NombrePaletteExpedition { get; set; }
        public decimal? TareSacsExpedition { get; set; }
        public decimal? TarePaletteExpedition { get; set; }
        public decimal? PoidsBrutExpedition { get; set; }
        public decimal? PoidsNetExpedition { get; set; }
        public string ImmTracteurExpedition { get; set; }
        public string ImmRemorqueExpedition { get; set; }
        public DateTime? DateExpedition { get; set; }
        public string CommentaireExpedition { get; set; }
        public string NumBordereauReception { get; set; }
        public int? MagasinReceptionID { get; set; }
        public string MagasinReceptionNom { get; set; }
        public int? NombreSacsReception { get; set; }
        public int? NombrePaletteReception { get; set; }
        public decimal? PoidsNetReception { get; set; }
        public decimal? PoidsBrutReception { get; set; }
        public decimal? TareSacsReception { get; set; }
        public decimal? TarePaletteReception { get; set; }
        public string ImmTracteurReception { get; set; }
        public string ImmRemorqueReception { get; set; }
        public string CommentaireReception { get; set; }
        public DateTime? DateReception { get; set; }
        public string Statut { get; set; }
        public bool? Desactive { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; }
        public int? MagReceptionTheoID { get; set; }
        public string MagReceptionTheoNom { get; set; }
        public int? ModeTransfertID { get; set; }
        public int? TypeOperationID { get; set; }
    }
}


namespace odm_api.Models.DTOs
{
    public class TransfertLotDto
    {
        // Propriétés de base
        public string CampagneID { get; set; }
        public int SiteID { get; set; }
        public Guid LotID { get; set; }
        public string NumeroLot { get; set; }
        public string NumBordereauExpedition { get; set; }
        public int? MagasinExpeditionID { get; set; }
        public int? NombreSacsExpedition { get; set; }
        public int? NombrePaletteExpedition { get; set; }
        public decimal? TareSacsExpedition { get; set; }
        public decimal? TarePaletteExpedition { get; set; }
        public decimal? PoidsBrutExpedition { get; set; }
        public decimal? PoidsNetExpedition { get; set; }
        public string ImmTracteurExpedition { get; set; }
        public string ImmRemorqueExpedition { get; set; }
        public DateTime? DateExpedition { get; set; }
        public string CommentaireExpedition { get; set; }
        public string Statut { get; set; }
        public int? MagReceptionTheoID { get; set; }
        
         public int? ModeTransfertID { get; set; }
         public int? TypeOperationID { get; set; }

        // Propriété de création
        public string? CreationUtilisateur { get; set; }

        // Propriétés de mise à jour
        public string? ModificationUtilisateur { get; set; }
        public byte[]? RowVersionKey { get; set; }
    }
    
    // DTO POUR LA RÉCEPTION
    public class ReceptionDto
    {
        [Required]
        public DateTime DateReception { get; set; }
        [Required]
        public int DestinationID { get; set; }
        [Required]
        public string ModificationUser { get; set; }
        public string ImmTracteurRec { get; set; }
        public string ImmRemorqueRec { get; set; }
        public string NumBordereauRec { get; set; }
        public string CommentaireRec { get; set; }
        public string Statut { get; set; } = "RE"; // 'RE' pour Reçu
        [Required]
        public int NombreSac { get; set; }
        [Required]
        public int NombrePalette { get; set; }
        public decimal PoidsNetRecu { get; set; }
        public decimal TareSacRecu { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TarePaletteArrive { get; set; }
        [Required]
        public byte[] RowVersionKey { get; set; }
    }

    // DTO POUR L'ENTRÉE EN STOCK
    public class EntreeDto
    {
        [Required]
        public string ModificationUser { get; set; }

        [Required]
        public byte[] RowVersionKey { get; set; }
    }
}
