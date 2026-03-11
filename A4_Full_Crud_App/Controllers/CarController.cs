using A4_Full_Crud_App.Models;
using A4_Full_Crud_App.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace A4_Full_Crud_App.Controllers
{
    [Authorize]
    public class CarController : Controller
    {
        private readonly CarDbContext _db;

        // constructor receives the injected DbContext
        public CarController(CarDbContext db)
        {
            _db = db;
        }

        // GET: /Car
        public IActionResult Index()
        {
            var cars = (from c in _db.Cars
                        select new CarItemIndexVm
                        {
                            Id = c.Id,
                            Make = c.Make,
                            Model = c.Model,
                            Year = c.Year,
                            Color = c.Color,
                            Price = c.Price,
                            IsElectric = c.IsElectric
                        })
                        .OrderBy(c => c.Make)
                        .ThenBy(c => c.Model)
                        .ToList();
            return View(cars);
        }

        // GET: /Car/Create
       public IActionResult Create()
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");
                
            return View(new CarItemCreateVm());
        }

        // POST: /Car/Create
        [HttpPost]
        public IActionResult Create(CarItemCreateVm vm)
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");

            if (ModelState.IsValid)
            {
                var car = new CarItem
                {
                    Make = vm.Make,
                    Model = vm.Model,
                    Year = vm.Year,
                    Color = vm.Color,
                    Price = vm.Price,
                    IsElectric = vm.IsElectric
                };

                _db.Cars.Add(car);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vm);
        }


        // GET: /Car/Edit/1
        public IActionResult Edit(int id)
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");

            var car = _db.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            var vm = new CarItemEditVm
            {
                Id = car.Id,
                Make = car.Make,
                Model = car.Model,
                Year = car.Year,
                Color = car.Color,
                Price = car.Price,
                IsElectric = car.IsElectric
            };

            return View(vm);
        }

        // POST: /Car/Edit/1
        [HttpPost]
        public IActionResult Edit(CarItemEditVm vm)
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");

            if (ModelState.IsValid)
            {
                var car = _db.Cars.FirstOrDefault(c => c.Id == vm.Id);
                if (car == null) return NotFound();

                car.Make = vm.Make;
                car.Model = vm.Model;
                car.Year = vm.Year;
                car.Color = vm.Color;
                car.Price = vm.Price;
                car.IsElectric = vm.IsElectric;

                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vm);
        }

        // GET: /Car/Delete/1
        public IActionResult Delete(int id)
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");

            var car = _db.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }

        // POST: /Car/Delete/1
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!User.HasClaim("IsAdmin", "true"))
                return RedirectToAction("Denied", "Auth");

            var car = _db.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            _db.Cars.Remove(car);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

