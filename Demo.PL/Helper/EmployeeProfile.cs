using AutoMapper;
using Demo.PL.ViewModels;

namespace Demo.PL.Helper
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<Employee, EmployeeViewModel>().ReverseMap();
        }
    }
}
