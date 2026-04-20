using OOP_Question.Helpers;
using OOP_Question.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Question
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>()
            {
              new OnlineOrder(1) { CustomerName = "Mohammed"},
              new StoreOrder(2) { CustomerName = "Aya"},
              new DeliveryOrder(3) { CustomerName = "Omar"}
            };

            foreach (var order in orders)
            {
                if (Validator.IsValidName(order.CustomerName))
                {
                    order.Process();
                }
            }

            var service = new OrderService();

            service.OnOrderProcessed += (msg) =>
            {
                Console.WriteLine(msg);
            };

            service.CompleteOrder();

            Console.ReadLine();
        }
    }
}
