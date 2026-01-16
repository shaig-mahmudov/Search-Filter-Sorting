using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppPractiece.Areas.Admin.ViewModels.SliderVMs;
using WebAppPractiece.Data;
using WebAppPractiece.Models;

namespace WebAppPractiece.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Slider> sliders = await _context.Sliders.Where(m => !m.IsDeleted).ToListAsync();

            IEnumerable<GetAllSliderVM> getAllSliderVMs = sliders.Select(s => new GetAllSliderVM()
            {
                Id = s.Id,
                Image = s.Image
            });


            return View(getAllSliderVMs);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSliderVM request)
        {
            string fileName = Guid.NewGuid().ToString() + "_" + request.Photo.FileName;

            string path = Path.Combine(_env.WebRootPath, "img", fileName);

            using (FileStream fileStream = new(path, FileMode.Create))
            {
                request.Photo.CopyTo(fileStream);
            }

            Slider newSlider = new()
            {
                Image = fileName
            };

            await _context.Sliders.AddAsync(newSlider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(int id)
        {
            Slider? slider = await _context.Sliders
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (slider == null)
                return NotFound();

            GetAllSliderVM vm = new()
            {
                Id = slider.Id,
                Image = slider.Image
            };

            return View(vm);
        }
        public async Task<IActionResult> Update(int id)
        {
            Slider? slider = await _context.Sliders
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (slider == null)
                return NotFound();

            UpdateSliderVM vm = new()
            {
                Id = slider.Id,
                ExistingImage = slider.Image
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateSliderVM request)
        {
            Slider? slider = await _context.Sliders
                .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted);

            if (slider == null)
                return NotFound();

            if (request.Photo != null)
            {
                string oldPath = Path.Combine(_env.WebRootPath, "img", slider.Image);
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);

                string fileName = Guid.NewGuid() + "_" + request.Photo.FileName;
                string newPath = Path.Combine(_env.WebRootPath, "img", fileName);

                using (FileStream fs = new(newPath, FileMode.Create))
                {
                    request.Photo.CopyTo(fs);
                }

                slider.Image = fileName;
            }

            _context.Sliders.Update(slider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            Slider? slider = await _context.Sliders
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

            if (slider == null)
                return NotFound();

            slider.IsDeleted = true;

            _context.Sliders.Update(slider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
