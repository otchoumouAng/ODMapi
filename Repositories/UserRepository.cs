using System;
using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;

namespace odm_api.Repositories
{
    public class UserRepository
    {
        private readonly DatabaseService _dbService;

        public UserRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }
        
        // Méthode 1: Appelle la procédure de validation
        public AuthResult? AuthenticateUser(string username, string hashedPassword)
        {
            AuthResult? authResult = null;
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("Utilisateur_Authenticate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", username);
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);

                    var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(errorMessageParam);

                    var returnValueParam = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnValueParam);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            authResult = new AuthResult
                            {
                                Id = (Guid)reader["ID"],
                                IsAuthenticate = (bool)reader["IsAuthenticate"],
                                MustChangePwd = GetValueOrDefault<bool?>(reader, "MustChangePwd")
                            };
                        }
                    }
                    
                    int returnValue = (int)returnValueParam.Value;
                    if (returnValue == -1)
                    {
                        // Lève une exception avec le message d'erreur de la SP
                        throw new Exception(errorMessageParam.Value.ToString());
                    }
                }
            }
            return authResult;
        }

        // Méthode 2: Récupère le profil complet de l'utilisateur
        public User? GetUserByUsername(string username)
        {
            User? user = null;
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("Utilisateur_GetByUserName", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", username);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = MapToUser(reader);
                        }
                    }
                }
            }
            return user;
        }

        private User MapToUser(SqlDataReader reader)
        {
             return new User
            {
                Id = (Guid)reader["ID"],
                Name = GetValueOrDefault<string>(reader, "Name"),
                UserName = GetValueOrDefault<string>(reader, "UserName"),
                Password = null,
                LocationID = (int)reader["LocationID"],
                LocationName = GetValueOrDefault<string>(reader, "LocationName"),
                EmployeeNumber = GetValueOrDefault<string>(reader, "EmployeeNumber"),
                FunctionName = GetValueOrDefault<string>(reader, "FunctionName"),
                Email = GetValueOrDefault<string>(reader, "Email"),
                MustChangePwd = GetValueOrDefault<bool?>(reader, "MustChangePwd"),
                LastChangedPassword = GetValueOrDefault<DateTime?>(reader, "LastChangedPassword"),
                IsDisabled = (bool)reader["IsDisabled"],
                CreationUtilisateur = GetValueOrDefault<string>(reader, "CreationUtilisateur"),
                CreationDate = (DateTime)reader["CreationDate"],
                ModificationUtilisateur = GetValueOrDefault<string>(reader, "ModificationUtilisateur"),
                ModificationDate = GetValueOrDefault<DateTime?>(reader, "ModificationDate"),
                RowVersionKey = (byte[])reader["RowVersionKey"],
                MagasinID = GetValueOrDefault<int?>(reader, "MagasinID"),
                MagasinNom = GetValueOrDefault<string>(reader, "MagasinNom"),
                //PontBasculeID = GetValueOrDefault<int?>(reader, "PontBasculeID")
            };
        }
        
        private T GetValueOrDefault<T>(SqlDataReader reader, string columnName)
        {
            var value = reader[columnName];
            return value == DBNull.Value ? default(T) : (T)value;
        }
    }
}