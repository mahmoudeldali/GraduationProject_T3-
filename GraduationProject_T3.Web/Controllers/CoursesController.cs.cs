using GraduationProject_T3.DAL.Entities;
using GraduationProject_T3.BLL.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace GraduationProject_T3.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _service;
        private readonly IUserService _userService;
        public CoursesController(ICourseService service, IUserService
        userService)
        { _service = service; _userService = userService; }
        public async Task<IActionResult> Index(string? search)
        {
            var data = await _service.GetAllAsync(search);
            return View(data);
        }
        public async Task<IActionResult> Create()
        {
            await FillInstructors();
            return View(new Course());
        }
        [HttpPost]
        public async Task<IActionResult> Create(Course model)
        {
            if (!ModelState.IsValid)
            {
                await FillInstructors(); return
            View(model);
            }
            var ok = await _service.CreateAsync(model);
            if (!ok)
            {
                TempData["Error"] = "Course name already exists"; await
            FillInstructors(); return View(model);
            }
            TempData["Success"] = "Course created successfully"; return
            RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var c = await _service.GetAsync(id);
            if (c is null) return NotFound();
            await FillInstructors();
            return View(c);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Course model)
        {
            if (!ModelState.IsValid)
            {
                await FillInstructors(); return
            View(model);
            }
            var ok = await _service.UpdateAsync(model);
            if (!ok)
            {
                TempData["Error"] = "Course name already exists"; await
            FillInstructors(); return View(model);
            }
            TempData["Success"] = "Course updated"; return
            RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Course deleted";
            return RedirectToAction(nameof(Index));
        }
        private async Task FillInstructors()
        {
            var instructors = await _userService.GetAllAsync(Role.Instructor);
            ViewBag.Instructors = new
            Microsoft.AspNetCore.Mvc.Rendering.SelectList(instructors, "Id", "Name");
        }
    }
}
