using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class ProduitRepository
    {
        private readonly DatabaseService _dbService;

        public ProduitRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Produit> GetProduits()
        {
            var items = new List<Produit>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("Produit_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new Produit
                            {
                                Id = (int)reader["ID"],
                                Designation = reader["Designation"].ToString()
                            });
                        }
                    }
                }
            }
            return items;
        }
    }
}