using ManteioCrudOper.Models;

namespace ManteioCrudOper.Repository.Interface
{
    public interface IEmpRepo
    {
        List<EmployeeModel> EmpGetAll();
        EmployeeModel EmpGetId(int id);
        void Save(EmployeeModel emp);
        void Update(EmployeeModel emp);
        void Deactivate(int id);
        
    }
}
