using System;
using System.Collections.Generic;
using System.Text;

namespace Demo08
{
    public class PayPalPayment : Payment
	{
        public PayPalPayment()
        {
			Console.WriteLine("paypal class");
		}
        public string Email { get; set; }
        public string PayPalTransactionId { 
			get;
			set 
			{
				string PayPalTransactionId_regexx = @"^[A-Za-z0-9]{10,20}$";
			}
			 
		}
        public override bool ProcessPayment()
		{
			Console.WriteLine("paypal payment process");

			if (Amount > 0&&Email !=null && PayPalTransactionId !=null)
			{
					PaymentDate = DateTime.Now;
					Console.WriteLine("paypal payment success");
				return true;
			}
			//else
			//	Console.WriteLine("cahs on delivery payment failed amount not valid");
			return false;
		}
		public override string GetTransactionDetails()
		{
			if (ProcessPayment()==true)
			{
				return @$"[paypal]
Transaction ID: {TransactionId},
Amount: {Amount:C},
Payment Date: {PaymentDate}";
			}
			return "payment failed";
		}
			
	}
}
