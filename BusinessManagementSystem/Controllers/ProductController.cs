using BusinessManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace BusinessManagementSystem.Controllers
{
    public class ProductController : Controller
    {
        ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
