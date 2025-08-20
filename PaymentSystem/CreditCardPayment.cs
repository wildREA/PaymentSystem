using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    internal class CreditCardPayment : Payment
    {
        required public string CardNumber { get; set; }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Transaction completed using card: {CardNumber}... Woops!");
        }
    }
}
