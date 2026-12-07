using Demo.BLL.Interfaces;
using Demo.BLL.Models;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork) 
            => _unitOfWork = unitOfWork;

        public async Task<Result<Department>> CreateAsync(Department department)
        {
           await _unitOfWork.Departments.CreateAsync(department);
           await _unitOfWork.SaveChangesAsync();
            return Result<Department>.Success(department);
        }

        public async Task<Result<Department>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Departments.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Department>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();
            var paginatedList = PaginatedList<Department>.Create(departments, pageIndex, pageSize);
            return Result<PaginatedList<Department>>.Success(paginatedList);
        }

        public async Task<Result<Department>> GetByIdAsync(int id)
        {
            var department = await _unitOfWork.Departments.GetAsync(id);

            return department is null ? Result<Department>.Failure("Department is not found.") : Result<Department>.Success(department);
        }

        public async Task<Result<Department>> UpdateAsync(Department department)
        {
            _unitOfWork.Departments.Update(department);
            await _unitOfWork.SaveChangesAsync();
            return Result<Department>.Success(department);
        }
    }
}
