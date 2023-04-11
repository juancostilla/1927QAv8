using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.cpl
{
    public partial class ExhibitList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hfCollegeID.Value = Session["CollegeID"].ToString();
            }
        }

        protected void rgCPLExhibits_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;

            if (e.CommandName == "EditExhibit")
            {
                var url = $"Exhibits.aspx?ID={itemDetail["ID"].Text}";
                //RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 1200, 650));
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", $"window.open('{url}','_blank')", true);
            }
            if (e.CommandName == "ExportToExcel")
            {
                grid.ExportToExcel();
            }
        }
    }
}