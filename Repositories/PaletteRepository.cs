using System.Data;
using api_poc.Models;
using api_poc.Services;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace api_poc.Repositories
{
    public class mouvementStockRepository
    {
        private readonly DatabaseService _dbService;

        public mouvementStockRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }


       

       public MouvementStock GetmouvementStockById(Guid id) 
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_mouvementStock_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MouvementStock
                            {
                                Id = reader["ID"] != DBNull.Value ? (Guid)reader["ID"] : null,

                                CodeMagasin = reader["CodeMagasin"] != DBNull.Value ? (int)reader["CodeMagasin"] : 0,
                                Date = reader["Date"] != DBNull.Value ? (DateTime)reader["Date"] : DateTime.MinValue,
                                CodePalette = reader["CodePalette"] != DBNull.Value ? (Guid)reader["CodePalette"] : Guid.Empty,
                                ProcessID = reader["ProcessID"] != DBNull.Value ? (Guid?)reader["ProcessID"] : null,
                                CodeTypeMouvement = reader["CodeTypeMouvement"] != DBNull.Value ? (int?)reader["CodeTypeMouvement"] : null,
                                Sens = reader["Sens"] != DBNull.Value ? (int)reader["Sens"] : 0,
                                CodeConditionnement = reader["CodeConditionnement"] != DBNull.Value ? (int)reader["CodeConditionnement"] : 0,
                                CodeReferenceConditionnement = reader["CodeReferenceConditionnement"]?.ToString() ?? string.Empty,
                                NbreUniteParPalette = reader["NbreUniteParPalette"] != DBNull.Value ? (int)reader["NbreUniteParPalette"] : 0,
                                UniteDePoids = reader["UniteDePoids"]?.ToString() ?? string.Empty,

                                PoidsBrutUnitaire = reader["PoidsBrutUnitaire"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutUnitaire"]) : 0,
                                TareUnitaireEmballage = reader["TareUnitaireEmballage"] != DBNull.Value ? Convert.ToDecimal(reader["TareUnitaireEmballage"]) : 0,
                                PoidsBrutPalette = reader["PoidsBrutPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutPalette"]) : 0,
                                TareEmballagePalette = reader["TareEmballagePalette"] != DBNull.Value ? Convert.ToDecimal(reader["TareEmballagePalette"]) : 0,
                                PoidsNetPalette = reader["PoidsNetPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsNetPalette"]) : 0,

                                Statut = reader["Statut"]?.ToString(),
                                RowVersionKey = reader["RowVersionKey"] != DBNull.Value ? (byte[])reader["RowVersionKey"] : null,
                                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString() ?? string.Empty,
                                CreationDate = reader["CreationDate"] != DBNull.Value ? (DateTime)reader["CreationDate"] : DateTime.MinValue,
                                ModificationUtilisateur = reader["ModificationUtilisateur"]?.ToString() ?? string.Empty,
                                ModificationDate = reader["ModificationDate"] != DBNull.Value ? (DateTime)reader["ModificationDate"] : DateTime.MinValue
                            };
                        }
                    }
                }
            }

            return new MouvementStock();
        }



        

        public void AddmouvementStock(MouvementStock mouvementStock)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("ps_MouvementStockProduit_new", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.AddWithValue("@CodeMagasin", mouvementStock.CodeMagasin);
                    cmd.Parameters.AddWithValue("@Date", mouvementStock.Date);
                    cmd.Parameters.AddWithValue("@CodePalette", mouvementStock.CodePalette);
                    cmd.Parameters.AddWithValue("@ProcessID", (object)mouvementStock.ProcessID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodeTypeMouvement", mouvementStock.CodeTypeMouvement);
                    cmd.Parameters.AddWithValue("@Sens", mouvementStock.Sens);
                    cmd.Parameters.AddWithValue("@CodeConditionnement", mouvementStock.CodeConditionnement);
                    cmd.Parameters.AddWithValue("@CodeReferenceConditionnement", mouvementStock.CodeReferenceConditionnement);
                    cmd.Parameters.AddWithValue("@NbreUniteParPalette", mouvementStock.NbreUniteParPalette);
                    cmd.Parameters.AddWithValue("@UniteDePoids", mouvementStock.UniteDePoids);
                    cmd.Parameters.AddWithValue("@PoidsBrutUnitaire", mouvementStock.PoidsBrutUnitaire);
                    cmd.Parameters.AddWithValue("@TareUnitaireEmballage", mouvementStock.TareUnitaireEmballage);
                    cmd.Parameters.AddWithValue("@PoidsBrutPalette", mouvementStock.PoidsBrutPalette);
                    cmd.Parameters.AddWithValue("@TareEmballagePalette", mouvementStock.TareEmballagePalette);
                    cmd.Parameters.AddWithValue("@PoidsNetPalette", mouvementStock.PoidsNetPalette);
                    cmd.Parameters.AddWithValue("@Statut", (object)mouvementStock.Statut ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreationUser", mouvementStock.CreationUtilisateur);

                    // Output parameters
                    var idParam = new SqlParameter("@ID", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(idParam);

                    var rowVersionParam = new SqlParameter("@RowVersion", SqlDbType.Timestamp) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(rowVersionParam);

                    var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(errorMessageParam);

                    // Return value
                    var returnValueParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
                    cmd.Parameters.Add(returnValueParam);

                    // Execute
                    cmd.ExecuteNonQuery();

                    // Get results
                    int returnValue = (int)cmd.Parameters["@ReturnValue"].Value;
                    string errorMessage = cmd.Parameters["@ErrorMessage"].Value?.ToString();

                    if (returnValue == -1 && !string.IsNullOrEmpty(errorMessage))
                    {
                        throw new Exception(errorMessage);
                    }
                    else if (returnValue != 0)
                    {
                        throw new Exception($"Unexpected return value: {returnValue}");
                    }

                    // Set mouvementStock properties
                    mouvementStock.Id = (Guid)cmd.Parameters["@ID"].Value;
                    mouvementStock.RowVersionKey = (byte[])cmd.Parameters["@RowVersion"].Value;
                }
            }
        }

        

        public void UpdatemouvementStock(MouvementStock mouvementStock)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_mouvementStock_Declare_mobil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.Add("@ID", SqlDbType.UniqueIdentifier).Value = mouvementStock.Id;
                    //cmd.Parameters.Add("@OrdreDeFabricationID", SqlDbType.UniqueIdentifier).Value = mouvementStock.ProductionID;
                    cmd.Parameters.Add("@ModificationUser", SqlDbType.VarChar, 255).Value = mouvementStock.ModificationUtilisateur;

                    // RowVersion (InputOutput)
                    var rvParam = cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp);
                    rvParam.Direction = ParameterDirection.InputOutput;
                    rvParam.Value = mouvementStock.RowVersionKey;
                    
                    try
                    {
                        cmd.ExecuteNonQuery();

                        // Get the new RowVersionKey
                        if (rvParam.Value != DBNull.Value)
                        {
                            mouvementStock.RowVersionKey = (byte[])rvParam.Value;
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Erreur lors de la mise à jour de la mouvementStock: " + ex.Message, ex);
                    }
                }
            }
        }



    }
}




