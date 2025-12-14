using Batch33WebApplicatin.Models;

namespace Batch33WebApplicatin.IRepository
{
    public interface IDesignationRepository
    {
        IEnumerable<DesignationMaster> GetAllDesignations(); // Select * from DepartmentMaster
        DesignationMaster GetDesignationById(int id); // Select * from DepartmentMaster where DepartmentId = id
        void CreateDesignation(DesignationMaster department); // Insert into DepartmentMaster values (...)
        void EditDesignation(DesignationMaster department); // Update DepartmentMaster set ... where DepartmentId = department.DepartmentId
        void DeleteDesignation(int id); // Delete from DepartmentMaster where DepartmentId = id
    }
}
