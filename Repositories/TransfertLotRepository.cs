using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Models.DTOs;
using odm_api.Services;
using System.Data;

namespace odm_api.Repositories
{
    public class TransfertLotRepository
    {
        private readonly DatabaseService _dbService;

        public TransfertLotRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }


        public void UpdateReception(Guid id, ReceptionDto reception)
        {
            // Étape 1: Récupérer le transfert pour connaître son mode (total ou partiel)
            var transfert = GetTransfertById(id);
            if (transfert == null)
            {
                throw new Exception("Le transfert à réceptionner est introuvable.");
            }

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();

                // Étape 2: Choisir la bonne procédure stockée en fonction du mode
                if (transfert.ModeTransfertID == 2) // C'est un transfert PARTIEL
                {
                    
                    // V5_TransfertLot_Reception_Partielle_NewLot_Mobil
                    using (var cmd = new SqlCommand("V5_TransfertLot_Reception_Partielle_NewLot_Mobil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        // On envoie UNIQUEMENT les paramètres requis par cette procédure
                        cmd.Parameters.AddWithValue("@TransfertID", id);
                        cmd.Parameters.AddWithValue("@dateReception", reception.DateReception);
                        cmd.Parameters.AddWithValue("@destinationID", reception.DestinationID);
                        cmd.Parameters.AddWithValue("@ModificationUser", reception.ModificationUser);

                        // Paramètres de sortie
                        var errParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                        var newLotIdParam = new SqlParameter("@NewLotID", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output };
                        var rvParam = new SqlParameter("@RowVersion", SqlDbType.Timestamp) { Direction = ParameterDirection.Output };

                        cmd.Parameters.Add(errParam);
                        cmd.Parameters.Add(newLotIdParam);
                        cmd.Parameters.Add(rvParam);

                        cmd.ExecuteNonQuery();

                        string errorMessage = errParam.Value is DBNull ? null : errParam.Value.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }
                        reception.RowVersionKey = (byte[])rvParam.Value;
                    }
                }


                else // C'est un transfert TOTAL (ou non spécifié)
                {   

                    //V5_TransfertLot_Reception_Modify_mobil
                    using (var cmd = new SqlCommand("V5_TransfertLot_Reception_Modify_mobil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        // On envoie tous les paramètres attendus par l'ancienne procédure
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@dateReception", reception.DateReception);
                        cmd.Parameters.AddWithValue("@destinationID", reception.DestinationID);
                        cmd.Parameters.AddWithValue("@ModificationUser", reception.ModificationUser);
                        cmd.Parameters.AddWithValue("@ImmTracteurRec", (object)reception.ImmTracteurRec ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ImmRemorqueRec", (object)reception.ImmRemorqueRec ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@numBordereauRec", (object)reception.NumBordereauRec ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CommentaireRec", (object)reception.CommentaireRec ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@statut", reception.Statut);
                        cmd.Parameters.AddWithValue("@nombresac", reception.NombreSac);
                        cmd.Parameters.AddWithValue("@nombrepalette", reception.NombrePalette);
                        cmd.Parameters.AddWithValue("@poidsNetRecu", reception.PoidsNetRecu);
                        cmd.Parameters.AddWithValue("@tareSacRecu", reception.TareSacRecu);
                        cmd.Parameters.AddWithValue("@poidsbrut", reception.PoidsBrut);
                        cmd.Parameters.AddWithValue("@TarePaletteArrive", reception.TarePaletteArrive);

                        var rvParam = new SqlParameter("@RowVersion", SqlDbType.Timestamp) { Direction = ParameterDirection.InputOutput, Value = reception.RowVersionKey };
                        cmd.Parameters.Add(rvParam);
                        
                        var errParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(errParam);

                        cmd.ExecuteNonQuery();

                        string errorMessage = errParam.Value is DBNull ? null : errParam.Value.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }
                        reception.RowVersionKey = (byte[])rvParam.Value;
                    }
                }
            }
        }

        // V5_Transfert_Lot_Select_mobil
        public List<TransfertLot> GetAllTransferts()
        {
            var transferts = new List<TransfertLot>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V5_Transfert_Lot_Select_mobil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CropYear", "{Tous}");
                    cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@siteID", -1);
                    cmd.Parameters.AddWithValue("@ExportateurID", -1);
                    cmd.Parameters.AddWithValue("@statut", "-1");
                    cmd.Parameters.AddWithValue("@MagasinExpeditionID", -1);
                    cmd.Parameters.AddWithValue("@MagasinReceptionID", -1);
                    cmd.Parameters.AddWithValue("@EnTransit", 0);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transferts.Add(MapTransfertLotFromReader(reader));
                        }
                    }
                }
            }
            return transferts;
        }

        // V5_Transfert_Lot_Select_mobil
        public TransfertLot GetTransfertById(Guid id)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V5_Transfert_Lot_Select_mobil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // On configure les paramètres pour ne retourner qu'un seul transfert si possible
                    cmd.Parameters.AddWithValue("@CropYear", "{Tous}");
                    cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@siteID", -1);
                    cmd.Parameters.AddWithValue("@ExportateurID", -1);
                    cmd.Parameters.AddWithValue("@statut", "-1");
                    cmd.Parameters.AddWithValue("@MagasinExpeditionID", -1);
                    cmd.Parameters.AddWithValue("@MagasinReceptionID", -1);
                    cmd.Parameters.AddWithValue("@EnTransit", 0);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader.GetGuid(reader.GetOrdinal("ID")) == id)
                            {
                                return MapTransfertLotFromReader(reader);
                            }
                        }
                    }
                }
            }
            return null; // Si non trouvé
        }

        // V5_Transfert_Lot_New_Mobil
        public void AddTransfert(TransfertLot transfert)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V5_Transfert_Lot_New_Mobil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@campagneID", transfert.CampagneID);
                    cmd.Parameters.AddWithValue("@siteID", transfert.SiteID);
                    cmd.Parameters.AddWithValue("@LotID", transfert.LotID);
                    cmd.Parameters.AddWithValue("@NumBordereauExpedition", (object)transfert.NumBordereauExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@magasinExpeditionID", (object)transfert.MagasinExpeditionID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreSacs", (object)transfert.NombreSacsExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NombrePalette", (object)transfert.NombrePaletteExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TareSac", (object)transfert.TareSacsExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TarePalette", (object)transfert.TarePaletteExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@poidsBrut", (object)transfert.PoidsBrutExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@poidsNet", (object)transfert.PoidsNetExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImmTracteur", (object)transfert.ImmTracteurExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImmRemorque", (object)transfert.ImmRemorqueExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dateExpedition", (object)transfert.DateExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Commentaire", (object)transfert.CommentaireExpedition ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@statut", (object)transfert.Statut ?? "NA");
                    cmd.Parameters.AddWithValue("@magasinTheoReceptionID", (object)transfert.MagReceptionTheoID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreationUser", (object)transfert.CreationUtilisateur ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@modeTransfertID", (object)transfert.ModeTransfertID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@typeOperationID", (object)transfert.TypeOperationID ?? DBNull.Value);

                    var idParam = new SqlParameter("@ID", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output };
                    var numeroExpeditionParam = new SqlParameter("@numeroExpedition", SqlDbType.VarChar, 10) { Direction = ParameterDirection.Output };
                    var rvParam = new SqlParameter("@RowVersion", SqlDbType.Timestamp) { Direction = ParameterDirection.Output };
                    var errParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                    
                    cmd.Parameters.Add(idParam);
                    cmd.Parameters.Add(numeroExpeditionParam);
                    cmd.Parameters.Add(rvParam);
                    cmd.Parameters.Add(errParam);
                    
                    cmd.ExecuteNonQuery();

                    string errorMessage = errParam.Value is DBNull ? null : errParam.Value.ToString();
                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        throw new Exception(errorMessage);
                    }
                    
                    transfert.ID = (Guid)idParam.Value;
                    transfert.NumeroExpedition = numeroExpeditionParam.Value?.ToString();
                    transfert.RowVersionKey = (byte[])rvParam.Value;
                }
            }
        }
        
        // V5_Transfert_Lot_Select_mobil
        public List<TransfertLot> GetTransfertsFiltres(int magasinReceptionId, DateTime? startDate, DateTime? endDate)
        {    
            DateTime finalEndDate = endDate ?? DateTime.Now;
            DateTime finalStartDate = startDate ?? finalEndDate.AddMonths(-1);

            var transferts = new List<TransfertLot>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V5_Transfert_Lot_Select_mobil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    cmd.Parameters.AddWithValue("@StartDate", finalStartDate);
                    cmd.Parameters.AddWithValue("@EndDate", finalEndDate);
                    cmd.Parameters.AddWithValue("@MagasinReceptionID", magasinReceptionId);
                    cmd.Parameters.AddWithValue("@CropYear", "{Tous}");
                    cmd.Parameters.AddWithValue("@siteID", -1);
                    cmd.Parameters.AddWithValue("@ExportateurID", -1);
                    cmd.Parameters.AddWithValue("@MagasinExpeditionID", -1);
                    cmd.Parameters.AddWithValue("@EnTransit", 1);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transferts.Add(MapTransfertLotFromReader(reader));
                        }
                    }
                }
            }
            return transferts;
        }

        private TransfertLot MapTransfertLotFromReader(SqlDataReader reader)
        {
            return new TransfertLot
            {
                ID = reader.GetGuid(reader.GetOrdinal("ID")),
                CampagneID = reader.GetString(reader.GetOrdinal("CampagneID")),
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                SiteNom = reader.GetString(reader.GetOrdinal("SiteNom")),
                LotID = reader.GetGuid(reader.GetOrdinal("LotID")),
                NumeroLot = reader.GetString(reader.GetOrdinal("NumeroLot")),
                ExportateurID = reader.GetInt32(reader.GetOrdinal("ExportateurID")),
                ExportateurNom = reader.GetString(reader.GetOrdinal("ExportateurNom")),
                NumeroExpedition = reader.IsDBNull(reader.GetOrdinal("NumeroExpedition")) ? null : reader.GetString(reader.GetOrdinal("NumeroExpedition")),
                NumBordereauExpedition = reader.IsDBNull(reader.GetOrdinal("NumBordereauExpedition")) ? null : reader.GetString(reader.GetOrdinal("NumBordereauExpedition")),
                MagasinExpeditionID = reader.IsDBNull(reader.GetOrdinal("MagasinExpeditionID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("MagasinExpeditionID")),
                MagasinExpeditionNom = reader.IsDBNull(reader.GetOrdinal("MagasinExpeditionNom")) ? null : reader.GetString(reader.GetOrdinal("MagasinExpeditionNom")),
                NombreSacsExpedition = reader.IsDBNull(reader.GetOrdinal("NombreSacsExpedition")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombreSacsExpedition")),
                NombrePaletteExpedition = reader.IsDBNull(reader.GetOrdinal("NombrePaletteExpedition")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombrePaletteExpedition")),
                PoidsNetExpedition = reader.IsDBNull(reader.GetOrdinal("PoidsNetExpedition")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsNetExpedition")),
                DateExpedition = reader.IsDBNull(reader.GetOrdinal("DateExpedition")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateExpedition")),
                
                DateReception = reader.IsDBNull(reader.GetOrdinal("DateReception")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateReception")),
                MagasinReceptionID = reader.IsDBNull(reader.GetOrdinal("MagasinReceptionID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("MagasinReceptionID")),
                MagasinReceptionNom = reader.IsDBNull(reader.GetOrdinal("MagasinReceptionNom")) ? null : reader.GetString(reader.GetOrdinal("MagasinReceptionNom")),
                NombreSacsReception = reader.IsDBNull(reader.GetOrdinal("NombreSacsReception")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombreSacsReception")),
                PoidsNetReception = reader.IsDBNull(reader.GetOrdinal("PoidsNetReception")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsNetReception")),

                Statut = reader.IsDBNull(reader.GetOrdinal("Statut")) ? null : reader.GetString(reader.GetOrdinal("Statut")),
                CreationUtilisateur = reader.GetString(reader.GetOrdinal("CreationUtilisateur")),
                CreationDate = reader.GetDateTime(reader.GetOrdinal("CreationDate")),
                ModificationUtilisateur = reader.IsDBNull(reader.GetOrdinal("ModificationUtilisateur")) ? null : reader.GetString(reader.GetOrdinal("ModificationUtilisateur")),
                ModificationDate = reader.IsDBNull(reader.GetOrdinal("ModificationDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("ModificationDate")),
                RowVersionKey = reader.IsDBNull(reader.GetOrdinal("RowVersionKey")) ? null : (byte[])reader.GetValue(reader.GetOrdinal("RowVersionKey")),
                MagReceptionTheoID = reader.IsDBNull(reader.GetOrdinal("MagReceptionTheoID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("MagReceptionTheoID")),
                MagReceptionTheoNom = reader.IsDBNull(reader.GetOrdinal("MagReceptionTheoNom")) ? null : reader.GetString(reader.GetOrdinal("MagReceptionTheoNom")),
                TypeOperationID = reader.IsDBNull(reader.GetOrdinal("TypeOperationID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("TypeOperationID")),
                ModeTransfertID = reader.IsDBNull(reader.GetOrdinal("ModeTransfertID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("ModeTransfertID"))
            };
        }
    }
}

