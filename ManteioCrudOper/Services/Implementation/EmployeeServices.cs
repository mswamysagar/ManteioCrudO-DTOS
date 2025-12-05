using ManteioCrudOper.Models;
using ManteioCrudOper.Repository.Interface;
using ManteioCrudOper.Services.Interface;

namespace ManteioCrudOper.Services.Implementation
{
    public class EmployeeServices : IEmpService
    {
        private readonly IEmpRepo _repo;

        public EmployeeServices(IEmpRepo repo)
        {
            _repo = repo;
        }
        public List<EmployeeModel> GetAll()
        {
            return _repo.EmpGetAll();
        }

        public EmployeeModel GetByEmpId(int id)
        {
           return _repo.EmpGetId(id);
        }
        public EmployeeModel Create(EmployeeModel emp)
        {
            _repo.Save(emp);
            return emp;
        }

        public void SoftDel(int id)
        {
            _repo.Deactivate(id);
        }

        public void Update(EmployeeModel emp)
        {
            _repo.Update(emp);
        }
    }
}
