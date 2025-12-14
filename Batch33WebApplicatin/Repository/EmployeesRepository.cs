using Batch33WebApplicatin.IRepository;
using Batch33WebApplicatin.Models;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.Data.SqlClient;
using NuGet.Protocol.Plugins;
using System.Data;

namespace Batch33WebApplicatin.Repository
{
    public class EmployeesRepository : IEmployeesRepository
    {
        private readonly string _connectionString;

        public EmployeesRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Batch33ConnectionString");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'Batch33ConnectionString' not found.");
            }
            _connectionString = connectionString;
        }


        public IEnumerable<EmployeeMaster> GetAllEmployees()
        {
            var employeeList = new List<EmployeeMaster>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.CommandText = "usp_EmployeeMaster_SelectAll";
                sqlCommand.Connection = connection;
                connection.Open();

                using (SqlDataReader reader = sqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var employee = new EmployeeMaster
                        {
                            EmployeeId = (int)reader["EmployeeId"],
                            FirstName = reader["FirstName"]?.ToString() ?? string.Empty,
                            LastName = reader["LastName"]?.ToString() ?? string.Empty,
                            EmailId = reader["EmailId"]?.ToString() ?? string.Empty,
                            EmpAddress = reader["EmpAddress"]?.ToString() ?? string.Empty,
                            EmpCity = reader["EmpCity"]?.ToString() ?? string.Empty,
                            EmpStatus = reader["EmpStatus"] != DBNull.Value && (bool)reader["EmpStatus"],
                            EmpQualification = reader["EmpQualification"]?.ToString() ?? string.Empty,
                            BirthDate = reader["BirthDate"] as DateTime?,
                            HireDate = reader["HireDate"] as DateTime?,
                            EmpGrade = reader["EmpGrade"]?.ToString() ?? string.Empty,
                            EmpSalary = reader["EmpSalary"] != DBNull.Value ? (decimal)reader["EmpSalary"] : 0,
                            DepartmentId = reader["DepartmentId"] != DBNull.Value ? (int)reader["DepartmentId"] : 0,
                            DesignationId = reader["DesignationId"] != DBNull.Value ? (int)reader["DesignationId"] : 0,
                            IsDeleted = reader["IsDeleted"] != DBNull.Value ? (bool?)reader["IsDeleted"] : null,
                            Department = new DepartmentMaster
                            {
                                DepartmentId = reader["DepartmentId"] != DBNull.Value ? (int)reader["DepartmentId"] : 0,
                                DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty
                            },
                            Designation = new DesignationMaster
                            {
                                DesignationId = reader["DesignationId"] != DBNull.Value ? (int)reader["DesignationId"] : 0,
                                DesignationName = reader["DesignationName"]?.ToString() ?? string.Empty
                            }
                        };
                        employeeList.Add(employee);
                    }
                }
            }
            return employeeList;
        }

        public EmployeeMaster GetEmployeeById(int id)
        {
            var employee = new EmployeeMaster();

            using (var connection = new SqlConnection(_connectionString))
            {
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "usp_EmployeeMaster_SelectById";
                sqlCommand.Connection = connection;

                sqlCommand.Parameters.AddWithValue("@EmployeeId", id);

                connection.Open();
                using (SqlDataReader reader = sqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employee.EmployeeId = (int)reader["EmployeeId"];
                        employee.FirstName = reader["FirstName"]?.ToString() ?? string.Empty;
                        employee.LastName = reader["LastName"]?.ToString() ?? string.Empty;
                        employee.EmailId = reader["EmailId"]?.ToString() ?? string.Empty;
                        employee.EmpAddress = reader["EmpAddress"]?.ToString() ?? string.Empty;
                        employee.EmpCity = reader["EmpCity"]?.ToString() ?? string.Empty;
                        employee.EmpStatus = reader["EmpStatus"] != DBNull.Value && (bool)reader["EmpStatus"];
                        employee.EmpQualification = reader["EmpQualification"]?.ToString() ?? string.Empty;
                        employee.BirthDate = reader["BirthDate"] as DateTime?;
                        employee.HireDate = reader["HireDate"] as DateTime?;
                        employee.EmpGrade = reader["EmpGrade"]?.ToString() ?? string.Empty;
                        employee.EmpSalary = reader["EmpSalary"] != DBNull.Value ? (decimal)reader["EmpSalary"] : 0;
                        employee.DepartmentId = reader["DepartmentId"] != DBNull.Value ? (int)reader["DepartmentId"] : 0;
                        employee.DesignationId = reader["DesignationId"] != DBNull.Value ? (int)reader["DesignationId"] : 0;
                        employee.IsDeleted = reader["IsDeleted"] != DBNull.Value ? (bool?)reader["IsDeleted"] : null;
                        employee.Department = new DepartmentMaster
                        {
                            DepartmentId = reader["DepartmentId"] != DBNull.Value ? (int)reader["DepartmentId"] : 0,
                            DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty
                        };
                        employee.Designation = new DesignationMaster
                        {
                            DesignationId = reader["DesignationId"] != DBNull.Value ? (int)reader["DesignationId"] : 0,
                            DesignationName = reader["DesignationName"]?.ToString() ?? string.Empty
                        };
                    }

                }
                return employee;
            }
        }

        public string CreateEmployee(EmployeeMaster employee)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "usp_EmployeeMaster_Insert";
                sqlCommand.Connection = connection;

                sqlCommand.Parameters.AddWithValue("@FirstName", employee.FirstName);
                sqlCommand.Parameters.AddWithValue("@LastName", employee.LastName);
                sqlCommand.Parameters.AddWithValue("@EmailId", employee.EmailId);
                sqlCommand.Parameters.AddWithValue("@EmpAddress", employee.EmpAddress);
                sqlCommand.Parameters.AddWithValue("@EmpCity", employee.EmpCity);
                sqlCommand.Parameters.AddWithValue("@EmpStatus", employee.EmpStatus);
                sqlCommand.Parameters.AddWithValue("@EmpQualification", employee.EmpQualification);
                sqlCommand.Parameters.AddWithValue("@BirthDate", (object?)employee.BirthDate ?? DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@EmpGrade", employee.EmpGrade);
                sqlCommand.Parameters.AddWithValue("@EmpSalary", employee.EmpSalary);
                sqlCommand.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                sqlCommand.Parameters.AddWithValue("@DesignationId", employee.DesignationId);

                // Output parameter (VARCHAR)
                SqlParameter outputParam = new SqlParameter("@Result", SqlDbType.VarChar, 50)
                {
                    Direction = ParameterDirection.Output
                };
                sqlCommand.Parameters.Add(outputParam);

                connection.Open();
                sqlCommand.ExecuteNonQuery();

                // Retrieve output value
                string? result = sqlCommand.Parameters["@Result"].Value as string;


                return result ?? "No result returned";
            }
        }

        public string UpdateEmployee(EmployeeMaster employee)
        {
            using(var connection = new SqlConnection(_connectionString))
            {
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "usp_EmployeeMaster_Update";
                sqlCommand.Connection = connection;
                sqlCommand.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                sqlCommand.Parameters.AddWithValue("@FirstName", employee.FirstName);
                sqlCommand.Parameters.AddWithValue("@LastName", employee.LastName);
                sqlCommand.Parameters.AddWithValue("@EmailId", employee.EmailId);
                sqlCommand.Parameters.AddWithValue("@EmpAddress", employee.EmpAddress);
                sqlCommand.Parameters.AddWithValue("@EmpCity", employee.EmpCity);
                sqlCommand.Parameters.AddWithValue("@EmpStatus", employee.EmpStatus);
                sqlCommand.Parameters.AddWithValue("@EmpQualification", employee.EmpQualification);
                sqlCommand.Parameters.AddWithValue("@BirthDate", (object?)employee.BirthDate ?? DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@EmpGrade", employee.EmpGrade);
                sqlCommand.Parameters.AddWithValue("@EmpSalary", employee.EmpSalary);
                sqlCommand.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                sqlCommand.Parameters.AddWithValue("@DesignationId", employee.DesignationId);
                
                // Output parameter (VARCHAR)
                SqlParameter outputParam = new SqlParameter("@Result", SqlDbType.VarChar, 50)
                {
                    Direction = ParameterDirection.Output
                };
                sqlCommand.Parameters.Add(outputParam);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                // Retrieve output value
                string? result = sqlCommand.Parameters["@Result"].Value as string;
                return result ?? "No result returned";
            }
        }

        public string DeleteEmployee(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "usp_EmployeeMaster_Delete";
                sqlCommand.Connection = connection;
                sqlCommand.Parameters.AddWithValue("@EmployeeId", id);                

                // Output parameter (VARCHAR)
                SqlParameter outputParam = new SqlParameter("@Result", SqlDbType.VarChar, 50)
                {
                    Direction = ParameterDirection.Output
                };

                sqlCommand.Parameters.Add(outputParam);
                connection.Open();
                sqlCommand.ExecuteNonQuery();


                // Retrieve output value
                string? result = sqlCommand.Parameters["@Result"].Value as string;
                return result ?? "No result returned";
            }
        }
    }
}
