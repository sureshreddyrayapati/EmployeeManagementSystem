using EMS.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace EMS.WCF
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        [WebInvoke(Method ="POST",RequestFormat =WebMessageFormat.Json, ResponseFormat =WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        bool AddEmployee(Employee employee);
        [OperationContract]
        [WebGet(ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetEmployeeById/{employeeId}")]
        Employee GetEmployeeById(string employeeId);
    }

}
