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
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Text;
using System.Diagnostics;
using System.Web.Configuration;
using ems_app.Controllers;

public partial class MostCommonRecommendationsTable : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Hides Actions for Non-Credit Colleges
            int collegeId = Convert.ToInt32(Session["CollegeID"]);
            string creditCollegeType = null;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sql = "SELECT CreditCollegeType FROM LookupColleges WHERE CollegeID = @CollegeID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);

                conn.Open();
                var result = cmd.ExecuteScalar();
                creditCollegeType = result != null ? result.ToString() : null;
            }

            bool isNonCredit = creditCollegeType != null &&
                               creditCollegeType.Equals("Non-Credit", StringComparison.OrdinalIgnoreCase);
            
            // Check if user has enhanced access (superuser privileges)
            bool hasEnhancedAccess = HasEnhancedAccess();

            // Hide column in rgCreditRecommendations for non-credit colleges, unless user has superuser privileges
            var creditCol = rgCreditRecommendations.MasterTableView.GetColumn("ArticulateActions");
            if (creditCol != null)
                creditCol.Visible = !isNonCredit || hasEnhancedAccess;

            // Hide column in rgExhibits for non-credit colleges, unless user has superuser privileges
            var exhibitCol = rgExhibits.MasterTableView.GetColumn("ArticulateAction");
            if (exhibitCol != null)
                exhibitCol.Visible = !isNonCredit || hasEnhancedAccess;


            // import existing credit recommendation filters for the mcr table
            if (Session["SelectedCreditRecommendation"] != null && !string.IsNullOrEmpty(Session["SelectedCreditRecommendation"].ToString()))
            {
                List<string> creditRecommendationFilters = Session["SelectedCreditRecommendation"].ToString().Split('|').ToList();
                foreach (string creditRecommendation in creditRecommendationFilters)
                {
                    UpdateAutoCompleteBox(racbSelectedCred, creditRecommendation);
                }
            }
            // import existing exhibit filters for the industry certs table
            if (Session["SelectedExhibit"] != null && !string.IsNullOrEmpty(Session["SelectedExhibit"].ToString()))
            {
                List<string> exhibitFilters = Session["SelectedExhibit"].ToString().Split('|').ToList();
                foreach (string exhibit in exhibitFilters)
                {
                    UpdateAutoCompleteBox(racbSelectedExhibit, exhibit);
                }
            }
            // import existing program goal filters for the program goal table
            //if (Session["SelectedProgramGoal"] != null && !string.IsNullOrEmpty(Session["SelectedProgramGoal"].ToString()))
            //{
            //    List<string> programGoalFilters = Session["SelectedProgramGoal"].ToString().Split('|').ToList();
            //    foreach (string programGoal in programGoalFilters)
            //    {
            //        UpdateAutoCompleteBox(racbProgramGoal, programGoal);
            //    }
            //}
            // import existing transfer destination filters for the transfer destination table
            //if (Session["SelectedTransferDestination"] != null && !string.IsNullOrEmpty(Session["SelectedTransferDestination"].ToString()))
            //{
            //    List<string> transferDestinationFilters = Session["SelectedTransferDestination"].ToString().Split('|').ToList();
            //    foreach (string transferDestination in transferDestinationFilters)
            //    {
            //        UpdateAutoCompleteBox(racbTransferDestination, transferDestination);
            //    }
            //}
            // load mccr filters
            if (Session["FilterByCollegeMCCR"] != null && !string.IsNullOrEmpty(Session["FilterByCollegeMCCR"].ToString()))
            {
                rrblToggleCreditRecommendation.SelectedValue = Session["FilterByCollegeMCCR"].ToString() == "True" ? "1" : "0";
            }
            // load cpl exhibit filters
            if (Session["FilterByCollegeCPLExhibits"] != null && !string.IsNullOrEmpty(Session["FilterByCollegeCPLExhibits"].ToString()))
            {
                rrblToggleMapExhibits.SelectedValue = Session["FilterByCollegeCPLExhibits"].ToString() == "True" ? "1" : "0";
            }
            if (Session["FilterCPLTypeIDCPLExhibits"] != null && !string.IsNullOrEmpty(Session["FilterCPLTypeIDCPLExhibits"].ToString()))
            {
                rddlExhibitCPLTypeList.SelectedValue = Session["FilterCPLTypeIDCPLExhibits"].ToString();
            }
            if (Session["FilterCPLCollaborativeIDCPLExhibits"] != null && !string.IsNullOrEmpty(Session["FilterCPLCollaborativeIDCPLExhibits"].ToString()))
            {
                rddlExhibitCollaborativeList.SelectedValue = Session["FilterCPLCollaborativeIDCPLExhibits"].ToString();
            }
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
        }
    }
private void UpdateAutoCompleteBox(RadAutoCompleteBox racb, string value)
{
    bool alreadyExists = false;
        foreach (AutoCompleteBoxEntry entry in racb.Entries)
        {
            if (entry.Text == value)
            {
                alreadyExists = true;
                break;
            }
        }

        if (!alreadyExists)
        {
            AutoCompleteBoxEntry newEntry = new AutoCompleteBoxEntry();
            newEntry.Text = value;
            newEntry.Value = value;
            racb.Entries.Add(newEntry);
        }
    }
    protected void racbSelectedCred_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
    {
        string creditRecommendationToRemove = e.Entry.Text;
        if (racbSelectedCred.Entries.Count > 0)
        {
            //UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
            AutoCompleteBoxEntry entryToRemove = null;
            foreach (AutoCompleteBoxEntry entry in racbSelectedCred.Entries)
            {
                if (entry.Value == creditRecommendationToRemove)
                {
                    entryToRemove = entry;
                    break;
                }
            }
            if (entryToRemove != null)
            {
                racbSelectedCred.Entries.Remove(entryToRemove);
            }
            List<string> filters = new List<string>();
            foreach (AutoCompleteBoxEntry entry in racbSelectedCred.Entries)
            {
                filters.Add(entry.Value);
            }
            Session["SelectedCreditRecommendation"] = string.Join("|", filters.Distinct().ToList());
        }
        else
        {
            //rgCreditRecs.SelectedIndexes.Clear();
            Session["SelectedCreditRecommendation"] = "";
        }
        //rgStudents.Rebind();
        string script = "window.parent.rebindStudentIntakeGrid();";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
    }
    protected void racbSelectedExhibit_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
    {
        string creditRecommendationToRemove = e.Entry.Text;
        if (racbSelectedExhibit.Entries.Count > 0)
        {
            //UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
            AutoCompleteBoxEntry entryToRemove = null;
            foreach (AutoCompleteBoxEntry entry in racbSelectedExhibit.Entries)
            {
                if (entry.Value == creditRecommendationToRemove)
                {
                    entryToRemove = entry;
                    break;
                }
            }
            if (entryToRemove != null)
            {
                racbSelectedExhibit.Entries.Remove(entryToRemove);
            }
            List<string> filters = new List<string>();
            foreach (AutoCompleteBoxEntry entry in racbSelectedExhibit.Entries)
            {
                filters.Add(entry.Value);
            }
            Session["SelectedExhibit"] = string.Join("|", filters.Distinct().ToList());
        }
        else
        {
            //rgCreditRecs.SelectedIndexes.Clear();
            Session["SelectedExhibit"] = "";
        }
        //rgStudents.Rebind();
        string script = "window.parent.rebindStudentIntakeGrid();";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
    }
    //protected void racbProgramGoal_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
    //{
    //    string programGoalToRemove = e.Entry.Text;
    //    if (racbProgramGoal.Entries.Count > 0)
    //    {
    //        //UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
    //        AutoCompleteBoxEntry entryToRemove = null;
    //        foreach (AutoCompleteBoxEntry entry in racbProgramGoal.Entries)
    //        {
    //            if (entry.Value == programGoalToRemove)
    //            {
    //                entryToRemove = entry;
    //                break;
    //            }
    //        }
    //        if (entryToRemove != null)
    //        {
    //            racbProgramGoal.Entries.Remove(entryToRemove);
    //        }
    //        List<string> filters = new List<string>();
    //        foreach (AutoCompleteBoxEntry entry in racbProgramGoal.Entries)
    //        {
    //            filters.Add(entry.Value);
    //        }
    //        Session["SelectedProgramGoal"] = string.Join("|", filters.Distinct().ToList());
    //    }
    //    else
    //    {
    //        //rgCreditRecs.SelectedIndexes.Clear();
    //        Session["SelectedProgramGoal"] = "";
    //    }
    //    //rgStudents.Rebind();
    //    string script = "window.parent.rebindStudentIntakeGrid();";
    //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
    //}
    //protected void racbSelectedTransferDestination_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
    //{
    //    string transferDestinationToRemove = e.Entry.Text;
    //    if (racbTransferDestination.Entries.Count > 0)
    //    {
    //        //UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
    //        AutoCompleteBoxEntry entryToRemove = null;
    //        foreach (AutoCompleteBoxEntry entry in racbTransferDestination.Entries)
    //        {
    //            if (entry.Value == transferDestinationToRemove)
    //            {
    //                entryToRemove = entry;
    //                break;
    //            }
    //        }
    //        if (entryToRemove != null)
    //        {
    //            racbTransferDestination.Entries.Remove(entryToRemove);
    //        }
    //        List<string> filters = new List<string>();
    //        foreach (AutoCompleteBoxEntry entry in racbTransferDestination.Entries)
    //        {
    //            filters.Add(entry.Value);
    //        }
    //        Session["SelectedTransferDestination"] = string.Join("|", filters.Distinct().ToList());
    //    }
    //    else
    //    {
    //        //rgCreditRecs.SelectedIndexes.Clear();
    //        Session["SelectedTransferDestination"] = "";
    //    }
    //    //rgStudents.Rebind();
    //    string script = "window.parent.rebindStudentIntakeGrid();";
    //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
    //}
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
        Session["SelectedAceID"] = "";
        Session["SelectedAceExhibitID"] = "";
        Session["SelectedCriteriaID"] = "";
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
        // if user does not have initiator role or superuser privileges, hide the action column in the most common cr table
        if (!CheckUserHasInitiatorRole(Convert.ToInt32(Session["UserID"])) && !HasEnhancedAccess())
        {
            rgCreditRecommendations.MasterTableView.GetColumn("ArticulateActions").Visible = false;
        }
        // import existing credit recommendation filters for the mcr table
        if (Session["SelectedCreditRecommendation"] != null && !string.IsNullOrEmpty(Session["SelectedCreditRecommendation"].ToString()))
        {
            List<string> creditRecommendationFilters = Session["SelectedCreditRecommendation"].ToString().Split('|').ToList();

            foreach (GridDataItem item in rgCreditRecommendations.Items)
            {
                string creditRecommendation = item["CreditRecommendation"].Text;
                if (creditRecommendationFilters.Contains(creditRecommendation))
                {
                    item.Selected = true;
                }
                else
                {
                    item.Selected = false;
                }
            }
        }
        // hiding most filter options for cr column
        GridFilterMenu menu = rgCreditRecommendations.FilterMenu;
        int i = 0;
        while (i < menu.Items.Count)
        {
            // keep these specified filters
            if (menu.Items[i].Text == "NoFilter" || menu.Items[i].Text == "Contains" || menu.Items[i].Text == "DoesNotContain")
            {
                i++;
            }
            // hide remaining filters
            else
            {
                menu.Items.RemoveAt(i);
            }
        }
    }
    protected void rgExhibits_PreRender(object sender, EventArgs e)
    {
        // if user does not have initiator role or superuser privileges, hide the action column in the most common cr table
        if (!CheckUserHasInitiatorRole(Convert.ToInt32(Session["UserID"])) && !HasEnhancedAccess())
        {
            rgExhibits.MasterTableView.GetColumn("ArticulateAction").Visible = false;
        }
        // import existing exhibit filters for the industry certs table
        if (Session["SelectedExhibit"] != null && !string.IsNullOrEmpty(Session["SelectedExhibit"].ToString()))
        {
            List<string> exhibitFilters = Session["SelectedExhibit"].ToString().Split('|').ToList();

            foreach (GridDataItem item in rgExhibits.Items)
            {
                string exhibit = item["Title"].Text;
                if (exhibitFilters.Contains(exhibit))
                {
                    item.Selected = true;
                }
                else
                {
                    item.Selected = false;
                }
            }
        }
    }
    //protected void rgProgramGoals_PreRender(object sender, EventArgs e)
    //{
    //    // import existing program goal filters for the program goal table
    //    if (Session["SelectedProgramGoal"] != null && !string.IsNullOrEmpty(Session["SelectedProgramGoal"].ToString()))
    //    {
    //        List<string> programGoalFilters = Session["SelectedProgramGoal"].ToString().Split('|').ToList();
    //        foreach (GridDataItem item in rgProgramGoals.Items)
    //        {
    //            string programGoal = item["GoalDescription"].Text;
    //            if (programGoalFilters.Contains(programGoal))
    //            {
    //                item.Selected = true;
    //            }
    //            else
    //            {
    //                item.Selected = false;
    //            }
    //        }
    //    }
    //}
    //protected void rgTransferDestinations_PreRender(object sender, EventArgs e)
    //{
    //    // import existing transfer destination filters for the transfer destination table
    //    if (Session["SelectedTransferDestination"] != null && !string.IsNullOrEmpty(Session["SelectedTransferDestination"].ToString()))
    //    {
    //        List<string> transferDestinationFilters = Session["SelectedTransferDestination"].ToString().Split('|').ToList();
    //        foreach (GridDataItem item in rgTransferDestinations.Items)
    //        {
    //            string transferDestination = item["TransferDestination"].Text;
    //            if (transferDestinationFilters.Contains(transferDestination))
    //            {
    //                item.Selected = true;
    //            }
    //            else
    //            {
    //                item.Selected = false;
    //            }
    //        }
    //    }
    //}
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
        hasInitiatorRole = (Session["RoleName"].ToString() == "Initiator") && hasInitiatorRole;

        return hasInitiatorRole;
    }
    
    /// <summary>
    /// Consolidated method to determine if user has enhanced access (superuser-level features)
    /// This includes superusers, administrators, and ambassadors
    /// </summary>
    /// <returns>True if user should have enhanced access, false otherwise</returns>
    private bool HasEnhancedAccess()
    {
        // Check for explicit superuser/administrator flags
        bool isSuperUser = (Session["isSuperUser"] != null && Convert.ToBoolean(Session["isSuperUser"])) || 
                          (Session["isAdministrator"] != null && Convert.ToBoolean(Session["isAdministrator"])) ||
                          (Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]));
        
        // Check if user is an ambassador - ambassadors should always have enhanced access
        bool isAmbassador = Session["RoleName"] != null && Session["RoleName"].ToString() == "Ambassador";
        
        // Return true if user is either a superuser or ambassador
        return isSuperUser || isAmbassador;
    }
    protected void Filter_ItemCommand(object sender, GridCommandEventArgs e)
    {
        RadGrid grid = (RadGrid)sender;
        if (e.CommandName == "FilterArticulations")
        {
            var item = e.Item as GridDataItem;
            if (item != null)
            {
                switch (e.CommandArgument.ToString())
                {
                    case "CreditRecommendation":
                        racbSelectedCred.Entries.Clear();
                        // for the case there are no credit recommendations filters in the first place
                        if (Session["SelectedCreditRecommendation"] == null || string.IsNullOrEmpty(Session["SelectedCreditRecommendation"].ToString()))
                        {
                            Session["SelectedCreditRecommendation"] = item["CreditRecommendation"].Text;
                        }
                        // for the case there are existing credit recommendations filters
                        else
                        {
                            // get the current selected credit recommendations
                            List<string> creditRecommendationFilters = Session["SelectedCreditRecommendation"].ToString().Split('|').ToList();
                            // add the new selected credit recommendation to the list when it is not already in the list
                            if (!creditRecommendationFilters.Contains(item["CreditRecommendation"].Text))
                            {
                                creditRecommendationFilters.Add(item["CreditRecommendation"].Text);
                            }
                            Session["SelectedCreditRecommendation"] = string.Join("|", creditRecommendationFilters);
                        }
                        break;
                    case "Exhibit":
                        racbSelectedExhibit.Entries.Clear();
                        // for the case there are no exhibit filters in the first place
                        if (Session["SelectedExhibit"] == null || string.IsNullOrEmpty(Session["SelectedExhibit"].ToString()))
                        {
                            Session["SelectedExhibit"] = item["Title"].Text;
                        }
                        // for the case there are existing exhibit filters
                        else
                        {
                            // get the current selected exhibits
                            List<string> exhibitFilters = Session["SelectedExhibit"].ToString().Split('|').ToList();
                            // add the new selected exhibit to the list when it is not already in the list
                            if (!exhibitFilters.Contains(item["Title"].Text))
                            {
                                exhibitFilters.Add(item["Title"].Text);
                            }
                            Session["SelectedExhibit"] = string.Join("|", exhibitFilters);
                        }
                        break;
                    //case "ProgramGoal":
                    //    racbProgramGoal.Entries.Clear();
                    //    // for the case there are no program goal filters in the first place
                    //    if (Session["SelectedProgramGoal"] == null || string.IsNullOrEmpty(Session["SelectedProgramGoal"].ToString()))
                    //    {
                    //        Session["SelectedProgramGoal"] = item["GoalDescription"].Text;
                    //    }
                    //    // for the case there are existing program goal filters
                    //    else
                    //    {
                    //        // get the current selected program goals
                    //        List<string> programGoalFilters = Session["SelectedProgramGoal"].ToString().Split('|').ToList();
                    //        // add the new selected program goal to the list when it is not already in the list
                    //        if (!programGoalFilters.Contains(item["GoalDescription"].Text))
                    //        {
                    //            programGoalFilters.Add(item["GoalDescription"].Text);
                    //        }
                    //        Session["SelectedProgramGoal"] = string.Join("|", programGoalFilters);
                    //    }
                    //    break;
                    //case "TransferDestination":
                    //    racbProgramGoal.Entries.Clear();
                    //    // for the case there are no transfer destination filters in the first place
                    //    if (Session["SelectedTransferDestination"] == null || string.IsNullOrEmpty(Session["SelectedTransferDestination"].ToString()))
                    //    {
                    //        Session["SelectedTransferDestination"] = item["TransferDestination"].Text;
                    //    }
                    //    // for the case there are existing transfer destination filters
                    //    else
                    //    {
                    //        // get the current selected transfer destinations
                    //        List<string> transferDestinationFilters = Session["SelectedTransferDestination"].ToString().Split('|').ToList();
                    //        // add the new selected transfer destination to the list when it is not already in the list
                    //        if (!transferDestinationFilters.Contains(item["TransferDestination"].Text))
                    //        {
                    //            transferDestinationFilters.Add(item["TransferDestination"].Text);
                    //        }
                    //        Session["SelectedTransferDestination"] = string.Join("|", transferDestinationFilters);
                    //    }
                    //    break;
                    default:
                        break;
                }
                //rgStudents.Rebind();
                string script = "window.parent.rebindStudentIntakeGrid();";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
        }
    }
    protected void rbExhibitArticulate_Click(object sender, EventArgs e)
    {
        var rbExhibitArticulate = (RadButton)sender;
        var dataItem = (GridDataItem)rbExhibitArticulate.NamingContainer;
        var exhibitAceID = dataItem["AceID"].Text;
        var exhibitTitle = dataItem["Title"].Text;
        // Encodes the value to avoid problems with spaces and special characters
        string encodedAceID = HttpUtility.JavaScriptStringEncode(HttpUtility.UrlEncode(exhibitAceID));
        string encodedTitle = HttpUtility.JavaScriptStringEncode(HttpUtility.UrlEncode(exhibitTitle));
        // Redirect url
        var url = $"StudentListOcupationExhibit.aspx?Title={encodedTitle}&AceID={encodedAceID}";
        string secureUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + url);
        string script = $"window.open('{secureUrl}', '_blank');";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", script, true);
    }

    // Function not being used. Not sure why it is still here 1949
    //protected string GetSecureUrl(object titleObj)
    //{
    //    string exhibitTitle = Convert.ToString(titleObj);
    //    string encodedTitle = HttpUtility.JavaScriptStringEncode(HttpUtility.UrlEncode(exhibitTitle));
    //    var url = $"StudentListOcupationExhibit.aspx?Title={encodedTitle}";
    //    return TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + url);
    //}

    protected void rrblToggleCreditRecommendation_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["FilterByCollegeMCCR"] = (rrblToggleCreditRecommendation.SelectedValue == "1").ToString();
        sqlCreditRecommendations.SelectParameters["FilterByCollege"].DefaultValue = Session["FilterByCollegeMCCR"].ToString();
        rgCreditRecommendations.DataBind();
    }

    protected void rrblToggleMapExhibits_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateCPLExhibitFilters();
    }

    protected void rddlExhibitCPLTypeList_SelectedIndexChanged(object sender, DropDownListEventArgs e)
    {
        UpdateCPLExhibitFilters();
    }

    protected void rddlExhibitCollaborativeList_SelectedIndexChanged(object sender, DropDownListEventArgs e)
    {
        UpdateCPLExhibitFilters();
    }

    private void UpdateCPLExhibitFilters()
    {
        // get state of my college or all colleges radio button list
        Session["FilterByCollegeCPLExhibits"] = (rrblToggleMapExhibits.SelectedValue == "1").ToString();
        sqlExhibits.SelectParameters["FilterByCollege"].DefaultValue = Session["FilterByCollegeCPLExhibits"].ToString();
        // get selected value of the exhibit cpl type dropdown list
        int selectedExhibitCPLTypeID;
        if (int.TryParse(rddlExhibitCPLTypeList.SelectedValue, out selectedExhibitCPLTypeID))
        {
            Session["FilterCPLTypeIDCPLExhibits"] = selectedExhibitCPLTypeID.ToString();
        }
        else
        {
            Session["FilterCPLTypeIDCPLExhibits"] = "";
        }
        sqlExhibits.SelectParameters["FilterCPLTypeID"].DefaultValue = Session["FilterCPLTypeIDCPLExhibits"].ToString();
        // get selected value of exhibit collaborative dropdown list
        int selectedExhibitCollaborativeID;
        if (int.TryParse(rddlExhibitCollaborativeList.SelectedValue, out selectedExhibitCollaborativeID))
        {
            Session["FilterCPLCollaborativeIDCPLExhibits"] = selectedExhibitCollaborativeID.ToString();
        }
        else
        {
            Session["FilterCPLCollaborativeIDCPLExhibits"] = "";
        }
        sqlExhibits.SelectParameters["FilterCPLCollaborativeID"].DefaultValue = Session["FilterCPLCollaborativeIDCPLExhibits"].ToString();
        rgExhibits.DataBind();
    }
}
