using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Question
{
    public class OnlineOrder : Order
    {
        public OnlineOrder(int id) : base(id) { }

        public override void Process()
        {
            Console.WriteLine("Processing Online Order");
        }
    }
}
