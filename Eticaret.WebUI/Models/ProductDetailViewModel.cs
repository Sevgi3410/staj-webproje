using Eticaret.Core.Entities;

namespace Eticaret.WebUI.Models
{
    public class ProductDetailViewModel
    {
        public ProductImage? Product { get; set; }

        public IEnumerable<ProductImage>? ReletadProducts { get; set; }
    }
}
