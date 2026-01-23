using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Employee_Management_System
{
    public class EmployeeManager
    {
		public List<Employee> EmployeeList = new List<Employee>();
		public void HireEmployee()
		{
			EmployeeList.Add(new Employee());// we call ctor to enter id ,fname,lname,dept,email
			Console.WriteLine("employee added successfully");
		}
		public void FireEmployee(string id)
		{
			bool isfound= false;
			for (int i=0;i<EmployeeList.Count;i++)
			{
				Employee emp =EmployeeList[i];
				if (emp.EmployeeId == id) 
				{
					EmployeeList.RemoveAt(i);
					Console.WriteLine($"employee with id {id} is fired successfully");
					isfound = true;
					break; //will exit the loop if found
				}
			}
			if (isfound)
			{
				Console.WriteLine("no employee with that id");
			}
		}
		public List<Employee> ListAllEmployees()
		{
			if (EmployeeList .Count==0)
			{
				EmployeeList.Add(new Employee());
				return EmployeeList;
			}
			return EmployeeList;
		}
		public List<Employee> GetDepartmentEmployees(string department)
		{
			List<Employee> deptemployees = new List<Employee>();
			for (int i = 0;i <EmployeeList.Count;i++)
			{
				Employee emp = EmployeeList[i];
				if (emp.Department == department)
					deptemployees.Add(emp);
			}
			return deptemployees ;
		}
		public double CalculateTotalSalaries()
		{
			double total = 0;
			for (int i = 0; i < EmployeeList.Count; i++)
			{
				Employee emp = EmployeeList[i];
				total += emp.Salary;
			}
			return total;
			}

	}
}
