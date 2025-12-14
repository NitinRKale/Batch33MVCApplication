using Batch33WebApplicatin.Models;

namespace Batch33WebApplicatin.IRepository
{
    public interface IDepartmentRepository
    {
        IEnumerable<DepartmentMaster> GetAllDepartments(); // Select * from DepartmentMaster
        EmployeeMaster GetDepartmentById(int id); // Select * from DepartmentMaster where DepartmentId = id
        void CreateDepartment(DepartmentMaster department); // Insert into DepartmentMaster values (...)
        void EditDepartment(DepartmentMaster department); // Update DepartmentMaster set ... where DepartmentId = department.DepartmentId
        void DeleteDepartment(int id); // Delete from DepartmentMaster where DepartmentId = id
    }
}
