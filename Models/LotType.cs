using System;

namespace odm_api.Models
{
    public class LotType
    {
        public int Id { get; set; }
        public string Designation { get; set; }
        public int NombreSacs { get; set; }
        public int NombrePalettes { get; set; }
        public int? NombreSacsParPalettes { get; set; }
        public decimal PoidsStandard { get; set; }
        public decimal PoidsMin { get; set; }
        public decimal PoidsMax { get; set; }
        public decimal? TareSacsUnitaire { get; set; }
        public string? Prefixe { get; set; }
        public bool Desactive { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[] RowVersionKey { get; set; }
    }
}