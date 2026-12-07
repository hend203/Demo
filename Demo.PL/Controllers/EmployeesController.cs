using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.PL.Utilities;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Abstractions;

namespace Demo.PL.Controllers
{
    public class EmployeesController : Controller
    {
        private const int PageSize = 10;
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;

        public EmployeesController(IEmployeeService employeeService, IDepartmentService departmentService, IMapper mapper)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await _employeeService.GetAllAsync(searchValue, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            var employees = _mapper.Map<IEnumerable<EmployeeViewModel>>(result.Data);

            var model = PaginatedList<EmployeeViewModel>.Create(employees, pageIndex, PageSize);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var departments = (await _departmentService.GetAllAsync(1, int.MaxValue)).Data
                                ?? PaginatedList<Department>.Create(Enumerable.Empty<Department>(), 1, 1);

            var listItems = new SelectList(departments, "Id", "Name");
            ViewBag.Departments = listItems;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel employeeVM)
        {
            if (!ModelState.IsValid)
            {
                var departments = (await _departmentService.GetAllAsync(1, int.MaxValue)).Data
                                ?? PaginatedList<Department>.Create(Enumerable.Empty<Department>(), 1, 1);

                var listItems = new SelectList(departments, "Id", "Name");
                ViewBag.Departments = listItems;

                return View(employeeVM);
            }

            if (employeeVM.Image is not null)
                employeeVM.ImageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");

            var employee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);

            var result = await _employeeService.CreateAsync(employee);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(employeeVM);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id) => await EmployeeControllerHandlerAsync(id, nameof(Details));
        public async Task<IActionResult> Edit(int? id) => await EmployeeControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, EmployeeViewModel employeeVM)
        {
            if (id != employeeVM.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                if (employeeVM.Image is not null)
                {
                    employeeVM.ImageName = DocumentSettings.UploadFile(employeeVM.Image, "Images");
                }

                var employee = _mapper.Map<Employee>(employeeVM);

                var result = await _employeeService.UpdateAsync(employee);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(employeeVM);
        }

        public async Task<IActionResult> Delete(int? id) => await EmployeeControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _employeeService.DeleteAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var employee = result.Data;

            try
            {
                if (employee.ImageName is not null)
                    DocumentSettings.DeleteFile(employee.ImageName, "Images");

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return View(employee);
        }

        private async Task<IActionResult> EmployeeControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            if (viewName == nameof(Edit))
            {
                var departments = (await _departmentService.GetAllAsync(1, int.MaxValue)).Data
                                 ?? PaginatedList<Department>.Create(Enumerable.Empty<Department>(), 1, 1);

                var listItems = new SelectList(departments, "Id", "Name");
                ViewBag.Departments = listItems;
            }

            var result = await _employeeService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var employeeVM = _mapper.Map<EmployeeViewModel>(result.Data);

            return View(viewName, employeeVM);
        }
    }
}
