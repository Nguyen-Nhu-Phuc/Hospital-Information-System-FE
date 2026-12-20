using System;
using System.Web.UI;
using MediCoreHIS.Web.Services.Authentication;

namespace MediCoreHIS.Web
{
    public partial class RootDefault : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(SessionAuthStore.IsAuthenticated
                ? "~/Pages/Dashboard/Default.aspx"
                : "~/Pages/Authentication/Login.aspx", true);
        }
    }
}
