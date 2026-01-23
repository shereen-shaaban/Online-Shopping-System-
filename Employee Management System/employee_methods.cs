using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Management_System
{
    public partial class Employee
    {
		public double CalculateBonus(double percentage)
		{
			if (percentage <= 0) 
			{
				Console.WriteLine("percentage can not be less than or equal to 0");
				return -1; 
			}
			Salary =Salary+Salary*((percentage)/100);
			return Salary;
		}
		public double  GiveSalaryRaise(double amount)
		{
			
				if (amount > 0)
				{
					Salary += amount;
					return Salary;
				}
				Console.WriteLine("amount can't be less than or equal to 0");
				return -1;
			
		}
		public string GetEmployeeInfo()
		{
			return $"EmployeeId:{EmployeeId}, fullname:{FullName},Department:{Department}";
		}
		public string SendEmail(string subject, string body)
		{

			if (string.IsNullOrEmpty(subject))
			{
				Console.WriteLine("subject can not be empty");
			}
			else if(string.IsNullOrEmpty(body))
			{
				Console.WriteLine("body can not be empty");
			}
			return $"subject:{subject}\n{body}";
		}



	}
}
