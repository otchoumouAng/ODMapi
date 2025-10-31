using System;
using System.ComponentModel.DataAnnotations;

namespace odm_api.Models
{
    public class MouvementStock
    {
        public Guid ID { get; set; }
        public int MagasinID { get; set; }
        public string MagasinNom { get; set; }
        public string CampagneID { get; set; }
        public int? ExportateurID { get; set; }
        public string ExportateurNom { get; set; }
        public int MouvementTypeID { get; set; }
        public string MouvementTypeDesignation { get; set; }
        public int? CertificationID { get; set; }
        public string CertificationDesignation { get; set; }
        public int? SacTypeID { get; set; }
        public string SacTypeDesignation { get; set; }
        public Guid? ObjetEnStockID { get; set; }
        public int? ObjetEnStockType { get; set; }
        public int? EmplacementID { get; set; }
        public string EmplacementDesignation { get; set; }
        public int SiteID { get; set; }
        public string SiteNom { get; set; }
        public string Reference1 { get; set; }
        public string Reference2 { get; set; }
        public string Reference3 { get; set; }
        public DateTime DateMouvement { get; set; }
        public short Sens { get; set; }
        public int Quantite { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TareSacs { get; set; }
        public decimal TarePalettes { get; set; }
        public decimal PoidsNetLivre { get; set; }
        public decimal RetentionPoids { get; set; }
        public decimal PoidsNetAccepte { get; set; }
        public string Statut { get; set; }
        public string Commentaire { get; set; }
        public bool? Desactive { get; set; }
        public string ApprobationUtilisateur { get; set; }
        public DateTime? ApprobationDate { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; }
        public int? ProduitID { get; set; }
        // AJOUT: Propriété ajoutée pour correspondre à la procédure stockée
        public Guid? LotID { get; set; }
    }
}

namespace odm_api.Models.DTOs
{
    public class MouvementStockDto
    {
        // Propriétés de base
        public int MagasinID { get; set; }
        public string CampagneID { get; set; }
        public int? ExportateurID { get; set; }
        public int MouvementTypeID { get; set; }
        public Guid? ObjetEnStockID { get; set; }
        public int? ObjetEnStockType { get; set; }
        public int? EmplacementID { get; set; }
        public int SiteID { get; set; }
        public string Reference1 { get; set; }
        public string Reference2 { get; set; }
        public DateTime DateMouvement { get; set; }
        public short Sens { get; set; }
        public int Quantite { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TareSacs { get; set; }
        public decimal TarePalettes { get; set; }
        public decimal PoidsNetLivre { get; set; }
        public decimal RetentionPoids { get; set; }
        public decimal PoidsNetAccepte { get; set; }
        public string Statut { get; set; }
        public string Commentaire { get; set; }
        public int? ProduitID { get; set; }
        public int? CertificationID { get; set; }
        
        // AJOUT: Propriétés ajoutées pour permettre leur envoi via l'API
        public int? SacTypeID { get; set; }
        public Guid? LotID { get; set; }
        
        // Propriété de création (utilisée pour POST)
        public string? CreationUtilisateur { get; set; }

        // Propriétés de mise à jour (utilisées pour PUT)
        public string? ModificationUtilisateur { get; set; }
        public byte[]? RowVersionKey { get; set; }
    }

    public class MouvementStockFilterDto
    {
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public int? MagasinID { get; set; }
        public int? ExportateurID { get; set; }
        public string? CampagneID { get; set; }
        public int? MouvementTypeID { get; set; }
        public int? Sens { get; set; }
        public int? SiteID { get; set; }
    }
}
