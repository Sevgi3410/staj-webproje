using Eticaret.Core.Entities;
using Eticaret.Data;
using Eticaret.Servis.Abstract;
using Eticaret.WebUI.ExtensionMethods;
using Microsoft.AspNetCore.Mvc;

namespace Eticaret.WebUI.Controllers
{
    public class FavoritesController : Controller
    {
        /*
        private readonly DatebaseContext _context;

        public FavoritesController(DatebaseContext context)
        {
            _context = context;
        }
        */

        private readonly IService<ProductImage> _service;

        public FavoritesController(IService<ProductImage> service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var favoriler = GetFavorites();
            return View(favoriler);
        }

        private List<ProductImage>GetFavorites()
        {
            return HttpContext.Session.GetJson<List<ProductImage>>("GetFavorites")??[];

        }

        public IActionResult Add(int ProductId)
        {
            var favoriler = GetFavorites();
            var product= _service.Find(ProductId);
            if (product != null && !favoriler.Any(p=>p.Id==ProductId))
            {
                favoriler.Add(product);
                HttpContext.Session.SetJson("GetFavorites",favoriler);
            }
            return RedirectToAction("Index");
        }
        
        public IActionResult Remove(int ProductId)
        {
            var favoriler = GetFavorites();
            var product= _service.Find(ProductId);
            if (product != null && favoriler.Any(p=>p.Id==ProductId))
            {
                favoriler.RemoveAll(i=>i.Id==product.Id);
                HttpContext.Session.SetJson("GetFavorites",favoriler);
            }
            return RedirectToAction("Index");
        }
    }
}
