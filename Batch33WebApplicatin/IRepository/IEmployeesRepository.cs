
using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;
namespace Batch33WebApplicatin.IRepository
{
    public interface IEmployeesRepository
    {
        IEnumerable<EmployeeMaster> GetAllEmployees(); // Select * from EmployeeMaster
        EmployeeMaster GetEmployeeById(int id); // Select * from EmployeeMaster where EmployeeId = id
        string CreateEmployee(EmployeeMaster employee); // Insert into EmployeeMaster values (...)
        string UpdateEmployee(EmployeeMaster employee); // Update EmployeeMaster set ... where EmployeeId = employee.EmployeeId
        string DeleteEmployee(int id); // Delete from EmployeeMaster where EmployeeId = id
    }
}
