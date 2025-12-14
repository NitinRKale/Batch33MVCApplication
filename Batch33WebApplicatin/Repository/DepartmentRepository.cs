using Batch33WebApplicatin.IRepository;
using Batch33WebApplicatin.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Batch33WebApplicatin.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly string _connectionString;

        public DepartmentRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Batch33ConnectionString");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'Batch33ConnectionString' not found.");
            _connectionString = connectionString;
        }


        IEnumerable<DepartmentMaster> IDepartmentRepository.GetAllDepartments()
        {
            var departments = new List<DepartmentMaster>();

            using (var conn = new SqlConnection(_connectionString))
            {               
                var cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "usp_DepartmentMaster_SelectAll";
                cmd.Connection = conn;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(new DepartmentMaster
                        {
                            DepartmentId = (int)reader["DepartmentId"],
                            DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return departments;
        }

        EmployeeMaster IDepartmentRepository.GetDepartmentById(int id)
        {
            throw new NotImplementedException();
        }

        void IDepartmentRepository.CreateDepartment(DepartmentMaster department)
        {
            throw new NotImplementedException();
        }

        void IDepartmentRepository.DeleteDepartment(int id)
        {
            throw new NotImplementedException();
        }

        void IDepartmentRepository.EditDepartment(DepartmentMaster department)
        {
            throw new NotImplementedException();
        }


    }
}
