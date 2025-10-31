using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class CertificationRepository
    {
        private readonly DatabaseService _dbService;

        public CertificationRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Certification> GetCertifications()
        {
            var items = new List<Certification>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("Certification_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new Certification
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