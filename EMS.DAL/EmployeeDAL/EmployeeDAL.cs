using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMS.DAL.Connections;
using EMS.Models.Entites;

namespace EMS.DAL.EmployeeDAL
{
    public class EmployeeDAL
    {
        public bool InsertEmployee(Employee employee)
        {
            using(SqlConnection conn= SqlConnection_EMS.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("[dbo].[InsertingEmployee]",conn);
                cmd.CommandType=CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
                cmd.Parameters.AddWithValue("@LastName", employee.LastName);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@Gender", employee.Gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
                cmd.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                cmd.Parameters.AddWithValue("@RoleId",employee.RoleId);
               
                conn.Open();

                int rowsAffected=cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public Employee GetEmployeeById(int employeeId)
        {
            Employee employee = null;
            using (SqlConnection conn = SqlConnection_EMS.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT EmployeeId,
                           FirstName,
                           LastName,
                           Email,
                           PhoneNumber,
                           Salary,
                           Gender,
                           DateOfBirth,
                           DepartmentId,
                           RoleId
                    FROM Employees
                    WHERE EmployeeId = @EmployeeId", conn);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                conn.Open();
                //employee=new Employee();
                SqlDataReader read = cmd.ExecuteReader();
                if (read.Read())
                {
                    employee = new Employee();
                    employee.EmployeeId = Convert.ToInt32(read["EmployeeId"]);
                    employee.FirstName=read["FirstName"].ToString();
                    employee.LastName= read["LastName"].ToString();
                    employee.Email = read["Email"].ToString();
                    employee.PhoneNumber = read["PhoneNumber"].ToString();
                    employee.Salary = Convert.ToDecimal(read["Salary"]);
                    employee.Gender = read["Gender"].ToString();
                    employee.DateOfBirth = read["DateOfBirth"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(read["DateOfBirth"]);
                    employee.DepartmentId = read["DepartmentId"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(read["DepartmentId"]);
                    employee.RoleId = read["RoleId"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(read["RoleId"]);

                }
            }
            return employee;
        }
    }
}
