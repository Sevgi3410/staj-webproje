using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eticaret.Core.Entities
{
    public class UrunResim:IEntity
    {
        public int Id { get; set; }

        [Display(Name = "Resim Adı"),StringLength(250)]
        public string? Name { get; set; }

        [Display(Name = "Resim Açıklama (Alt Tagı)"),StringLength(500)]
        public string? Alt {  get; set; }

        [Display(Name = "Ürün")]
        public int? ProductId { get; set; }

        [Display(Name = "Ürün")]
        public ProductImage Product {  get; set; }


    }
}
