using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class LotTypeRepository
    {
        private readonly DatabaseService _dbService;

        public LotTypeRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        // Méthode utilitaire pour gérer les valeurs DBNull de manière propre
        private T GetValueOrDefault<T>(SqlDataReader reader, string columnName)
        {
            var value = reader[columnName];
            return value == DBNull.Value ? default(T) : (T)value;
        }

        public List<LotType> GetAllLotTypes()
        {
            var lotTypes = new List<LotType>();

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_LotType_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // La procédure V2_LotType_Select peut prendre un paramètre @Status
                    // Ici on utilise la valeur par défaut pour tout récupérer
                    cmd.Parameters.AddWithValue("@Status", -1);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lotTypes.Add(MapToLotType(reader));
                        }
                    }
                }
            }
            return lotTypes;
        }

        public LotType GetLotTypeById(int id)
        {
            LotType lotType = null;
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_LotType_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lotType = MapToLotType(reader);
                        }
                    }
                }
            }
            return lotType;
        }

        private LotType MapToLotType(SqlDataReader reader)
        {
            return new LotType
            {
                Id = (int)reader["ID"],
                Designation = GetValueOrDefault<string>(reader, "Designation"),
                NombreSacs = (int)reader["NombreSacs"],
                NombrePalettes = (int)reader["NombrePalettes"],
                NombreSacsParPalettes = GetValueOrDefault<int?>(reader, "NombreSacsParPalettes"),
                PoidsStandard = (decimal)reader["PoidsStandard"],
                PoidsMin = (decimal)reader["PoidsMin"],
                PoidsMax = (decimal)reader["PoidsMax"],
                TareSacsUnitaire = GetValueOrDefault<decimal?>(reader, "TareSacsUnitaire"),
                Prefixe = GetValueOrDefault<string>(reader, "Prefixe"),
                Desactive = (bool)reader["Desactive"],
                CreationUtilisateur = GetValueOrDefault<string>(reader, "CreationUtilisateur"),
                CreationDate = GetValueOrDefault<DateTime?>(reader, "CreationDate"),
                ModificationUtilisateur = GetValueOrDefault<string>(reader, "ModificationUtilisateur"),
                ModificationDate = GetValueOrDefault<DateTime?>(reader, "ModificationDate"),
                RowVersionKey = (byte[])reader["RowVersionKey"]
            };
        }
    }
}