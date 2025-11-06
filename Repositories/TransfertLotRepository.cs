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

        // --- MÉTHODES D'ÉCRITURE (appelées par le Controller avec une transaction) ---

        public void AddTransfert(TransfertLot transfert, SqlConnection conn, SqlTransaction tran)
        {
            // Utilise la procédure de création standard
            using (var cmd = new SqlCommand("V5_Transfert_Lot_New", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                
                // --- Mappage des paramètres ---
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
                cmd.Parameters.AddWithValue("@statut", (object)transfert.Statut ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@magasinTheoReceptionID", (object)transfert.MagReceptionTheoID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreationUser", (object)transfert.CreationUtilisateur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@modeTransfertID", (object)transfert.ModeTransfertID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@typeOperationID", (object)transfert.TypeOperationID ?? DBNull.Value);

                // Paramètres de sortie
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
        
        public void UpdateReception(Guid id, ReceptionDto reception, TransfertLot transfertRef, SqlConnection conn, SqlTransaction tran)
        {
            // Utilise la procédure de réception standard
            using (var cmd = new SqlCommand("V5_TransfertLot_Reception_Modify", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                
                // --- Mappage des paramètres ---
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

        // --- MÉTHODES DE LECTURE (ouvrent leur propre connexion) ---
        
        public List<TransfertLot> GetAllTransferts()
        {
            // Utilise la procédure de sélection standard
            // Note: GetTransfertsAvecFiltres utilise @EnTransit = 1 par défaut, 
            // ceci ne retournera que les transferts EN TRANSIT.
            // Si vous voulez TOUS les transferts, il faut modifier GetTransfertsAvecFiltres
            // ou utiliser une autre méthode.
            
            // Pour l'instant, nous modifions GetTransfertsAvecFiltres pour qu'il utilise 
            // @EnTransit = 0 par défaut pour le GetAll().
            var cmd = new SqlCommand("V5_Transfert_Lot_Select");
            cmd.Parameters.AddWithValue("@EnTransit", 0); // Force "Tous" pour GetAll
            return GetTransfertsAvecFiltres(cmd);
        }

        public TransfertLot? GetTransfertById(Guid id)
        {
            // Utilise la procédure de sélection standard
            var cmd = new SqlCommand("V5_Transfert_Lot_Select");
            
            // *** CORRECTION APPLIQUÉE ICI ***
            // On n'appelle PAS GetTransfertsAvecFiltres() car il force @EnTransit = 1 par défaut.
            // On exécute la commande nous-mêmes avec les filtres "Tous"
            // pour être sûr de trouver l'enregistrement par son ID.

            var transferts = new List<TransfertLot>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;

                // Assurer que tous les paramètres par défaut sont définis
                cmd.Parameters.AddWithValue("@CropYear", "{Tous}");
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@siteID", -1);
                cmd.Parameters.AddWithValue("@ExportateurID", -1);
                cmd.Parameters.AddWithValue("@statut", "-1");
                cmd.Parameters.AddWithValue("@MagasinExpeditionID", -1);
                cmd.Parameters.AddWithValue("@MagasinReceptionID", -1);
                
                // *** LA CORRECTION CLÉ EST ICI ***
                // On force @EnTransit = 0 (la clause "where" de la SP pour @EnTransit=0 
                // est le filtre général qui permet de tout voir)
                cmd.Parameters.AddWithValue("@EnTransit", 0); 


                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        transferts.Add(MapTransfertLotFromReader(reader));
                    }
                }
            }
            
            // On filtre en C# pour l'ID spécifique après avoir tout récupéré
            return transferts.FirstOrDefault(t => t.ID == id);
        }


       /* public List<TransfertLot> GetTransfertsFiltres(int magasinReceptionId, DateTime? startDate, DateTime? endDate)
        {
            DateTime finalEndDate = endDate ?? DateTime.Now;
            DateTime finalStartDate = startDate ?? finalEndDate.AddMonths(-1);

            // Utilise la procédure de sélection standard
            var cmd = new SqlCommand("V5_Transfert_Lot_Select");
            cmd.Parameters.AddWithValue("@StartDate", finalStartDate);
            cmd.Parameters.AddWithValue("@EndDate", finalEndDate);
            // On filtre pour les lots en transit
            cmd.Parameters.AddWithValue("@EnTransit", 1); 
            
            var transferts = GetTransfertsAvecFiltres(cmd);
            // On filtre en C# pour le magasin de réception théorique
            return transferts.Where(t => t.MagReceptionTheoID == magasinReceptionId).ToList();
        }*/


       /* public List<TransfertLot> GetTransitForConnectedMagasin(int magasinReceptionId, string? campagne, int? siteId)
        {
            DateTime finalEndDate = endDate ?? DateTime.Now;
            DateTime finalStartDate = startDate ?? finalEndDate.AddMonths(-1);

            // Utilise la procédure de sélection standard
            var cmd = new SqlCommand("V4_Lot_SelectLotReception");
            cmd.Parameters.AddWithValue("@MagasinID", magasinReceptionId);
            cmd.Parameters.AddWithValue("@CropYear", campagne);
            cmd.Parameters.AddWithValue("@siteID", siteId); 
            
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    transferts.Add(MapTransfertLotFromReader(reader));
                }
            }
            
        }*/



        /*public List<LotPourReceptionDto> GetTransitForConnectedMagasin(int magasinReceptionId, string campagne, int siteId)
        {
            var lots = new List<LotPourReceptionDto>();

            
            using (var cmd = new SqlCommand("V4_Lot_SelectLotReception", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MagasinID", magasinReceptionId);
                cmd.Parameters.AddWithValue("@CropYear", campagne);
                cmd.Parameters.AddWithValue("@siteID", siteId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lots.Add(MapLotReceptionFromReader(reader));
                    }
                }
            } 
           
            return lots;
        }*/


        // Dans TransfertLotRepository.cs
        public List<LotPourReceptionDto> GetTransitForConnectedMagasin(int magasinReceptionId, string campagne, int siteId)
        {
            var lots = new List<LotPourReceptionDto>();

            // 1. DÉCLARATION DE 'conn'
            // Vous devez obtenir la connexion depuis votre DatabaseService
            using (var conn = _dbService.GetConnection())
            {
                // 2. Le 'conn' existe maintenant et peut être passé au 'cmd'
                using (var cmd = new SqlCommand("V4_Lot_SelectLotReception", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MagasinID", magasinReceptionId);
                    cmd.Parameters.AddWithValue("@CropYear", campagne);
                    cmd.Parameters.AddWithValue("@siteID", siteId);

                    // 3. Le 'conn' existe maintenant et peut être ouvert
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lots.Add(MapLotReceptionFromReader(reader));
                        }
                    }
                } 
            } 
           
            return lots;
        }




        private LotPourReceptionDto MapLotReceptionFromReader(SqlDataReader reader)
        {
            return new LotPourReceptionDto
            {
                ID = reader.GetGuid(reader.GetOrdinal("ID")),
                CampagneID = reader.GetString(reader.GetOrdinal("CampagneID")),
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                SiteNom = reader.GetString(reader.GetOrdinal("SiteNom")),
                NumeroLot = reader.GetString(reader.GetOrdinal("NumeroLot")),
                DateComposition = reader.GetDateTime(reader.GetOrdinal("DateComposition")),
                DateExpedition = reader.GetDateTime(reader.GetOrdinal("DateExpedition")),
                NombreSacs = reader.GetInt32(reader.GetOrdinal("NombreSacs")),
                PoidsBrut = reader.GetDecimal(reader.GetOrdinal("PoidsBrut")),
                TarePalettes = reader.GetDecimal(reader.GetOrdinal("TarePalettes")),
                TareSacs = reader.GetDecimal(reader.GetOrdinal("TareSacs")),
                PoidsNet = reader.GetDecimal(reader.GetOrdinal("PoidsNet")),
                NombrePalette = reader.GetInt32(reader.GetOrdinal("NombrePalette")),
                Statut = reader.GetString(reader.GetOrdinal("statut"))
            };
        }



        public LotDetailReceptionDto? GetLotDetailForReception(Guid id)
        {
            LotDetailReceptionDto? dto = null;

            using (var conn = _dbService.GetConnection())
            {
                using (var cmd = new SqlCommand("V4_Lot_GetForReception", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dto = MapLotDetailReceptionFromReader(reader);
                        }
                    }
                }
            }
            return dto;
        }



        private LotDetailReceptionDto MapLotDetailReceptionFromReader(SqlDataReader reader)
        {
            return new LotDetailReceptionDto
            {
                ID = reader.GetGuid(reader.GetOrdinal("ID")),
                CampagneID = reader.IsDBNull(reader.GetOrdinal("CampagneID")) ? null : reader.GetString(reader.GetOrdinal("CampagneID")),
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                NumeroLot = reader.IsDBNull(reader.GetOrdinal("NumeroLot")) ? null : reader.GetString(reader.GetOrdinal("NumeroLot")),
                DateLot = reader.IsDBNull(reader.GetOrdinal("DateLot")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateLot")),
                DateExpedition = reader.IsDBNull(reader.GetOrdinal("DateExpedition")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateExpedition")),
                IdTransfert = reader.GetGuid(reader.GetOrdinal("IdTransfert")),
                NumeroTransfert = reader.IsDBNull(reader.GetOrdinal("NumeroTransfert")) ? null : reader.GetString(reader.GetOrdinal("NumeroTransfert")),
                BordereauExpedition = reader.IsDBNull(reader.GetOrdinal("BordereauExpedition")) ? null : reader.GetString(reader.GetOrdinal("BordereauExpedition")),
                ImmTracteurExpedition = reader.IsDBNull(reader.GetOrdinal("ImmTracteurExpedition")) ? null : reader.GetString(reader.GetOrdinal("ImmTracteurExpedition")),
                ImmRemorqueExpedition = reader.IsDBNull(reader.GetOrdinal("mmRemorqueExpedition")) ? null : reader.GetString(reader.GetOrdinal("mmRemorqueExpedition")),  // Attention : 'mm' vient de la PS
                MagasinID = reader.GetInt32(reader.GetOrdinal("MagasinID")),
                MagasinNom = reader.IsDBNull(reader.GetOrdinal("MagasinNom")) ? null : reader.GetString(reader.GetOrdinal("MagasinNom")),
                NombreSacs = reader.GetInt32(reader.GetOrdinal("NombreSacs")),
                PoidsBrut = reader.GetDecimal(reader.GetOrdinal("PoidsBrut")),
                TarePalettes = reader.GetDecimal(reader.GetOrdinal("TarePalettes")),
                TareSacs = reader.GetDecimal(reader.GetOrdinal("TareSacs")),
                PoidsNet = reader.GetDecimal(reader.GetOrdinal("PoidsNet")),
                NombrePalette = reader.GetInt32(reader.GetOrdinal("NombrePalette")),
                DescriptionLot = reader.IsDBNull(reader.GetOrdinal("DescriptionLot")) ? null : reader.GetString(reader.GetOrdinal("DescriptionLot")),
                statut = reader.IsDBNull(reader.GetOrdinal("statut")) ? null : reader.GetString(reader.GetOrdinal("statut")),
                Desactive = reader.GetBoolean(reader.GetOrdinal("Desactive")),
                CreationUtilisateur = reader.IsDBNull(reader.GetOrdinal("CreationUtilisateur")) ? null : reader.GetString(reader.GetOrdinal("CreationUtilisateur")),
                CreationDate = reader.GetDateTime(reader.GetOrdinal("CreationDate")),
                ModificationUtilisateur = reader.IsDBNull(reader.GetOrdinal("ModificationUtilisateur")) ? null : reader.GetString(reader.GetOrdinal("ModificationUtilisateur")),
                ModificationDate = reader.IsDBNull(reader.GetOrdinal("ModificationDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("ModificationDate")),
                RowVersionKey = reader.IsDBNull(reader.GetOrdinal("TransfertRowVersionKey")) ? null : (byte[])reader.GetValue(reader.GetOrdinal("TransfertRowVersionKey")),
                SiteNom = reader.IsDBNull(reader.GetOrdinal("SiteNom")) ? null : reader.GetString(reader.GetOrdinal("SiteNom")),
                ReferenceCoop = reader.IsDBNull(reader.GetOrdinal("ReferenceCoop")) ? null : reader.GetString(reader.GetOrdinal("ReferenceCoop")),
                EstCertifie = reader.GetInt32(reader.GetOrdinal("EstCertifie")),
                CertificationNom = reader.IsDBNull(reader.GetOrdinal("CertificationNom")) ? null : reader.GetString(reader.GetOrdinal("CertificationNom")),
                ElementEnStockID = reader.GetInt32(reader.GetOrdinal("ElementEnStockID")),
                ElementEnStock = reader.IsDBNull(reader.GetOrdinal("ElementEnStock")) ? null : reader.GetString(reader.GetOrdinal("ElementEnStock")),
                TypeChargementID = reader.GetInt32(reader.GetOrdinal("TypeChargementID")),
                TypeChargementLibelle = reader.IsDBNull(reader.GetOrdinal("TypeChargementLibelle")) ? null : reader.GetString(reader.GetOrdinal("TypeChargementLibelle")),
                DetailLivraison = reader.GetBoolean(reader.GetOrdinal("DetailLivraison"))
            };
        }




        // Méthode privée pour exécuter la lecture
        private List<TransfertLot> GetTransfertsAvecFiltres(SqlCommand cmd)
        {
            var transferts = new List<TransfertLot>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;

                // Assurer que tous les paramètres par défaut sont définis
                if (!cmd.Parameters.Contains("@CropYear")) cmd.Parameters.AddWithValue("@CropYear", "{Tous}");
                if (!cmd.Parameters.Contains("@StartDate")) cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                if (!cmd.Parameters.Contains("@EndDate")) cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
                if (!cmd.Parameters.Contains("@siteID")) cmd.Parameters.AddWithValue("@siteID", -1);
                if (!cmd.Parameters.Contains("@ExportateurID")) cmd.Parameters.AddWithValue("@ExportateurID", -1);
                if (!cmd.Parameters.Contains("@statut")) cmd.Parameters.AddWithValue("@statut", "-1");
                if (!cmd.Parameters.Contains("@MagasinExpeditionID")) cmd.Parameters.AddWithValue("@MagasinExpeditionID", -1);
                if (!cmd.Parameters.Contains("@MagasinReceptionID")) cmd.Parameters.AddWithValue("@MagasinReceptionID", -1);
                
                // Le paramètre @EnTransit DOIT être fourni par la méthode appelante 
                // (ex: GetTransitForConnectedMagasin met 1, GetAll met 0)
                // On met une valeur par défaut "sûre" (0) si jamais elle n'est pas fournie.
                if (!cmd.Parameters.Contains("@EnTransit")) cmd.Parameters.AddWithValue("@EnTransit", 0);


                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        transferts.Add(MapTransfertLotFromReader(reader));
                    }
                }
            }
            return transferts; // <-- Le return est bien ici
        }

        private TransfertLot MapTransfertLotFromReader(SqlDataReader reader)
        {
            // Mappage corrigé pour la nullabilité
            return new TransfertLot
            {
                ID = reader.GetGuid(reader.GetOrdinal("ID")),
                CampagneID = reader.GetString(reader.GetOrdinal("CampagneID")),
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                SiteNom = reader.IsDBNull(reader.GetOrdinal("SiteNom")) ? null : reader.GetString(reader.GetOrdinal("SiteNom")),
                LotID = reader.GetGuid(reader.GetOrdinal("LotID")),
                NumeroLot = reader.GetString(reader.GetOrdinal("NumeroLot")),
                ExportateurID = reader.GetInt32(reader.GetOrdinal("ExportateurID")),
                ExportateurNom = reader.IsDBNull(reader.GetOrdinal("ExportateurNom")) ? null : reader.GetString(reader.GetOrdinal("ExportateurNom")),
                NumeroExpedition = reader.IsDBNull(reader.GetOrdinal("NumeroExpedition")) ? null : reader.GetString(reader.GetOrdinal("NumeroExpedition")),
                NumBordereauExpedition = reader.IsDBNull(reader.GetOrdinal("NumBordereauExpedition")) ? null : reader.GetString(reader.GetOrdinal("NumBordereauExpedition")),
                MagasinExpeditionID = reader.IsDBNull(reader.GetOrdinal("MagasinExpeditionID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("MagasinExpeditionID")),
                MagasinExpeditionNom = reader.IsDBNull(reader.GetOrdinal("MagasinExpeditionNom")) ? null : reader.GetString(reader.GetOrdinal("MagasinExpeditionNom")),
                NombreSacsExpedition = reader.IsDBNull(reader.GetOrdinal("NombreSacsExpedition")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombreSacsExpedition")),
                NombrePaletteExpedition = reader.IsDBNull(reader.GetOrdinal("NombrePaletteExpedition")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombrePaletteExpedition")),
                TareSacsExpedition = reader.IsDBNull(reader.GetOrdinal("TareSacsExpedition")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("TareSacsExpedition")),
                TarePaletteExpedition = reader.IsDBNull(reader.GetOrdinal("TarePaletteExpedition")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("TarePaletteExpedition")),
                PoidsBrutExpedition = reader.IsDBNull(reader.GetOrdinal("PoidsBrutExpedition")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsBrutExpedition")),
                PoidsNetExpedition = reader.IsDBNull(reader.GetOrdinal("PoidsNetExpedition")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsNetExpedition")),
                ImmTracteurExpedition = reader.IsDBNull(reader.GetOrdinal("ImmTracteurExpedition")) ? null : reader.GetString(reader.GetOrdinal("ImmTracteurExpedition")),
                ImmRemorqueExpedition = reader.IsDBNull(reader.GetOrdinal("ImmRemorqueExpedition")) ? null : reader.GetString(reader.GetOrdinal("ImmRemorqueExpedition")),
                DateExpedition = reader.IsDBNull(reader.GetOrdinal("DateExpedition")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateExpedition")),
                CommentaireExpedition = reader.IsDBNull(reader.GetOrdinal("CommentaireExpedition")) ? null : reader.GetString(reader.GetOrdinal("CommentaireExpedition")),
                NumBordereauReception = reader.IsDBNull(reader.GetOrdinal("NumBordereauReception")) ? null : reader.GetString(reader.GetOrdinal("NumBordereauReception")),
                MagasinReceptionID = reader.IsDBNull(reader.GetOrdinal("MagasinReceptionID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("MagasinReceptionID")),
                MagasinReceptionNom = reader.IsDBNull(reader.GetOrdinal("MagasinReceptionNom")) ? null : reader.GetString(reader.GetOrdinal("MagasinReceptionNom")),
                NombreSacsReception = reader.IsDBNull(reader.GetOrdinal("NombreSacsReception")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombreSacsReception")),
                NombrePaletteReception = reader.IsDBNull(reader.GetOrdinal("NombrePaletteReception")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NombrePaletteReception")),
                PoidsNetReception = reader.IsDBNull(reader.GetOrdinal("PoidsNetReception")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsNetReception")),
                PoidsBrutReception = reader.IsDBNull(reader.GetOrdinal("PoidsBrutReception")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PoidsBrutReception")), // CORRECTION: PoidsBrutReception
                TareSacsReception = reader.IsDBNull(reader.GetOrdinal("TareSacsReception")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("TareSacsReception")),
                TarePaletteReception = reader.IsDBNull(reader.GetOrdinal("TarePaletteReception")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("TarePaletteReception")),
                ImmTracteurReception = reader.IsDBNull(reader.GetOrdinal("ImmTracteurReception")) ? null : reader.GetString(reader.GetOrdinal("ImmTracteurReception")),
                ImmRemorqueReception = reader.IsDBNull(reader.GetOrdinal("ImmRemorqueReception")) ? null : reader.GetString(reader.GetOrdinal("ImmRemorqueReception")),
                CommentaireReception = reader.IsDBNull(reader.GetOrdinal("CommentaireReception")) ? null : reader.GetString(reader.GetOrdinal("CommentaireReception")),
                DateReception = reader.IsDBNull(reader.GetOrdinal("DateReception")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateReception")),
                Statut = reader.IsDBNull(reader.GetOrdinal("Statut")) ? null : reader.GetString(reader.GetOrdinal("Statut")),
                Desactive = reader.IsDBNull(reader.GetOrdinal("Desactive")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("Desactive")),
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