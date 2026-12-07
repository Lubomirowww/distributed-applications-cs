using System;
using System.Linq;
using System.Threading.Tasks;
using CarShowroomApp.Data;
using CarShowroomApp.Models;
using CarShowroomApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarShowroomApp.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetAccessLevel()
        {
            if (User.IsInRole("Admin")) return 2;
            if (User.Identity?.IsAuthenticated == true) return 1;
            return 0;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(
            string? searchText,
            double? maxPrice,
            string sortBy = "Price",
            bool sortDesc = false,
            int pageNumber = 1,
            int pageSize = 4)
        {
            int level = GetAccessLevel();
            IQueryable<Car> query = _context.Cars.Include(c => c.Showroom).AsNoTracking();

            var vm = new CarListViewModel { AccessLevel = level };

            if (level >= 1)
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string term = searchText.Trim().ToLower();
                    query = query.Where(c =>
                        c.MakeAndModel.ToLower().Contains(term) ||
                        c.Vin.ToLower().Contains(term));
                }

                if (maxPrice.HasValue && maxPrice.Value > 0)
                {
                    query = query.Where(c => c.Price <= maxPrice.Value);
                }

                query = (sortBy, sortDesc) switch
                {
                    ("MakeAndModel", true) => query.OrderByDescending(c => c.MakeAndModel),
                    ("MakeAndModel", false) => query.OrderBy(c => c.MakeAndModel),
                    ("MileageKm", true) => query.OrderByDescending(c => c.MileageKm),
                    ("MileageKm", false) => query.OrderBy(c => c.MileageKm),
                    ("Price", true) => query.OrderByDescending(c => c.Price),
                    _ => query.OrderBy(c => c.Price)
                };

                pageNumber = Math.Max(1, pageNumber);
                int totalItems = await query.CountAsync();
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
                if (pageNumber > totalPages) pageNumber = totalPages;

                vm.Cars = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                vm.SearchText = searchText;
                vm.MaxPrice = maxPrice;
                vm.SortBy = sortBy;
                vm.SortDesc = sortDesc;
                vm.PageNumber = pageNumber;
                vm.PageSize = pageSize;
                vm.TotalItems = totalItems;
                vm.TotalPages = totalPages;
            }
            else
            {
                var list = await query.OrderBy(c => c.Id).ToListAsync();
                vm.Cars = list;
                vm.TotalItems = list.Count;
                vm.TotalPages = 1;
            }

            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.ShowroomId = new SelectList(await _context.Showrooms.ToListAsync(), "Id", "Name");
            return View(new Car { ManufacturedDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Car car)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ShowroomId = new SelectList(await _context.Showrooms.ToListAsync(), "Id", "Name", car.ShowroomId);
                return View(car);
            }

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            ViewBag.ShowroomId = new SelectList(await _context.Showrooms.ToListAsync(), "Id", "Name", car.ShowroomId);
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Car car)
        {
            if (id != car.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.ShowroomId = new SelectList(await _context.Showrooms.ToListAsync(), "Id", "Name", car.ShowroomId);
                return View(car);
            }

            _context.Entry(car).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}