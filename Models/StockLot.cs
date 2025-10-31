namespace odm_api.Models
{
    public class StockLot
    {
        public Guid LotID { get; set; }
        public string Reference { get; set; }
        public int MagasinID { get; set; }
        public string MagasinNom { get; set; }
        public int ExportateurID { get; set; }
        public string ExportateurNom { get; set; }
        public int Quantite { get; set; }
        public decimal PoidsBrut { get; set; }
        public decimal PoidsNetAccepte { get; set; }

        // NOUVEAUX CHAMPS
        public int? ProduitID { get; set; }
        public string LibelleProduit { get; set; }
        public int? CertificationID { get; set; }
        public string NomCertification { get; set; }
        public int? GradeLotID { get; set; }
        public string LibelleGradeLot { get; set; }
        public int? TypeLotID { get; set; }
        public string LibelleTypeLot { get; set; }
    }
}