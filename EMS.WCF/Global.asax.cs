using System;
using System.Web;

namespace EMS.WCF
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", "*");

            HttpContext.Current.Response.AddHeader(
                "Access-Control-Allow-Headers",
                "Content-Type, Accept, Authorization"
            );

            HttpContext.Current.Response.AddHeader(
                "Access-Control-Allow-Methods",
                "GET, POST, PUT, DELETE, OPTIONS"
            );

            if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
            {
                HttpContext.Current.Response.StatusCode = 200;

                HttpContext.Current.Response.End();
            }
        }
    }
}