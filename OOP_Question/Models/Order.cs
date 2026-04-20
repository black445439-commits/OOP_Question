using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Question
{
    public abstract class Order : IProcessable
    {
        public int Id { get; }

        private string _customerName;

        public string CustomerName
        {
            get { return _customerName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _customerName = value;
            }
        }

        public Order(int id)
        {
            Id = id;
        }

        public abstract void Process();
    }
}
