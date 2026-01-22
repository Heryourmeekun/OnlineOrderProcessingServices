using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderProcessingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new OnlineOrder("iPhone Order", 3000000), new InStoreOrder("Shoes Purchase",-6000)
            };
            for (int i =0; i < orders.Count; i++)
            {
                orders[i].ShowOrderDetails();
                if (orders[i] is IOrder onlineOrder)
                {
                    try
                    {
                        onlineOrder.PlaceOrder();

                        Console.WriteLine($"Total: {onlineOrder.CalculateTotal()}"); 

                        if (orders[i] is ITrackable trackable)
                        {
                            Console.WriteLine($"Tracking Number : {trackable.TrackingNumber}");
                        }
                    }


                    catch (InvalidOrderException e)
                    {
                        Console.WriteLine($"Error {e.Message}");
                    }
                }
                
                Console.WriteLine();
            }

        }
    }
}
