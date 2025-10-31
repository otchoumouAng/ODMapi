using System;

namespace odm_api.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; } // Nouveau champ
        public string? EmployeeNumber { get; set; }
        public string FunctionName { get; set; }
        public string Email { get; set; } // Renommé pour correspondre à l'alias
        public bool? MustChangePwd { get; set; }
        public DateTime? LastChangedPassword { get; set; } // Renommé pour correspondre à l'alias
        public bool IsDisabled { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[] RowVersionKey { get; set; }
        public int? MagasinID { get; set; } // Nouveau champ
        public string? MagasinNom { get; set; } // Nouveau champ
        public int? PontBasculeID { get; set; }
    }
}