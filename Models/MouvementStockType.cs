using System;

namespace odm_api.Models
{
    public class MouvementStockType
    {
        public int ID { get; set; }
        public string Designation { get; set; }
        public int StockTypeID { get; set; }
        public string StockTypeDesignation { get; set; }
        public short? Sens { get; set; }
        public bool EstAuto { get; set; }
        public bool? SaisieManuelle { get; set; }
        public bool Desactive { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; }
        public bool? VisibleEnAgence { get; set; }
    }
}
