using System;

namespace OOP_Question
{
    public class DeliveryOrder : Order
    {
        public DeliveryOrder(int id) : base(id) { }

        public override void Process()
        {
            Console.WriteLine("Processing Delivery Order");
        }
    }
}
