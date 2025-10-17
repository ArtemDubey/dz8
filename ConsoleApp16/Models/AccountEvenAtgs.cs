using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16.Models
{
    public class AccountEvenAtgs
    {
        public string Message { get; }
        public int Sum { get; }
        public AccountEvenAtgs(string message, int sum)
        {
            Message = message;
            Sum = sum;
        }
    }
}
