using Eticaret.Core.Entities;
using Eticaret.Data;
using Eticaret.Servis.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eticaret.WebUI.ViewComponents
{
    public class Categories: ViewComponent
    {
        private readonly IService<Category> _service;

        public Categories(IService<Category> service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _service.GetAllAsync(c=>c.IsActive && c.IsTopMenu));
        }
    }
}
