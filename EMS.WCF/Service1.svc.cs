using EMS.Models.Entites;
using EMS.BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace EMS.WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        public bool AddEmployee(Employee employee)
        {
            try
            {
                EmployeeService employeeService = new EmployeeService();
                return employeeService.AddEmployee(employee);
            }
            catch (Exception) 
            {
                throw;
            }
        }
        public Employee GetEmployeeById(string employeeId)
        {
            try
            {
                int id;
                if (!int.TryParse(employeeId, out id))
                {
                    throw new WebFaultException<string>("Invalid employee id.", System.Net.HttpStatusCode.BadRequest);
                }

                EmployeeService service = new EmployeeService();
                return service.GetEmployeeById(id);
            }
            catch (WebFaultException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
    }
}
