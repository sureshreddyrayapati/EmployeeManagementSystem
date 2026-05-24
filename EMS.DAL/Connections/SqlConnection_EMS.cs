using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Connections
{
    public class SqlConnection_EMS
    {
        public static SqlConnection GetConnection()
        {
            string conn = ConfigurationManager.ConnectionStrings["EmployeeConnection"].ConnectionString;

            return new SqlConnection(conn);
        }
    }
}
