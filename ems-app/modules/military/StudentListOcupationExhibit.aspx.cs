using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.military
{
    public partial class StudentListOcupationExhibit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string titleFromQuery = Request.QueryString["Title"];
                string AceIDFromQuery = Request.QueryString["AceID"];

                if (!string.IsNullOrEmpty(titleFromQuery))
                {
                    sqlVeteranExhibitByTitleAndAceID.SelectParameters["Title"].DefaultValue = titleFromQuery;
                    sqlVeteranExhibitByTitleAndAceID.SelectParameters["AceID"].DefaultValue = AceIDFromQuery;
                    sqlVeteranExhibitByTitleAndAceID.DataBind();
                }
                ExpandItem(true);
                ViewState["IsExpanded"] = true; // save status in ViewState
                btnToggleAll.Text = "Collapse All";

            }
            
        }
        protected void rgExhibits_PreRender(object sender, EventArgs e)
        {
            bool isExpanded = ViewState["IsExpanded"] != null && (bool)ViewState["IsExpanded"];
            ExpandItem(isExpanded);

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

            // Traverse up the hierarchy to find the GridNestedViewItem
            var nestedViewItem = dataItem.NamingContainer as GridNestedViewItem;
            if (nestedViewItem == null)
            {
                var parent = dataItem.NamingContainer;
                while (parent != null && !(parent is GridNestedViewItem))
                {
                    parent = parent.NamingContainer;
                }
                nestedViewItem = parent as GridNestedViewItem;
            }

            if (nestedViewItem != null)
            {
                // Get the parent GridDataItem (row of the main grid)
                var parentDataItem = (GridDataItem)nestedViewItem.ParentItem;
                // Get the value of the AceID data field from the parent row
                var aceID = parentDataItem["AceID"].Text;

                Session["SelectedAceID"] = aceID;
            }

            Session["SelectedAceExhibitID"] = dataItem["ExhibitID"].Text;
            Session["SelectedCriteriaID"] = dataItem["CriteriaID"].Text;

            // handle selected action
            switch (ddl.SelectedValue)
            {
                case "Course":
                    // Logic for "Articulate as Course"
                    string script = "openCreateCourseCreditRecommendationArticulation();";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    break;
                case "Area":
                    // Logic for "Articulate as Area"
                    string areascript = "openCreateAreaCreditRecommendationArticulation();";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", areascript, true);
                    break;
                default:
                    // Default logic or do nothing
                    break;
            }
        }
        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            ExpandItem(true);
            ViewState["IsExpanded"] = true; // save status in ViewState
            btnToggleAll.Text = "Collapse All";
        }
        protected void btnCollapseAll_Click(object sender, EventArgs e)
        {
            ExpandItem(false);
            ViewState["IsExpanded"] = false;
            btnToggleAll.Text = "Expand All";
        }

        private void ExpandItem(bool expand)
        {
            foreach (GridDataItem item in rgExhibits.MasterTableView.Items)
            {
                item.Expanded = expand;
            }
        }

        protected void btnToggleAll_Click(object sender, EventArgs e)
        {

            if (rgExhibits.MasterTableView.Items.Count == 0)
                return;

            bool isExpanded = ViewState["IsExpanded"] != null && (bool)ViewState["IsExpanded"];
            bool newState = !isExpanded; // Invert state

            ExpandItem(newState);
            ViewState["IsExpanded"] = newState;
            btnToggleAll.Text = newState ? "Collapse All" : "Expand All";
        }
    }
}