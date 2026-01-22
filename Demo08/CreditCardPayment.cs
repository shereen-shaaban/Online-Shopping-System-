using System;
using System.Collections.Generic;
using System.Text;

namespace Demo08
{
    public class CreditCardPayment : Payment
    {
        public CreditCardPayment()
        {
			Console.WriteLine("credit class");

		}
        public string CardNumber { get; set; }
        public string CVV { get; set; }
        public DateTime ExpiryDate { get; set; }
        public override bool ProcessPayment()
        {
			Console.WriteLine("credit card  payment ");
			if (Amount > 0)
            {
                if(CVV.Length==2&& ExpiryDate>DateTime.Now)
                PaymentDate = DateTime.Now;
				Console.WriteLine("credit card payment success");

				return true;
            }
			
			return false;
        }
        public override string GetTransactionDetails()
        {
            if (ProcessPayment() == true)
            {
            return @$"[Credit Card]
Transaction ID: { TransactionId},
Amount: { Amount},
Payment Date: { PaymentDate} "
;
            }
            return "payment failed";
		}

    
    }
}
