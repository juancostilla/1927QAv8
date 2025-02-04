using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Data.SqlClient;

public partial class MostCommonRecommendationsTable : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void ddlArticulationOptions_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the reference to the RadDropDownList
        var ddl = (RadDropDownList)sender;
        // Get the GridDataItem (row) that contains the RadDropDownList
        var dataItem = (GridDataItem)ddl.NamingContainer;
        // Get the value of the CreditRecommendation data field
        var creditRecommendation = dataItem["CreditRecommendation"].Text;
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

    protected void rgCreditRecs_OnPreRender(object sender, EventArgs e)
    {
        // if user does not have initiator role, hide the action column in the most common cr table
        if (!CheckUserHasInitiatorRole(Convert.ToInt32(Session["UserID"])))
        {
            rgCreditRecs.MasterTableView.GetColumn("ArticulateActions").Visible = false;
        }
    }

    private bool CheckUserHasInitiatorRole(int userID)
    {
        bool hasInitiatorRole = false;

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = new SqlCommand("CheckUserHasInitiatorRole", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            connection.Open();
            int result = (int)cmd.ExecuteScalar();
            hasInitiatorRole = (result == 1);
        }

        return hasInitiatorRole;
    }
}
