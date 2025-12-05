using ManteioCrudOper.Models;

namespace ManteioCrudOper.Services.Interface
{
    public interface IEmpService
    {
        List<EmployeeModel> GetAll();

        EmployeeModel Create(EmployeeModel emp);

        void SoftDel(int id);

        void Update(EmployeeModel emp);

        EmployeeModel GetByEmpId(int id);
        
    }
}
