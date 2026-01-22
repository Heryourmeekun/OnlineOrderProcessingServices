using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderProcessingSystem
{
    internal abstract class Order
    {
        public string OrderName { get; set; }
        public decimal OrderPrice { get; set; }

        public Order(string Name, decimal Price)
        {
            OrderName = Name;
            OrderPrice = Price;
        }
        public abstract void ShowOrderDetails();
    }
}
