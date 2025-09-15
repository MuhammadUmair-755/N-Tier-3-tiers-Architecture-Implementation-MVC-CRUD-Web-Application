using Microsoft.AspNetCore.Mvc;
using Business_Tier.IServices;
using N_Tier_Arcitecture.ViewModelMappers.StudentViewModelMapper;
using N_Tier_Arcitecture.Entities;
using N_Tier_Arcitecture.ViewModelToDtoMapper.StudentVMtoDto;

namespace N_Tier_Arcitecture.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> Index() 
        {
            // DTOs to VM
            var student = StudentViewModelMapper.StudentViewModelMap(await _studentService.GetAllAsync());
            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {          
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(StudentViewModel studentViewModel)
        {
            if (!ModelState.IsValid)
            {               
                return View(studentViewModel);
            }
            // VM to DTO
            await _studentService.CreateAsync(StudentVMtoDto.StudentViewModelMap(studentViewModel));
            
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var student = StudentViewModelMapper.StudentViewModelMap(await _studentService.FindAsync(id));
            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var student = StudentViewModelMapper.StudentViewModelMap(await _studentService.FindAsync(id));
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(StudentViewModel studentViewModel)
        {
            if(!ModelState.IsValid)
            {
                return View(studentViewModel);
            }

            // VM to DTO
            await _studentService.UpdateAsync(StudentVMtoDto.StudentViewModelMap(studentViewModel));
            return RedirectToAction("Index");
        }
        [HttpGet,ActionName("Delete")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var student = StudentViewModelMapper.StudentViewModelMap(await _studentService.FindAsync(id));
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {          
            await _studentService.DeleteAsync(id);
            return RedirectToAction("Index");
        }            

    }
}
