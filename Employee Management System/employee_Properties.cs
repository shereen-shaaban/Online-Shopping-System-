using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_Management_System
{
    public partial class Employee
	{
		public string EmployeeId, FirstName, LastName,Email,Department;
        public double Salary { get; set; } 
        public string FullName { get=>$"{FirstName} {LastName}"; } 




    }
}
