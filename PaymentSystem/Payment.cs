namespace PaymentSystem
{
    internal class Payment
    {
        public decimal Amount { get; set; } = 10000;
        required public string Currency { get; set; } = "EUR";

        static void Main(string[] args)
        {
            var payment = new Payment { Currency = "EUR" };
            payment.ProcessPayment();
            var creditcard = new CreditCardPayment { Currency = "EUR", CardNumber = "1234 5678 9012 3456" };
            creditcard.ProcessPayment();
            var paypal = new PayPal { Currency = "EUR", Email = "user@example.com" };
            paypal.ProcessPayment();
        }
        public virtual void ProcessPayment()
        {
            Console.WriteLine("Your transaction was lost during processing. :/");
        }
    }
}
