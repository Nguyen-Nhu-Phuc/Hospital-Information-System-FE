using System;
using System.Web;

namespace MediCoreHIS.Web
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Application startup initialization
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            if (ex == null) return;
            System.Diagnostics.Trace.TraceError("MediCoreHIS.Web unhandled error: {0}", ex.GetType().Name);
        }
    }
}
