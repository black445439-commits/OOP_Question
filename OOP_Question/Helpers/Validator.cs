using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Question.Helpers
{
    public static class Validator
    {
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrEmpty(name);
        }
    }
}
