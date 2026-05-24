using EMS.DAL;
using EMS.DAL.EmployeeDAL;
using EMS.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EMS.BAL
{
    public class EmployeeService
    {
        private readonly EmployeeDAL _employeeDAL;

        public EmployeeService()
        {
            _employeeDAL = new EmployeeDAL();
        }
        public bool AddEmployee(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                throw new Exception("First Name is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                throw new Exception("Email is required.");
            }

            if (employee.Salary <= 0)
            {
                throw new Exception("Salary must be greater than zero.");
            }

            return _employeeDAL.InsertEmployee(employee);
        }

        public Employee GetEmployeeById(int employeeId)
        {
            return _employeeDAL.GetEmployeeById(employeeId);
        }
    }
}
