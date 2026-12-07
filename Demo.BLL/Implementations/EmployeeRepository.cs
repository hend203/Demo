using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BLL.Implementations
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Employee>> GetAllAsync(string name) // "" 
            => await _dbSet.Include(e => e.Department)
                            .Where(e => e.Name.ToUpper().Contains(name.ToUpper())) // "" Mohamed.Contins("")
                            .ToListAsync();

        public async Task<IEnumerable<Employee>> GetAllWithDepartmentAsync()
            => await _dbSet.Include(e => e.Department).ToListAsync();
    }
}
