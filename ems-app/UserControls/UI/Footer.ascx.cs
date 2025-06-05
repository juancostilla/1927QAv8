using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls.UI
{
    public partial class Footer : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblAppName.Text = GlobalUtil.ReadSetting("AppName");
                if (HttpContext.Current.Session["SuperUser"].ToString() == "False")
                {
                    dvEventLog.Visible = false;
                    dvTOSLog.Visible = false;
                }
                
                if (HttpContext.Current.Session["SuperUser"].ToString() == "False")
                {
                    if(!Session["RoleName"].ToString().Equals("Ambassador"))
                    {
                        dvEventLog.Visible = false;
                        dvTOSLog.Visible = false;
                    }
                    else
                    {
                        dvEventLog.Visible = true;
                        dvTOSLog.Visible = false;
                    }
                }
                
                if (HttpContext.Current.Session["SuperUser"].ToString() == "False")
                {
                    if(!Session["RoleName"].ToString().Equals("Ambassador"))
                    {
                        dvEventLog.Visible = false;
                    }
                    else
                    {
                        dvEventLog.Visible = true;
                    }
                }
            }
        }
    }
}