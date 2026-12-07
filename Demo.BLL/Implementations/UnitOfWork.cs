using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BLL.Implementations
{
    public class UnitOfWork : IUnitOfWork // _unitOfWork.Departments
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Lazy<IDepartmentRepository> _departmentRepository;
        private readonly Lazy<IEmployeeRepository> _employeeRepository;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _departmentRepository = new Lazy<IDepartmentRepository>(() => new DepartmentRepository(_dbContext));
            _employeeRepository = new Lazy<IEmployeeRepository>(() => new EmployeeRepository(_dbContext));
        }
        public IDepartmentRepository Departments => _departmentRepository.Value;
        public IEmployeeRepository Employees => _employeeRepository.Value;

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
    
}
