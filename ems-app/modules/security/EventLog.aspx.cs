using ems_app.Common.infrastructure;
using ems_app.Controllers;
using ems_app.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Reporting;
using Telerik.Web.UI;

namespace ems_app.modules.security
{
    public partial class EventLog : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                hvFilterByFacultySubject.Value = "0";
                Session["ApplicationID"] = GlobalUtil.ReadSetting("AppID");

                sqlLogs.DataBind();
                rgLogs.DataBind();

                SqlMetrics.DataBind();
                SqlMetrics.DataBind();

                ConfigureAmbassadorView();
                PostHogDashboard.Attributes.Add("src", GetCollegePostHogDashboard(Convert.ToInt32(Session["CollegeID"])));



                // Read tab index from URL if present
                int selectedIndex = 0;
                if (Request.QueryString["tab"] != null && int.TryParse(Request.QueryString["tab"], out int tabIndex))
                {
                    int tabCount = RadTabStrip1.Tabs.Count;
                    // Ensure selectedIndex is within valid range
                    if (tabIndex >= 0 && tabIndex < tabCount)
                        selectedIndex = tabIndex;
                    else
                        selectedIndex = 0; // Default to first tab if out of range

                    RadTabStrip1.SelectedIndex = selectedIndex;
                    RadMultiPage2.SelectedIndex = selectedIndex;

                    // If Tab3 is selected, load its data
                    var selectedTab = RadTabStrip1.Tabs[selectedIndex];
                    if (selectedTab != null && selectedTab.Value == "Tab3")
                    {
                        LoadTab3Data();
                    }
                }
            }

        }


        private Control FindControlRecursive(Control rootControl, string controlID)
        {
            if (rootControl.ID == controlID) return rootControl;

            foreach (Control controlToSearch in rootControl.Controls)
            {
                Control controlToReturn = FindControlRecursive(controlToSearch, controlID);
                if (controlToReturn != null) return controlToReturn;
            }
            return null;
        }


        protected void rgLogs_PreRender(object sender, EventArgs e)
        {
            if (rgLogs.IsExporting)
            {
                foreach (GridFilteringItem item in rgLogs.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        protected void rgMetrics_PreRender(object sender, EventArgs e)
        {
            if (rgMetrics.IsExporting)
            {
                foreach (GridFilteringItem item in rgMetrics.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        protected void RadScriptManager11_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            Logger.LogException_Popup(e.Exception, "An error occurred in StudentList. ", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager11, 1, 0, Convert.ToInt32(Session["UserID"]), null);
        }

        protected void RadTabStrip1_TabClick(object sender, RadTabStripEventArgs e)
        {
            int selectedIndex = RadTabStrip1.SelectedIndex;
            // Redirect to the same page with the selected tab index in the URL
            Response.Redirect(Request.Path + "?tab=" + selectedIndex, true);

            if (e.Tab.Value == "Tab3")
            {
                LoadTab3Data();
									   
																			

														 

																	  

												 
												  
            }
        }

        private void LoadMapSummaryMetrics(int collegeID)
        {
            var summaryMetrics = MAPReportMetrics.GetMAPReportSummaryMetrics(collegeID);

            if (summaryMetrics != null)
            {
                // AVERAGE TIME TO APPLIED CREDITS
                //lblTotalStudentUploadedToMap.Text = summaryMetrics.TotalStudentUploadedToMap.ToString();
                lblAvgAppliedCreditsDays.Text = summaryMetrics.AvgAppliedCreditsDays + " days";

                // ARTICULATION IN PROCESS
                lblTotalApprovedArticulationsSingleCollege.Text = summaryMetrics.TotalApprovedArticulationsSingleCollege.ToString();
                lblTotalDeniedArticulationsSingleCollege.Text = summaryMetrics.TotalDeniedArticulationsSingleCollege.ToString();
                lblTotalPendingArticulationsSingleCollege.Text = summaryMetrics.TotalPendingArticulationsSingleCollege.ToString();
                lblTotalImplementedArticulationsSingleCollege.Text = summaryMetrics.TotalImplementedArticulationsSingleCollege.ToString();
                lblTotalApprovedArticulationsSisterCollege.Text = summaryMetrics.TotalApprovedArticulationsSisterCollege.ToString();
                lblTotalDeniedArticulationsSisterCollege.Text = summaryMetrics.TotalDeniedArticulationsSisterCollege.ToString();
                lblTotalPendingArticulationsSisterCollege.Text = summaryMetrics.TotalPendingArticulationsSisterCollege.ToString();
                lblTotalImplementedArticulationsSisterCollege.Text = summaryMetrics.TotalImplementedArticulationsSisterCollege.ToString();
                lblTotalArticulations.Text = summaryMetrics.TotalArticulations.ToString();

                // STUDENT INTAKE MODULE
                lblTotalStudentsMAPFilterableMilitaryCPL.Text = summaryMetrics.TotalStudentsMAPFilterableMilitaryCPL.ToString();
                lblCollegeWithHighestStudent.Text = summaryMetrics.CollegeWithHighestStudent;
                lblTotalAppliedCredits.Text = summaryMetrics.TotalAppliedCredits.ToString();

                lblTotalStudentUploadedbyManually.Text = summaryMetrics.TotalStudentUploadedbyManually.ToString();
                lblTotalStudentUploadedbyBatch.Text = summaryMetrics.TotalStudentUploadedbyBatch.ToString();
                lblTotalStudentUploadedbyPublic.Text = summaryMetrics.TotalStudentUploadedbyPublic.ToString();

                // EMAIL METRICS
                lblTotalemailsSent.Text = summaryMetrics.TotalemailsSent.ToString();
                lblTotalFailedEmails.Text = summaryMetrics.TotalFailedEmails.ToString();
            }
        }

        private void LoadMapDetailedMetrics(int collegeID)
        {
            var detailedMetrics = MAPReportMetrics.GetMAPReportDetailedMetrics(collegeID);

            if (detailedMetrics != null)
            {
                rptCPLStatusLifecycle.DataSource = detailedMetrics.CPLStatusLifecycles;
                rptCPLStatusLifecycle.DataBind();

                rptStudentsAddedByPeriod.DataSource = detailedMetrics.StudentsAddedByPeriod;
                rptStudentsAddedByPeriod.DataBind();

                rptEmailsSentByUsers.DataSource = detailedMetrics.EmailsSentByUsers;
                rptEmailsSentByUsers.DataBind();
            }
        }

        protected void rcbColleges_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string selectedValue = rcbColleges.SelectedValue;
            if (selectedValue == null) return;

            int.TryParse(selectedValue, out int collegeID);
            LoadMapSummaryMetrics(collegeID);
            LoadMapDetailedMetrics(collegeID);
        }

        private void ConfigureAmbassadorView()
        {
            if (HttpContext.Current.Session["SuperUser"].ToString() == "True") return;

            // Check if the user is an Ambassador and not a SuperUser
            if (HttpContext.Current.Session["SuperUser"].ToString() == "False" && Session["RoleName"].ToString().Equals("Ambassador"))
            {
                // Hide the RadPageView controls
                rpvTab1.Visible = false;
                rpvTab2.Visible = false;

                // Hide the corresponding RadTabs
                RadTabStrip1.Tabs.FindTabByValue("Tab1").Visible = false; // Hides the tab for rpvTab1
                RadTabStrip1.Tabs.FindTabByValue("Tab2").Visible = false; // Hides the tab for rpvTab2

                // Set rpvTab3 as the default active tab
                RadTabStrip1.SelectedIndex = 2; // Selects the third tab (index 2)
                RadMultiPage2.SelectedIndex = 2; // Selects the third RadPageView (index 2)

                // Hide the "Select College" div
                divSelectCollege.Visible = false;

                // Simulate the logic of the RadTabStrip1_TabClick event for Tab3
                if (Session["CollegeID"] != null)
                {
                    LoadTab3Data();
										   
																				

													 
													  
                }
            }
            else
            {
                Response.Redirect("~/modules/dashboard/Default.aspx");
            }
        }

        private void LoadTab3Data()
        {
            // Ensure CollegeID is available
            if (Session["CollegeID"] == null) return;            

            rcbColleges.DataBind();

            string collegeIdValue = Session["CollegeID"].ToString();

            // Check if the value exists in the combo box items before selecting
            var item = rcbColleges.Items.FindItemByValue(collegeIdValue);

            if (item != null)
            {
                rcbColleges.SelectedValue = collegeIdValue;
            }

            int collegeID = Convert.ToInt32(collegeIdValue);
            LoadMapSummaryMetrics(collegeID);
            LoadMapDetailedMetrics(collegeID);
        }

        public static string GetCollegePostHogDashboard(int collegeID)
        {
            string dashboard = "";
            string sql = "SELECT ISNULL(PostHogDashboard,'') PostHogDashboard FROM CollegeUIConfig WHERE CollegeID = @CollegeId";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CollegeId", collegeID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dashboard += reader["PostHogDashboard"].ToString();
                        }
                    }
                }
            }
            return dashboard;
        }

    }
}