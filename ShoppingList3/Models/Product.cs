using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingList3.Models
{
    internal class Product
    {
        public String Name { get; set; }
        public String Unit { get; set; }
        public int Quantity { get; set; }
        public bool IsBought { get; set; }

    }
}
