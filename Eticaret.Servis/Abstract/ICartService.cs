using Eticaret.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eticaret.Servis.Abstract
{
    public interface ICartService
    {
        void AddProduct(ProductImage product,int quantity);
        void UpdateProduct(ProductImage product,int quantity);
        void RemoveProduct(ProductImage product);
        decimal TotalPrice();
        void ClearAll();


    }
}
