using System.Data;
using odm_api.Models;
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class GradeRepository
    {
        private readonly DatabaseService _dbService;

        public GradeRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Grade> GetGrades()
        {
            var items = new List<Grade>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("V6_GradeLot_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new Grade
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