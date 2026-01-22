using System;
using System.Collections.Generic;
using System.Text;

namespace Demo08
{
    public class CreditCardPayment : Payment
    {

        public string CardNumber { get; set; }
        public int CVV { get; set; }
        public DateTime ExpiryDate { get; set; }
        public override bool ProcessPayment()
        {
            // Simulate credit card payment processing logic
            if (Amount > 0)
            {
                PaymentDate = DateTime.Now;
                // Additional logic for credit card processing can be added here

                return true;
            }
            return false;
        }
        public override string GetTransactionDetails()
        {
            return $"[Credit Card] Transaction ID: {TransactionId}, Amount: {Amount:C}, Payment Date: {PaymentDate}";
        }

    
    }
}
