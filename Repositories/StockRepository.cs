using System;
using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;


namespace odm_api.Repositories
{
    public class StockRepository
    {
        private readonly DatabaseService _dbService;

        public StockRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<StockLot> GetStockLots(
            string? magasinID, string? campagneID, int? exportateurID, int? produitID,
            int? certificationID, int? typeLotID, int? gradeLotID)
        {
            var lots = new List<StockLot>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V5_StatutStockLot_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@magasinID", SqlDbType.VarChar, 50)).Value = string.IsNullOrEmpty(magasinID) ? (object)DBNull.Value : magasinID;
                    cmd.Parameters.Add(new SqlParameter("@campagneID", SqlDbType.Char, 9)).Value = string.IsNullOrEmpty(campagneID) ? "{Toute}" : campagneID;
                    cmd.Parameters.Add(new SqlParameter("@exportateurID", SqlDbType.Int)).Value = exportateurID ?? -1;
                    cmd.Parameters.Add(new SqlParameter("@produitID", SqlDbType.Int)).Value = produitID ?? -1;
                    cmd.Parameters.Add(new SqlParameter("@certificationID", SqlDbType.Int)).Value = certificationID ?? -1;
                    cmd.Parameters.Add(new SqlParameter("@typeLotID", SqlDbType.Int)).Value = typeLotID ?? -1;
                    cmd.Parameters.Add(new SqlParameter("@gradeLotID", SqlDbType.Int)).Value = gradeLotID ?? -1;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lots.Add(new StockLot
                            {
                                LotID = reader.GetGuid(reader.GetOrdinal("LotID")),
                                NumeroLot = reader["Reference"].ToString(),
                                MagasinID = (int)reader["MagasinID"],
                                MagasinNom = reader["MagasinNom"].ToString(),
                                ExportateurID = (int)reader["ExportateurID"],
                                ExportateurNom = reader["ExportateurNom"].ToString(),
                                Quantite = Convert.ToInt32(reader["Quantite"]),
                                PoidsBrut = (decimal)reader["PoidsBrut"],
                                PoidsNetAccepte = (decimal)reader["PoidsNetAccepte"],
                                TareSac = (decimal)reader["TareSacs"],
                                TarePalette = (decimal)reader["TarePalettes"],
                                // LECTURE DES NOUVEAUX CHAMPS
                                ProduitID = reader["ProduitID"] as int?,
                                LibelleProduit = reader["LibelleProduit"].ToString(),
                                CertificationID = reader["CertificationID"] as int?,
                                NomCertification = reader["NomCertification"].ToString(),
                                GradeLotID = reader["GradeLotID"] as int?,
                                LibelleGradeLot = reader["LibelleGradeLot"].ToString(),
                                TypeLotID = reader["TypeLotID"] as int?,
                                LibelleTypeLot = reader["LibelleTypeLot"].ToString()
                            });
                        }
                    }
                }
            }
            return lots;
        }
    }
}