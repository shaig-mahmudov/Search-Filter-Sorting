using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppPractiece.Areas.Admin.ViewModels.CategoryVMs;
using WebAppPractiece.Data;
using WebAppPractiece.Models;

namespace WebAppPractiece.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<Category> categories = await _context.Categories.OrderByDescending(m => m.Id).Where(m => !m.IsDeleted).ToListAsync();
            IEnumerable<GetAllCategoryVM> getAllCategoryVMs = categories.Select(m => new GetAllCategoryVM()
            {
                Id = m.Id,
                Name = m.Name
            });
            //foreach (var item in categories)
            //{
            //    GetAllCategoryVM model = new()
            //    {
            //        Name = item.Name
            //    };

            //    getAllCategoryVMs.Append(model);

            //}
            return View(getAllCategoryVMs.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM request)
        {
            if (!ModelState.IsValid) return View();
            bool isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower().Trim() == request.Name.ToLower().Trim());
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movduddur!!");
                return View();
            }

            Category newCategory = new()
            {
                Name = request.Name
            };

            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (category == null) return NotFound();
            DetailCategoryVM detailCategoryVM = new()
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(detailCategoryVM);
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null) return NotFound();
            UpdateCategoryVM updateCategoryVM = new()
            {
                Name = category.Name
            };
            return View(updateCategoryVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int id, UpdateCategoryVM request)
        {
            if (ModelState.IsValid) return View();

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null) return NotFound();

            bool isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower().Trim() == request.Name.ToLower().Trim() && c.Id != id);
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movduddur!!");
                return View();
            }
            //category.Name = request.Name;
            Category updatedCategory = new()
            {
                Id = category.Id,
                Name = request.Name
            };

            _context.Categories.Update(updatedCategory);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null) return NotFound();

            category.IsDeleted = true;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
