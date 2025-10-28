using Eticaret.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eticaret.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class MainController : Controller
    {
        private readonly DatebaseContext _context;

        public MainController(DatebaseContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Products=_context.Products;
            return View();
        }
    }
}
