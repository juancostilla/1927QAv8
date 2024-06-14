using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.modules.popups
{
    public partial class InternalErrorMessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMessage.InnerText = Request.QueryString["message"].ToString();
            lblSupport.InnerText = Request.QueryString["support"].ToString();
            Server.ClearError();
        }
    }
}