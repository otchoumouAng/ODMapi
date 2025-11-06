using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Services;
using System.Data;

namespace odm_api.Repositories
{
    public class ParametreRepository
    {
        private readonly DatabaseService _dbService;

        public ParametreRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public Parametre GetAllParametres()
        {

            using var conn = _dbService.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("Parametres_Select", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = cmd.ExecuteReader();

            if(reader.Read())
            {
                return new Parametre
                {
                    Sites           = reader["Sites"]           as int?,
                    Campagne        = reader["Campagne"]        as string,
                    Exportateur     = reader["Exportateur"]     as int?,
                    ExportateurNom  = reader["ExportateurNom"]  as string,
                    NomSociete      = reader["NomSociete"]      as string,
                    AdresseSociete  = reader["AdresseSociete"]  as string,
                    TelSociete      = reader["TelSociete"]      as string
                };
            }
            else{
                return null;
            }

        }
    }
}