namespace Demo08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Payment payment = new CashOnDelivery();
            payment.Amount = 150.75m;
            payment.TransactionId = "123456789";
            payment.PaymentDate = DateTime.Now;
            CashOnDelivery codPayment = (CashOnDelivery)payment;
            codPayment.DeliveryAddress = "123 Main St, Anytown, USA";
            codPayment.ContactNumber = "555-1234";
			payment.ProcessPayment();
			Console.WriteLine(codPayment.GetTransactionDetails());




            Console.WriteLine();
            Console.WriteLine("============================================");
			Console.WriteLine();



			Payment payment2 = new CreditCardPayment();
            payment2.Amount = 250.00m;
            payment2.TransactionId = "987654321";
            payment2.PaymentDate = DateTime.Now;
            CreditCardPayment ccPayment = (CreditCardPayment)payment2;
            ccPayment.CardNumber = "4111111111111111";
            ccPayment.CVV = "123";
            ccPayment.ExpiryDate = new DateTime(2026, 12, 31);
            payment2.ProcessPayment();
            Console.WriteLine(ccPayment.GetTransactionDetails());


            Console.WriteLine();
            Console.WriteLine("============================================");
            Console.WriteLine();
            Payment payment3 = new PayPalPayment();
            payment3.Amount = 0;
            payment3.TransactionId = "555666777";
            payment3.PaymentDate = DateTime.Now;
            PayPalPayment ppPayment = (PayPalPayment)payment3;
            ppPayment.Email = "shereen@gmail.com";
            ppPayment.PayPalTransactionId = "1@22c342x#55`8j83";
            payment3.ProcessPayment();
            

            Console.WriteLine(ppPayment.GetTransactionDetails());


        }
    }
}
