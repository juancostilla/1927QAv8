using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.popups
{
    public partial class OcupationExhibitsStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Session["SelectedOccupation"] = "";
                string titleFromQuery = Request.QueryString["Title"];

                if (!string.IsNullOrEmpty(titleFromQuery))
                {
                    titleFromQuery = Server.UrlDecode(titleFromQuery);
                    //litTitle.Text = titleFromQuery;
                    sqlVeteranExhibitByTitle.SelectParameters["Title"].DefaultValue = titleFromQuery;
                    sqlVeteranExhibitByTitle.DataBind();
                }
            }
        }

        protected void ddlArticulationOptions_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the reference to the RadDropDownList
            var ddl = (RadDropDownList)sender;
            // Get the GridDataItem (row) that contains the RadDropDownList
            var dataItem = (GridDataItem)ddl.NamingContainer;
            // Get the value of the CreditRecommendation data field
            var creditRecommendation = dataItem["Criteria"].Text;
            Session["SelectedCourse"] = "";
            Session["SelectedCourseText"] = "";
            Session["SelectedCriteria"] = creditRecommendation;
            Session["SelectedCriteriaText"] = creditRecommendation;
            // handle selected action
            switch (ddl.SelectedValue)
            {
                case "Course":
                    // Logic for "Articulate as Course"
                    string script = "window.parent.openCreateCourseCreditRecommendationArticulation();";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    break;
                case "Area":
                    // Logic for "Articulate as Area"
                    string areascript = "window.parent.openCreateAreaCreditRecommendationArticulation();";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", areascript, true);
                    break;
                default:
                    // Default logic or do nothing
                    break;
            }
        }
        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            //loop into the rows in master view
            foreach (GridDataItem item in rgExhibits.MasterTableView.Items)
            {
                item.Expanded = true;  // Expand the rows
            }
        }

        protected void btnCollapseAll_Click(object sender, EventArgs e)
        {
            //loop into the rows in master view
            foreach (GridDataItem item in rgExhibits.MasterTableView.Items)
            {
                item.Expanded = false; // Collapse the row
            }
        }

        protected void btnToggleAll_Click(object sender, EventArgs e)
        {
           
            if (rgExhibits.MasterTableView.Items.Count == 0)
                return;

            // Get the state of the first row (whether it is expanded or not).
            // Let's "invert" that state for all rows.
            bool expandedRow = rgExhibits.MasterTableView.Items[0].Expanded;
            bool newState = !expandedRow;

            // We loop through all the rows and assign the new state
            foreach (GridDataItem item in rgExhibits.MasterTableView.Items)
            {
                item.Expanded = newState;
            }

            // We change the button text according to the new state
            btnToggleAll.Text = newState ? "Collapse All" : "Expand All";
        }

    }
}