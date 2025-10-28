using Eticaret.Core.Entities;
using Eticaret.Servis.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eticaret.Servis.Concrete
{
    public class CartService : ICartService
    {
        public List<CartLine> CartLines = new();

        public void AddProduct(ProductImage product, int quantity)
        {
            var urun = CartLines.FirstOrDefault((Func<CartLine, bool>)(p => p.Product.Id == product.Id));
            if (urun != null)
            {
                urun.Quantity += quantity;
            }
            else
            {
                CartLines.Add(new CartLine
                {
                    Quantity = quantity,
                    Product = product
                });
            }
        }

        public void ClearAll()
        {
            CartLines.Clear();
        }

        public void RemoveProduct(ProductImage product)
        {
            CartLines.RemoveAll((Predicate<CartLine>)(p=> p.Product.Id== product.Id));
        }

        public decimal TotalPrice()
        {
            return CartLines.Sum(c=>c.Product.Price * c.Quantity);
        }

        public void UpdateProduct(ProductImage product, int quantity)
        {
            var urun = CartLines.FirstOrDefault((Func<CartLine, bool>)(p => p.Product.Id == product.Id));
            if (urun != null)
            {
                urun.Quantity = quantity;
            }
            else
            {
                CartLines.Add(new CartLine
                {
                    Quantity = quantity,
                    Product = product
                });
            }
        }
    }
}
