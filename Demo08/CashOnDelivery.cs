using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Demo08
{
    internal class CashOnDelivery:Payment
    {
        public CashOnDelivery()
        {
			Console.WriteLine("cash class");
        }
        public string DeliveryAddress {get;set;}
        public string ContactNumber { get; set; }
        public override bool ProcessPayment()
		{ 
			Console.WriteLine("cahs on delivery payment ");
			if (Amount > 0)
			{
				if	(DeliveryAddress != null || ContactNumber != null)
				{
					PaymentDate = DateTime.Now;
					Console.WriteLine("cahs on delivery payment success");

					return true;
				}
				return true;
			}
			return false;

		}
		public override string GetTransactionDetails()
		{
			Console.WriteLine("cash on delivery transaction details");
			if (ProcessPayment() == true)
			{
				return @$"[cash] 
delivery address:{DeliveryAddress},
contact number:{ContactNumber}";
			}
			return "payment failed";
		}		
	}
}
