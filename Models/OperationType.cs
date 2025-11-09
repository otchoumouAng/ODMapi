using System;

namespace odm_api.Models
{
    public class OperationType
    {
        public int Id { get; set; }
        public string Designation { get; set; }
        public bool Desactive { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public DateTime ModificationDate { get; set; }
        public byte[] RowVersionKey { get; set; }
    }
}