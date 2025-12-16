using Microsoft.AspNetCore.Mvc;
using WebApplication17.DAL;
using WebApplication17.ViewModels;

namespace WebApplication17.Controllers
{
    public class HomeController : Controller
    {
        AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            HomeVM vm = new HomeVM
            {
                Sliders = _context.Sliders.ToList(),
                Products = _context.Products.ToList()
            };
            return View(vm);
        }
    }
}
