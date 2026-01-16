using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppPractiece.Areas.Admin.Services.Interfaces;
using WebAppPractiece.Areas.Admin.ViewModels.CategoryVMs;
using WebAppPractiece.Areas.Admin.ViewModels.ProductVMs;
using WebAppPractiece.Data;
using WebAppPractiece.Helpers;
using WebAppPractiece.Models;

namespace WebAppPractiece.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IFileService _fileService;


        public ProductController(AppDbContext context, IWebHostEnvironment env, IFileService fileService)
        {
            _context = context;
            _env = env;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 5)
        {
            IEnumerable<GetAllProductVM> getAllProductVMs = await _context.Products
                .Where(p => !p.IsDeleted)
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Skip((page - 1) * take)
                .Take(take)
                .Select(p => new GetAllProductVM
                {
                    Id = p.Id,
                    MainImage = p.ProductImages.FirstOrDefault(m => m.IsMain).Image,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.Category.Name
                }).OrderByDescending(p => p.Id).ToListAsync();

            int pageCount = await GetPageCount(take);

            Paginate<GetAllProductVM> paginate = new(getAllProductVMs, page, pageCount);

            return View(paginate);
        }

        public async Task<int> GetPageCount(int take)
        {
            int count = await _context.Products.Where(m => !m.IsDeleted).CountAsync();

            return (int)Math.Ceiling((decimal)count / take);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await GetAllCategories();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetAllCategories();
                return View();
            }

            if (!request.MainImage.CheckFileType("image/"))
            {
                ViewBag.Categories = await GetAllCategories();

                ModelState.AddModelError("MainImage", "Şəkil tipində olmalıdır.");
                return View();
            }

            if (request.MainImage.CheckFileSize(2000))
            {
                ViewBag.Categories = await GetAllCategories();

                ModelState.AddModelError("MainImage", "Şəkil maks 2 MB olmalıdır.");
                return View();
            }

            foreach (var item in request.AdditionalImages)
            {
                if (!item.CheckFileType("image/"))
                {
                    ViewBag.Categories = await GetAllCategories();

                    ModelState.AddModelError("AdditionalImages", "Image tipinde olmalidi.");
                    return View();
                }

                if (item.CheckFileSize(2000))
                {
                    ViewBag.Categories = await GetAllCategories();

                    ModelState.AddModelError("AdditionalImages", "Max 2 mb olmalidi.");
                    return View();
                }
            }

            bool isExist = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);

            if (!isExist)
            {
                ViewBag.Categories = await GetAllCategories();

                ModelState.AddModelError("CategoryId", "Category movcud deyil.");
                return View();
            }

            List<ProductImage> productImages = new();

            string mainFileName = request.MainImage.GenerateFileName();
            string mainImagePath = _env.WebRootPath.GetFilePath("img", mainFileName);
            request.MainImage.SaveFile(mainImagePath);

            ProductImage newMainImage = new()
            {
                Image = mainFileName,
                IsMain = true
            };

            productImages.Add(newMainImage);

            foreach (var item in request.AdditionalImages)
            {
                string additionalFileName = item.GenerateFileName();
                string additionalImagePath = _env.WebRootPath.GetFilePath("img", additionalFileName);
                item.SaveFile(additionalImagePath);

                ProductImage newAdditionalImage = new()
                {
                    Image = additionalFileName
                };

                productImages.Add(newAdditionalImage);
            }

            Product newProduct = new()
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                ProductImages = productImages
            };

            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);

            if (product == null) return NotFound();
            ViewBag.Categories = await GetAllCategories();
            UpdateProductVM updateProductVM = new()
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId.Value,
                MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image,
                AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList()
            };

            return View(updateProductVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateProductVM request)
        {
            if (id is null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product is null) return NotFound();
            bool categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);
            if (!categoryExists)
            {
                ViewBag.Categories = await GetAllCategories();
                request.MainPhoto = product.ProductImages.FirstOrDefault(p => p.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages.Where(p => !p.IsMain).Select(p => p.Image).ToList();
                ModelState.AddModelError("CategoryId", "Category tapılmadı!");
                return View(request);
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetAllCategories();
                request.MainPhoto = product.ProductImages.FirstOrDefault(p => p.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages.Where(p => !p.IsMain).Select(p => p.Image).ToList();
                return View(request);
            }
            if (request.MainImage != null)
            {
                if (!request.MainImage.CheckFileType("image/"))
                {
                    ModelState.AddModelError("MainImage", "Main şəkil tipində olmalıdır!");
                    return View(request);
                }
                if (request.MainImage.CheckFileSize(2000))
                {
                    ModelState.AddModelError("MainImage", "Max 2MB ola bilər!");
                    return View(request);
                }
                var oldMain = product.ProductImages.FirstOrDefault(p => p.IsMain);
                if (oldMain != null)
                {
                    string oldMainPath = _env.WebRootPath.GetFilePath("img", oldMain.Image);
                    if (_fileService.FileExists(oldMainPath))
                        _fileService.Delete(oldMainPath);
                }

                string mainFileName = request.MainImage.GenerateFileName();
                string mainPath = _env.WebRootPath.GetFilePath("img", mainFileName);
                request.MainImage.SaveFile(mainPath);

                if (oldMain != null)
                {
                    oldMain.Image = mainFileName;
                }
                else
                {
                    product.ProductImages.Add(new ProductImage
                    {
                        Image = mainFileName,
                        IsMain = true
                    });
                }
            }
            if (request.AdditionalImages != null && request.AdditionalImages.Any())
            {
                foreach (var image in request.AdditionalImages)
                {
                    if (!image.CheckFileType("image/"))
                    {
                        ModelState.AddModelError("AdditionalImages", "Şəkil tipində olmalıdır!");
                        return View(request);
                    }
                    if (image.CheckFileSize(2000))
                    {
                        ModelState.AddModelError("AdditionalImages", "Max 2MB ola bilər!");
                        return View(request);
                    }
                }

                var oldAdditional = product.ProductImages.Where(p => !p.IsMain).ToList();

                foreach (var img in oldAdditional)
                {
                    string oldPath = _env.WebRootPath.GetFilePath("img", img.Image);
                    if (_fileService.FileExists(oldPath))
                        _fileService.Delete(oldPath);
                }

                _context.ProductImages.RemoveRange(oldAdditional);

                foreach (var image in request.AdditionalImages)
                {
                    string fileName = image.GenerateFileName();
                    string path = _env.WebRootPath.GetFilePath("img", fileName);
                    image.SaveFile(path);

                    product.ProductImages.Add(new ProductImage
                    {
                        Image = fileName,
                        IsMain = false
                    });
                }
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<SelectList> GetAllCategories()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return new SelectList(categories, "Id", "Name");
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
                .Include(m => m.ProductImages)
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            DetailProductVM detailProductVM = new()
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryName = product.Category.Name,
                ProductImages = product.ProductImages
            };
            return View(detailProductVM);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            Product? product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}