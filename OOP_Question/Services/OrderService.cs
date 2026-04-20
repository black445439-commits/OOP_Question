using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Question.Services
{
    public delegate void OrderProcessedHandler(string message);

    public class OrderService
    {
        public event OrderProcessedHandler OnOrderProcessed;

        public void CompleteOrder()
        {
            OnOrderProcessed?.Invoke("Order Completed Successfully!");
        }
    }
}
