using System;
using System.Security.Cryptography;
using System.Text;

namespace odm_api.Helpers
{
    public static class PasswordHelper
    {
        private const string Salt = "ibm";

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                string saltedPassword = password + Salt;

                // ## MODIFICATION ##
                // On passe de UTF8 à Unicode (UTF-16) pour correspondre à la plateforme existante.
                byte[] bytes = Encoding.Unicode.GetBytes(saltedPassword);
                
                byte[] hash = sha256.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }
    }
}