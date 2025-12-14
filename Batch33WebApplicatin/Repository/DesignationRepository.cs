using Batch33WebApplicatin.IRepository;
using Batch33WebApplicatin.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Batch33WebApplicatin.Repository
{
    public class DesignationRepository : IDesignationRepository
    {
        private readonly string _connectionString;

        public DesignationRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Batch33ConnectionString");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'Batch33ConnectionString' not found.");
            _connectionString = connectionString;
        }

        IEnumerable<DesignationMaster> IDesignationRepository.GetAllDesignations()
        {
            var designations = new List<DesignationMaster>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "usp_DesignationMaster_SelectAll";
                cmd.Connection = conn;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        designations.Add(new DesignationMaster
                        {
                            DesignationId = (int)reader["DesignationId"],
                            DesignationName = reader["DesignationName"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return designations;
        }

        DesignationMaster IDesignationRepository.GetDesignationById(int id)
        {
            throw new NotImplementedException();
        }

        void IDesignationRepository.CreateDesignation(DesignationMaster department)
        {
            throw new NotImplementedException();
        }

        void IDesignationRepository.DeleteDesignation(int id)
        {
            throw new NotImplementedException();
        }

        void IDesignationRepository.EditDesignation(DesignationMaster department)
        {
            throw new NotImplementedException();
        }


    }
}
