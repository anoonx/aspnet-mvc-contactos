using Microsoft.AspNetCore.Mvc;
using PrimerMVC.Data;

namespace PrimerMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Contactos()
        {
            var contactos = _db.Contactos.ToList();
            return View(contactos);
        }
    }
}