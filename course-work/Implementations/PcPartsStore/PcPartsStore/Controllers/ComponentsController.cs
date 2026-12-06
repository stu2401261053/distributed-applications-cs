using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PcPartsStore.Data;
using PcPartsStore.Models;

namespace PcPartsStore.Controllers
{
    public class ComponentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ComponentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Ниво 0 (Гост) има достъп до Read; Търсене/Сортиране/Странициране само за логнати (Ниво 1 и 2)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string sortOrder, string searchName, string searchCategory, int? pageNumber)
        {
            bool isAuthenticated = User.Identity != null && User.Identity.IsAuthenticated;

            // Ако е Гост (Ниво 0), игнорираме филтри, сортиране и странициране
            if (!isAuthenticated)
            {
                sortOrder = "";
                searchName = "";
                searchCategory = "";
                pageNumber = 1;
            }

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["SearchName"] = searchName;
            ViewData["SearchCategory"] = searchCategory;

            var components = _context.Components
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .AsQueryable();

            // Търсене по 2 критерия (Модел/SKU и Категория)
            if (isAuthenticated)
            {
                if (!string.IsNullOrEmpty(searchName))
                {
                    components = components.Where(c => c.Name.Contains(searchName) || c.Sku.Contains(searchName));
                }
                if (!string.IsNullOrEmpty(searchCategory))
                {
                    components = components.Where(c => c.Category != null && c.Category.Name.Contains(searchCategory));
                }

                // Сортиране
                components = sortOrder switch
                {
                    "name_desc" => components.OrderByDescending(c => c.Name),
                    "Price" => components.OrderBy(c => c.Price),
                    "price_desc" => components.OrderByDescending(c => c.Price),
                    _ => components.OrderBy(c => c.Name),
                };
            }

            // Гостите виждат целия списък без странициране (или голяма страница), логнатите имат странициране по 5 на страница
            int pageSize = isAuthenticated ? 5 : 1000;
            return View(await PaginatedList<Component>.CreateAsync(components.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var component = await _context.Components
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (component == null) return NotFound();
            return View(component);
        }

        // Само Администратор (Ниво 2) може да създава, редактира и трие
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Component component, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    component.ImageUrl = await SaveImageAsync(imageFile);
                }
                component.AddedOn = DateTime.Now;
                _context.Add(component);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", component.CategoryId);
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name", component.ManufacturerId);
            return View(component);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var component = await _context.Components.FindAsync(id);
            if (component == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", component.CategoryId);
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name", component.ManufacturerId);
            return View(component);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Component component, IFormFile? imageFile)
        {
            if (id != component.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    component.ImageUrl = await SaveImageAsync(imageFile);
                }
                _context.Update(component);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", component.CategoryId);
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name", component.ManufacturerId);
            return View(component);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var component = await _context.Components
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (component == null) return NotFound();
            return View(component);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var component = await _context.Components.FindAsync(id);
            if (component != null)
            {
                _context.Components.Remove(component);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "components");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return "/images/components/" + uniqueFileName;
        }
    }
}