using System;
using System.Collections.Generic;
using System.Text;

namespace Demo08
{
   public abstract class Payment
	{
        protected Payment()
        {
            Console.WriteLine("iam in the base class constructor");
        }
        public decimal Amount
        {
            get;
            set;
        }
        public string TransactionId { get;
            set; }
        public DateTime PaymentDate { get; set; }
        public abstract bool ProcessPayment();
		
        public abstract string GetTransactionDetails();
        public void GenerateReceiptGenerateReceipt()
        {
            Console.WriteLine("Payment Receipt");
            Console.WriteLine("----------------");
            Console .WriteLine("base class output");
			Console.WriteLine($"Transaction ID: {TransactionId}");
            Console.WriteLine($"Amount: {Amount:C}");
            Console.WriteLine($"Payment Date: {PaymentDate}");
            Console.WriteLine("----------------");
        }
		}
}
