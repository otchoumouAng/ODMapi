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
        public int? MagReceptionTheoID { get; set; }
        public string MagReceptionTheoNom { get; set; }
        public int? ModeTransfertID { get; set; }
        public int? TypeOperationID { get; set; }
        public int? CertificationID { get; set; }
        public int? ProduitID { get; set; }
        public int? SacTypeID { get; set; }
        public byte[]? RowVersionKey { get; set; }
    }
}


namespace odm_api.Models.DTOs
{
    public class TransfertLotDto
    {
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
        public int? MouvementTypeID { get; set; }
        public int ExportateurID { get; set; } 
        public int? ProduitID { get; set; }
        public int? CertificationID { get; set; }
        public int? SacTypeID { get; set; }
        public string? CreationUtilisateur { get; set; }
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
        public string Statut { get; set; } = "RE"; 
        public int? MouvementTypeID { get; set; }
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

    public class LotPourReceptionDto
    {
        public Guid ID { get; set; } 
        public string CampagneID { get; set; }
        public int SiteID { get; set; }
        public string SiteNom { get; set; }
        public string NumeroLot { get; set; }
        public DateTime DateComposition { get; set; }
        public DateTime DateExpedition { get; set; } 
        public int NombreSacs { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TarePalettes { get; set; }
        public decimal TareSacs { get; set; }
        public decimal PoidsNet { get; set; }
        public int NombrePalette { get; set; }
        public string Statut { get; set; }
   
    }
    

    public class LotDetailReceptionDto
    {
        public Guid ID { get; set; }
        public string? CampagneID { get; set; }
        public int SiteID { get; set; }
        public string? NumeroLot { get; set; }
        public DateTime? DateLot { get; set; }
        public DateTime? DateExpedition { get; set; }
        public Guid IdTransfert { get; set; }
        public string? NumeroTransfert { get; set; }
        public string? BordereauExpedition { get; set; }
        public string? ImmTracteurExpedition { get; set; }
        public string? ImmRemorqueExpedition { get; set; }
        public int MagasinID { get; set; }
        public string? MagasinNom { get; set; }
        public int NombreSacs { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TarePalettes { get; set; }
        public decimal TareSacs { get; set; }
        public decimal PoidsNet { get; set; }
        public int NombrePalette { get; set; }
        public string? DescriptionLot { get; set; }
        public string? statut { get; set; }
        public bool Desactive { get; set; }
        public string? CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; }
        public string? SiteNom { get; set; }
        public string? ReferenceCoop { get; set; }
        public int EstCertifie { get; set; } // La PS retourne un CAST(0 as int)
        public string? CertificationNom { get; set; }
        public int ElementEnStockID { get; set; }
        public string? ElementEnStock { get; set; }
        public int TypeChargementID { get; set; }
        public string? TypeChargementLibelle { get; set; }
        public bool DetailLivraison { get; set; }
    }
}