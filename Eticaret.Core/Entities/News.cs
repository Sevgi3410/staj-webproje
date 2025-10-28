using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eticaret.Core.Entities
{
   public class News :IEntity
    {
        public int Id { get; set; }

        [Display(Name = "Adı")]

        public string Name { get; set; }

        [Display(Name = "Açıklaması")]

        public string? Description{ get; set; }

        [Display(Name = "Resim")]

        public string? Image {  get; set; }

        [Display(Name = "Aktif?")]

        public bool IsActive {  get; set; }

        [Display(Name = "Kayıt Tarihi"), ScaffoldColumn(false)]

        public DateTime CreateDate { get; set; }


        [Display(Name = "Duyuru Linki")]
        public string? Link { get; set; }
    }
}
