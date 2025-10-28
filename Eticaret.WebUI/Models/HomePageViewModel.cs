using Eticaret.Core.Entities;

namespace Eticaret.WebUI.Models
{
    public class HomePageViewModel
    {
        public List<Slider>? Sliders { get; set; }
        public List<ProductImage>? Products { get; set; }
        public List<News>? News { get; set; }

    }
}
