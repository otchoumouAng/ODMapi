using System;
using System.ComponentModel.DataAnnotations;

namespace odm_api.Models
{
    public class MouvementStock
    {
        public Guid ID { get; set; }
        public int MagasinID { get; set; }
        public string? MagasinNom { get; set; } // Nullable
        public string CampagneID { get; set; } // Non-nullable (requis)
        public int? ExportateurID { get; set; }
        public string? ExportateurNom { get; set; } // Nullable
        public int MouvementTypeID { get; set; }
        public string? MouvementTypeDesignation { get; set; } // Nullable
        public int? CertificationID { get; set; }
        public string? CertificationDesignation { get; set; } // Nullable
        public int? SacTypeID { get; set; }
        public string? SacTypeDesignation { get; set; } // Nullable
        public Guid? ObjetEnStockID { get; set; }
        public int? ObjetEnStockType { get; set; }
        public int? EmplacementID { get; set; }
        public string? EmplacementDesignation { get; set; } // Nullable
        public int SiteID { get; set; }
        public string? SiteNom { get; set; } // Nullable
        public string? Reference1 { get; set; } // Nullable
        public string? Reference2 { get; set; } // Nullable
        public string? Reference3 { get; set; } // Nullable
        public DateTime DateMouvement { get; set; }
        public short Sens { get; set; }
        public int Quantite { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal TareSacs { get; set; }
        public decimal TarePalettes { get; set; }
        public decimal PoidsNetLivre { get; set; }
        public decimal RetentionPoids { get; set; }
        public decimal PoidsNetAccepte { get; set; }
        public int? NombrePalette { get; set; }
        public string Statut { get; set; } // Non-nullable (requis)
        public string? Commentaire { get; set; } // Nullable
        public bool? Desactive { get; set; }
        public string? ApprobationUtilisateur { get; set; } // Nullable
        public DateTime? ApprobationDate { get; set; }
        public string CreationUtilisateur { get; set; } // Non-nullable (requis)
        public DateTime CreationDate { get; set; }
        public string? ModificationUtilisateur { get; set; } // Nullable
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; } // Nullable
        public int? ProduitID { get; set; }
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
        public int? NombrePalette { get; set; }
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
