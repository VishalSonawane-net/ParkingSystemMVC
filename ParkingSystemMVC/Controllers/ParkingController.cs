namespace ParkingSystemMVC.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ParkingSystemMVC.Data;
    using ParkingSystemMVC.Models;

    public class ParkingController : Controller
    {
        private readonly DBHelper _db;

        public ParkingController(DBHelper db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewBag.Dashboard = _db.GetDashboard(); // 👈 new
            var data = _db.GetAll();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Parking p)
        {
            _db.AddVehicle(p);
            return RedirectToAction("Index");
        }

        public IActionResult Exit(int id)
        {
            _db.ExitVehicle(id);
            return RedirectToAction("Index");
        }

        public IActionResult EarningReport(int days = 1)
        {
            var data = _db.GetReportByDays(days);
            ViewBag.Days = days;
            return View(data);
        }
    }
}
