using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebShop.Models;

namespace WebShop.ModelViews
{
    public class CartItem
    {
        public Product Product { get; set; }
        public int Amount { get; set; }
        public double TotalMoney => Amount * (Product?.Price ?? 0);
    }
}
