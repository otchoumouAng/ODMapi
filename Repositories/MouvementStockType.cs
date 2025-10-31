using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Services;
using System.Data;
using System.Collections.Generic;
using System;

namespace odm_api.Repositories
{
    public class MouvementStockTypeRepository
    {
        private readonly DatabaseService _dbService;

        public MouvementStockTypeRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<MouvementStockType> GetAllMouvementStockTypes()
        {
            var types = new List<MouvementStockType>();

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_MouvementStockType_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Les paramètres par défaut pour le select sont fournis par la SP
                    cmd.Parameters.AddWithValue("@Status", -1);
                    cmd.Parameters.AddWithValue("@magasinID", -1);
                    cmd.Parameters.AddWithValue("@saisieManuelle", DBNull.Value);
                    cmd.Parameters.AddWithValue("@sens", -2);
                    cmd.Parameters.AddWithValue("@EstVisibleSurSite", -1);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            types.Add(new MouvementStockType
                            {
                                ID = (int)reader["ID"],
                                Designation = reader["Designation"]?.ToString(),
                                StockTypeID = (int)reader["StockTypeID"],
                                StockTypeDesignation = reader["StockTypeDesignation"]?.ToString(),
                                Sens = reader["Sens"] as short?,
                                EstAuto = (bool)reader["EstAuto"],
                                Desactive = (bool)reader["Desactive"],
                                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                                CreationDate = (DateTime)reader["CreationDate"],
                                ModificationUtilisateur = reader["ModificationUtilisateur"]?.ToString(),
                                ModificationDate = reader["ModificationDate"] as DateTime?,
                                RowVersionKey = reader["RowVersionKey"] as byte[],
                                VisibleEnAgence = reader["VisibleEnAgence"] as bool?
                            });
                        }
                    }
                }
            }
            return types;
        }

        public MouvementStockType GetMouvementStockTypeById(int id)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V2_MouvementStockType_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MouvementStockType
                            {
                                ID = (int)reader["ID"],
                                Designation = reader["Designation"]?.ToString(),
                                StockTypeID = (int)reader["StockTypeID"],
                                StockTypeDesignation = reader["StockTypeDesignation"]?.ToString(),
                                Sens = reader["Sens"] as short?,
                                EstAuto = (bool)reader["EstAuto"],
                                Desactive = (bool)reader["Desactive"],
                                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                                CreationDate = (DateTime)reader["CreationDate"],
                                ModificationUtilisateur = reader["ModificationUtilisateur"]?.ToString(),
                                ModificationDate = reader["ModificationDate"] as DateTime?,
                                RowVersionKey = reader["RowVersionKey"] as byte[]
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
