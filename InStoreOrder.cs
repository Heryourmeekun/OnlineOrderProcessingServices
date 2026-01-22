using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderProcessingSystem
{
    internal class InStoreOrder: Order, IOrder
    {
        public InStoreOrder(string OrderName, decimal OrderPrice):
            base(OrderName, OrderPrice)
        { }
        public void PlaceOrder()
        {
            Console.WriteLine("Order placed successfully");
        }
        public decimal CalculateTotal()
        {
            if (OrderPrice < 0)
            {
                throw new InvalidOrderException("Order price cannot be negative.");
            }
            

                return OrderPrice;
        }

        public override void ShowOrderDetails()
        {
            Console.WriteLine("Indoor Orders....");
            Console.WriteLine($"Order Name: {OrderName}");
            Console.WriteLine($"Order Price: {OrderPrice}");
            Console.WriteLine($"Total: {OrderPrice}");
            
            
        }

    }
    }

