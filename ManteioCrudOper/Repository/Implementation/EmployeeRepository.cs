using ManteioCrudOper.AddDbContext;
using ManteioCrudOper.Models;
using ManteioCrudOper.Repository.Interface;

namespace ManteioCrudOper.Repository.Implementation
{
    public class EmployeeRepository : IEmpRepo
    {
        private readonly AppDbContext _db;
        public EmployeeRepository(AppDbContext db)
        {
            _db = db;
        }
        public void Deactivate(int id)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if(emp != null)
            {
                emp.IsActive = false;
                _db.SaveChanges();
            }
        }

        public List<EmployeeModel> EmpGetAll()
        {
            return _db.Employees.Where(emp => emp.IsActive==true).ToList();
        }

        public EmployeeModel EmpGetId(int id)
        {
            return _db.Employees.FirstOrDefault(e =>
                e.EmployeeId == id && e.IsActive==true);
        }

        public void Save(EmployeeModel emp)
        {
            _db.Employees.Add(emp);
            _db.SaveChanges();
        }

        public void Update(EmployeeModel emp)
        {
            _db.Employees.Update(emp);
            _db.SaveChanges();
        }
    }
}
