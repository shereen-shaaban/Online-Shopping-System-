using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Management_System
{
    public partial class Employee
    {
		public bool ValidateEmail()
		{
			if (!string.IsNullOrEmpty(Email)) 
			{
				if (Email.Contains("@"))
					return true;
				return false;
			}
			return false;

		}
		public bool ValidateSalary()
		{
			if (Salary >= 0)
				return true;
			return false;
		}
		public bool IsValidEmployee(Employee emp)
		{
			//if (emp == null&& (string.IsNullOrEmpty(emp.EmployeeId)) && (string.IsNullOrEmpty(emp.Department)) &&(string.IsNullOrEmpty(emp.FullName)) && ValidateEmail() == false && ValidateSalary() == false)
			//{
			//	Console.WriteLine(" invalid  ");
			//	return false;
			//}
			if (emp == null)
			{
				Console.WriteLine("employee can't be null"); return false;
			}
			if (string.IsNullOrEmpty(emp.EmployeeId))
			{
				Console.WriteLine("employee id  is mising"); return false;
			}
			if (string.IsNullOrEmpty(emp.Department))
			{
				Console.WriteLine("department is missing"); return false;
			}
			if (string.IsNullOrEmpty(emp.FullName))
			{
				Console.WriteLine("fullname is missing"); return false;
			}
			if(ValidateEmail()==false)
			{
				Console.WriteLine("invalid email"); return false;
			}
			if (ValidateSalary() == false)
			{
				Console.WriteLine("invalid salary"); return false;
			}
			return true;
		}

	}
}
