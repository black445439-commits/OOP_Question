using System;

namespace OOP_Question
{
    public class StoreOrder : Order
    {
        public StoreOrder(int id) : base(id) { }

        public override void Process()
        {
            Console.WriteLine("Processing Store Order");
        }
    }
}
