using Eticaret.Core.Entities;
using Eticaret.Data;
using Eticaret.Servis.Abstract;
using Eticaret.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eticaret.WebUI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IService<ProductImage> _serviceProduct;

        public ProductsController(IService<ProductImage> serviceProduct)
        {
            _serviceProduct = serviceProduct;
        }

        public async Task<IActionResult> Index(string q="")
        {
            var datebaseContext = _serviceProduct.GetAllAsync(p => p.IsActive && p.Name.Contains(q) || p.Description.Contains(q));
            return View(await datebaseContext);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _serviceProduct.GetQueryable()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            var model=new ProductDetailViewModel() { Product=product,
                ReletadProducts = _serviceProduct.GetQueryable().Where(p => p.IsActive && p.CategoryId==product.CategoryId && p.Id!=product.Id)
            };
            return View(model);
        }
    }
}
