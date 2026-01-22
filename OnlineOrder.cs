using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderProcessingSystem
{
    internal class OnlineOrder: Order, IOrder, ITrackable
    {
        public OnlineOrder(string OrderName, decimal OrderPrice):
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

        public string TrackingNumber
        {
            get { return "TRK12345"; }
            

        }
        public override void ShowOrderDetails()
        {
           
            Console.WriteLine("Online Orders......");
            Console.WriteLine($"Order Name: {OrderName}");
            
            Console.WriteLine($"Order Price: {OrderPrice}");
            Console.WriteLine($"Total: {OrderPrice}");

        }


    }
    }

