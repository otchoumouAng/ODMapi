using System;

namespace odm_api.Models
{
    public class AuthResult
    {
        public Guid Id { get; set; }
        public bool IsAuthenticate { get; set; }
        public bool? MustChangePwd { get; set; }
    }
}