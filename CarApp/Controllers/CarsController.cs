using Microsoft.AspNetCore.Mvc;
using CarApp.Models;

namespace CarApp.Controllers
{
    public class CarsController : Controller
    {
        private static List<Car> cars = new List<Car>();
        private static int nextId = 1;

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Car car)
        {
            if (!ModelState.IsValid)
            {
                return View(car);
            }

            car.Id = nextId++;
            cars.Add(car);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(cars);
        }

        [HttpGet]
        public IActionResult Search(string? model)
        {
            Car? car = null;

            if (!string.IsNullOrWhiteSpace(model))
            {
                car = cars.FirstOrDefault(c =>
                    c.Model.ToLower().Contains(model.ToLower()));
            }

            ViewBag.Model = model;

            return View(car);
        }
    }
}