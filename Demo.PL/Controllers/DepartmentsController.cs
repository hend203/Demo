using Demo.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    public class DepartmentsController : Controller
    {

        /* Model Biding (Transfering Data between the Controller (Action Method) and View)
         * 
         * 1. Model => Strongly Type Model Model<T>
         * 2. ViewData
         * 3. ViewBag (Dynamic)
         * 4. ViewModel (Dto)
         */
        private const int PageSize = 10;
        private readonly IDepartmentService _departmentService;
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        public async Task<IActionResult> Index(int pageIndex = 1) // Get All Page
        {
            var result = await _departmentService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data); // Biding with Model
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            var result = await _departmentService.CreateAsync(department);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(department);
            }

            return RedirectToAction(nameof(Index));
        }

        // Get By ID (Details) , Edit, Delete

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Department department)
        {
            if (id != department.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _departmentService.UpdateAsync(department);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error);
                else
                    return RedirectToAction(nameof(Index));
            }  
            
            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _departmentService.DeleteAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> DepartmentControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _departmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
