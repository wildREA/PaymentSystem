using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    internal class PayPal : Payment
    {
        required public string Email { get; set; }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Transaction completed using PayPal account: {Email} - You're welcome!");
        }
    }
}
