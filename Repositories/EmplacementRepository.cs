using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Services;
using System.Data;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class EmplacementRepository
    {
        private readonly DatabaseService _dbService;

        public EmplacementRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Emplacement> GetAll(int status, int magasinId)
        {
            var emplacements = new List<Emplacement>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_Emplacement_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@MagasinID", magasinId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            emplacements.Add(MapEmplacementFromReader(reader));
                        }
                    }
                }
            }
            return emplacements;
        }

        public Emplacement GetById(int id)
        {
            Emplacement emplacement = null;
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_Emplacement_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            emplacement = MapEmplacementFromReader(reader);
                        }
                    }
                }
            }
            return emplacement;
        }

        private Emplacement MapEmplacementFromReader(SqlDataReader reader)
        {
            return new Emplacement
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                
                // CORRECTION : Gestion des valeurs NULL pour les champs liés au magasin
                MagasinId = reader.IsDBNull(reader.GetOrdinal("MagasinID")) ? null : (int?)reader.GetInt32(reader.GetOrdinal("MagasinID")),
                MagasinDesignation = reader.IsDBNull(reader.GetOrdinal("MagasinDesignation")) ? null : reader.GetString(reader.GetOrdinal("MagasinDesignation")),
                
                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                Desactive = reader.GetBoolean(reader.GetOrdinal("Desactive")),
                CreationDate = reader.GetDateTime(reader.GetOrdinal("CreationDate")),
                CreationUtilisateur = reader.GetString(reader.GetOrdinal("CreationUtilisateur")),
                ModificationUtilisateur = reader.IsDBNull(reader.GetOrdinal("ModificationUtilisateur")) ? null : reader.GetString(reader.GetOrdinal("ModificationUtilisateur")),
                ModificationDate = reader.IsDBNull(reader.GetOrdinal("ModificationDate")) ? null : (DateTime?)reader.GetDateTime(reader.GetOrdinal("ModificationDate")),
                RowVersionKey = (byte[])reader["RowVersionKey"]
            };
        }
    }
}

