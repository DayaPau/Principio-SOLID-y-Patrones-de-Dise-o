using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IVehicleFactory _vehicleFactory;

        public HomeController(
            IVehicleRepository vehicleRepository,
            IVehicleFactory vehicleFactory,
            ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _vehicleFactory = vehicleFactory;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Vehicles = _vehicleRepository.GetAll()
            };

            string error = Request.Query.ContainsKey("error")
                ? Request.Query["error"].ToString()
                : null;

            ViewBag.ErrorMessage = error;
            return View(model);
        }

        // MÉTODO ÚNICO PARA AGREGAR VEHÍCULOS
        // Ejemplo: /Home/AddVehicle?model=Mustang
        // Ejemplo: /Home/AddVehicle?model=Explorer
        // Ejemplo: /Home/AddVehicle?model=Escape
        [HttpGet]
        public IActionResult AddVehicle(string model)
        {
            try
            {
                var vehicle = _vehicleFactory.Create(model);
                _vehicleRepository.AddVehicle(vehicle);
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StartEngine(Guid id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(Guid id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(Guid id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
