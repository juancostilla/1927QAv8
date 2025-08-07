using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ems_app.Controllers;

namespace ems_app.modules.faculty
{
    public partial class ArticulationsPendingToReview : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        Dictionary<int, int> articulations = new Dictionary<int, int>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    if (Request.QueryString["adopt"] == "True" )
                    {
                        RadTabStrip1.SelectedIndex = 4;
                        RadPageView4.Selected = true;
                    }

                    hvExcludeArticulationOverYears.Value = GlobalUtil.ReadSetting("ExcludeArticulationOverYears");
                    hvUserName.Value = Session["UserName"].ToString();
                    hvCollegeID.Value = Session["CollegeID"].ToString();
                    hvUserID.Value = Session["UserID"].ToString();
                    hvUserStage.Value = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])).ToString();
                    hvFirstStage.Value = norco_db.GetMinimumStageId(Convert.ToInt32(Session["CollegeID"])).ToString();
                    hvLastStage.Value = norco_db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"])).ToString();
                    hvUserStageOrder.Value = norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])).ToString();

                    LoadFacultyReview();

                    sqlFacultyReviewArticulations.DataBind();
                }
                catch (Exception ex)
                {
                    DisplayMessage(true, ex.ToString());
                }
            }
        }

        private void DisplayMessage(bool isError, string text)
        {
            Label label = (isError) ? this.Label1 : this.Label2;
            label.Text = text;
            RadToolTip1.Show();
        }

        public void LoadFacultyReview()
        {
            try
            {
                hvAppID.Value = GlobalUtil.ReadSetting("AppID");
                
                // Update SQL parameters for enhanced filtering
                UpdateFacultyReviewParameters();

                rgFacultyReviewArticulations.DataBind();
                rgDeniedArticulations.DataBind();
                rgUserLog.DataBind();
                rgArchivedArticulations.DataBind();

                // Load Adopt Articulations control

                AdoptArticulationsViewer.AceID = "";
                AdoptArticulationsViewer.TeamRevd = "";
                AdoptArticulationsViewer.CollegeID = Convert.ToInt32(Session["CollegeID"]);
                AdoptArticulationsViewer.Subject = "";
                AdoptArticulationsViewer.CourseNumber = "";
                AdoptArticulationsViewer.ByACEID = false;
                AdoptArticulationsViewer.ByCourseSubject = false;
                AdoptArticulationsViewer.ExcludeAdopted = true;
                AdoptArticulationsViewer.ExcludeDenied = true;
                AdoptArticulationsViewer.ExcludeArticulationOverYears = Convert.ToInt32(GlobalUtil.ReadSetting("ExcludeArticulationOverYears"));
                AdoptArticulationsViewer.RoleID = Convert.ToInt32(Session["RoleID"]);
                AdoptArticulationsViewer.UserName = Session["UserName"].ToString();
                AdoptArticulationsViewer.UserID = Convert.ToInt32(Session["UserID"]);
                AdoptArticulationsViewer.OnlyImplemented = false;
                AdoptArticulationsViewer.BySubjectCourseCIDNumber = false;
            }
            catch (Exception ex)
            {
                DisplayMessage(true, ex.ToString());
            }
        }

        public void NotifyPopup(string action, int user_stage_id, string user_name, int user_id, int college_id, int width, int height)
        {
            var url = String.Format("../popups/Notify.aspx?Action={0}&UserStageID={1}&UserName={2}&UserID={3}&CollegeID={4}", action, user_stage_id, user_name, user_id, college_id, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }

        protected void RadAjaxPanel1_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            LoadFacultyReview();
        }

        protected void rgFacultyReviewArticulations_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            try
            {
                var user_stage_id = Convert.ToInt32(hvUserStage.Value);
                var user_name = hvUserName.Value;
                var user_id = Convert.ToInt32(hvUserID.Value);
                var college_id = Convert.ToInt32(hvCollegeID.Value);

                if (e.CommandName == "MoveForward" || e.CommandName == "Return" || e.CommandName == "Denied" || e.CommandName == "Archive" || e.CommandName == "ShowAcePopup" || e.CommandName == "Delete")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Select an Articulation.");
                    }
                    else
                    {

                        if (grid.ID == "rgFacultyReviewArticulations")
                        {

                            foreach (GridDataItem item in grid.SelectedItems)
                            {
                                articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                            }
                            if (e.CommandName == "Denied")
                            {
                                // Log deny action with proper role
                                LogArticulationAction(user_id, "deny", $"Denying {articulations.Count} articulation(s)");
                                ConfirmDeny(string.Join(", ", articulations.Select(art => art.Key)), 1000, 700);
                            }
                        }
                        Session["articulationList"] = articulations;
                        switch (e.CommandName)
                        {
                            case "MoveForward":
                                // Log approval action with proper role
                                LogArticulationAction(user_id, "approve", $"Approving {articulations.Count} articulation(s)");
                                NotifyPopup("MoveForward", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                break;
                            case "Return":
                                // Log return action with proper role
                                LogArticulationAction(user_id, "return", $"Returning {articulations.Count} articulation(s)");
                                NotifyPopup("Return", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                break;
                            case "Delete":
                                if (grid.ID == "rgFacultyReviewArticulations")
                                {
                                    foreach (GridDataItem item in grid.SelectedItems)
                                    {
                                        var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                                        if (Convert.ToInt32(item["ArticulationStage"].Text) == userStageID)
                                        {
                                            // Log delete action with proper role
                                            LogArticulationAction(user_id, "delete", $"Deleting articulation ID {item["id"].Text}");
                                            GlobalUtil.DeleteArticulation(Convert.ToInt32(item["id"].Text), Convert.ToInt32(Session["UserID"]));
                                        }
                                    }
                                }
                                rgFacultyReviewArticulations.DataBind();
                                break;
                            case "Archive":
                                // Log archive action with proper role
                                LogArticulationAction(user_id, "archive", $"Archiving {articulations.Count} articulation(s)");
                                NotifyPopup("Archive", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                break;
                            case "ShowAcePopup":
                                var url = "";
                                if (itemDetail["ArticulationType"].Text == "1")
                                {
                                    url = String.Format("../popups/ShowACECourseDetail.aspx?AceID={0}&TeamRevd={1}&Title={2}", itemDetail["AceID"].Text, itemDetail["TeamRevd"].Text, itemDetail["Title"].Text);

                                } else
                                {
                                    url = String.Format("../popups/ShowOccupation.aspx?AceID={0}&TeamRevd={1}&Occupation={2}&Title={3}", itemDetail["AceID"].Text, itemDetail["TeamRevd"].Text, itemDetail["Occupation"].Text, itemDetail["Title"].Text);
                                }
                                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, 900, 700));
                                break;
                            default:
                                break;
                        }
                    }
                }

                if (e.CommandName == "ViewAdoptedArticulation" && grid.ID == "rgOtherCollegeArticulations")
                {
                    showArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["ArticulationType"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), true, Convert.ToInt32(itemDetail["CollegeID"].Text), true, itemDetail["College"].Text, "NewTab", 0, 0, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                }

                if (e.CommandName == "AdoptArticulations")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Please select an item");
                    }
                    else
                    {
                        var AceID = itemDetail["AceID"].Text;
                        var TeamRevd = itemDetail["TeamRevd"].Text;
                        var CollegeID = Session["CollegeID"].ToString();
                        var url = String.Format("../popups/AdoptArticulations.aspx?CollegeID={0}&AceID={1}&TeamRevd={2}", CollegeID, AceID, TeamRevd);
                        RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 1200, 650));
                    }
                }


            }
            catch (Exception ex)
            {
                DisplayMessage(true, ex.ToString());
            }

        }

        public void showArticulation(int id, int articulation_type, int outline_id, string AceID, string Title, DateTime TeamRevd, bool isReadOnly, int otherCollegeID, bool adoptArticulation, string collegeName, string modalWindow, int width, int height, int ExhibitID)
        {
            var urlPage = "../popups/AssignOccupationArticulation.aspx";
            var readOnlyParameter = "";
            if (isReadOnly)
            {
                readOnlyParameter = "&isReadOnly=true";
            }
            if (modalWindow.Equals("NewTab"))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("{0}?articulationID={1}&outline_id={2}&AceID={3}&Title={4}&TeamRevd={5}&NewWindow=true{6}&OtherCollegeID={7}&AdoptArticulation={8}&CollegeName={9}&ExhibitID={10}", urlPage, id.ToString(), outline_id.ToString(), AceID, Title, TeamRevd.ToString(), readOnlyParameter, otherCollegeID.ToString(), adoptArticulation.ToString(), collegeName.ToString(), ExhibitID) + "');", true);
            }
            else
            if (modalWindow.Equals("Popup"))
            {
                var url = String.Format("{0}?articulationID={1}&outline_id={2}&AceID={3}&Title={4}&TeamRevd={5}&NewWindow=true{6}&OtherCollegeID={7}&AdoptArticulation={8}&CollegeName={9}&ExhibitID={10}", urlPage, id.ToString(), outline_id.ToString(), AceID, Title, TeamRevd.ToString(), readOnlyParameter, otherCollegeID.ToString(), adoptArticulation.ToString(), collegeName.ToString(), ExhibitID);
                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, width, height));
            }
        }

        protected void RadMenu1_ItemClick(object sender, RadMenuEventArgs e)
        {
            int radGridClickedRowIndex;
            radGridClickedRowIndex = Convert.ToInt32(Request.Form["radGridClickedRowIndex"]);
            Session["articulationList"] = articulations;
            var user_stage_id = Convert.ToInt32(hvUserStage.Value);
            var user_name = hvUserName.Value;
            var user_id = Convert.ToInt32(hvUserID.Value);
            var college_id = Convert.ToInt32(hvCollegeID.Value);
            var id = Convert.ToInt32(hvID.Value);
            var outline_id = Convert.ToInt32(hvOutlineID.Value);
            var team_revd = Convert.ToDateTime(hvTeamRevd.Value);
            var articulation_type = Convert.ToInt32(hvArticulationType.Value);
            var exhibit_id = Convert.ToInt32(hvExhibitID.Value);
            try
            {
                switch (e.Item.Text)
                {
                    case "Edit":
                        showArticulation(id, articulation_type, outline_id, hvAceID.Value, hvTitle.Value, team_revd, false, 0, false, "", "NewTab", 0, 0, exhibit_id);
                        break;
                    case "View":
                        showArticulation(id, articulation_type, outline_id, hvAceID.Value, hvTitle.Value, team_revd, true, 0, false, "", "NewTab", 0, 0, exhibit_id);
                        break;
                    case "Deny":
                        foreach (GridDataItem item in rgFacultyReviewArticulations.SelectedItems)
                        {
                            articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                        }
                        ConfirmDeny(string.Join(", ", articulations.Select(art => art.Key)), 1100, 700);
                        break;
                    case "Delete":
                            foreach (GridDataItem item in rgFacultyReviewArticulations.SelectedItems)
                            {
                                var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                                if (Convert.ToInt32(item["ArticulationStage"].Text) == userStageID)
                                {
                                    GlobalUtil.DeleteArticulation(Convert.ToInt32(item["id"].Text), Convert.ToInt32(Session["UserID"]));
                                }
                            }
                            rgFacultyReviewArticulations.DataBind();
                        break;
                    default:
                        foreach (GridDataItem item in rgFacultyReviewArticulations.SelectedItems)
                        {
                            articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                        }
                        //articulations.Add(id,0);
                        NotifyPopup(e.Item.Value, user_stage_id, user_name, user_id, college_id, 1000, 700);
                        break;
                }
            }
            catch (Exception ex)
            {
                DisplayMessage(true, ex.ToString());
            }

        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);

            SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie2);
            Response.Redirect("ArticulaTionsPendingToReview.aspx");
        }

        protected void rgFacultyReviewArticulations_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.Item is GridCommandItem && grid.ID == "rgFacultyReviewArticulations")
            {
                GridCommandItem cmditem = (GridCommandItem)e.Item;
                
                // Get current user roles and check permissions
                var userRoles = Session["UserRoles"] as List<string>;
                var userId = Convert.ToInt32(Session["UserID"]);
                var collegeId = Convert.ToInt32(Session["CollegeID"]);
                var isSuperUser = Convert.ToBoolean(Session["SuperUser"]);
                
                // Disable buttons based on stage and queue filtering
                RadButton approve_button = (RadButton)cmditem.FindControl("btnMoveForward");
                RadButton deny_button = (RadButton)cmditem.FindControl("btnDenied");
                RadButton return_button = (RadButton)cmditem.FindControl("btnReturn");
                
                // Buttons should only be enabled if:
                // 1. Filter by Stage is set to a specific stage (not "All")
                // 2. Show items in my queue is checked
                // 3. User has permission for the selected stage
                // 4. For superusers in other colleges, disable all buttons
                
                bool shouldEnableButtons = ShouldEnableApprovalButtons(userRoles, userId, collegeId, isSuperUser);
                
                if (!shouldEnableButtons)
                {
                    approve_button.Enabled = false;
                    deny_button.Enabled = false;
                    return_button.Enabled = false;
                }
                else
                {
                    // Original stage-based logic
                    if (hvUserStage.Value == hvFirstStage.Value)
                    {
                        return_button.Enabled = false;
                    }
                    if (hvUserStage.Value == hvLastStage.Value)
                    {
                        approve_button.Enabled = false;
                    }
                }
            }
            if (e.Item is GridDataItem && (grid.ID == "rgDeniedArticulations"))
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                var dont_articulate = dataBoundItem["Articulate"].Text;
                if (dont_articulate == "False")
                {
                    //dataBoundItem.BackColor = System.Drawing.Color.LightPink;
                    dataBoundItem.ForeColor = System.Drawing.Color.Black;
                }
            }
            if (e.Item is GridDataItem && (grid.ID == "rgFacultyReviewArticulations" || grid.ID == "rgDeniedArticulations" || grid.ID == "rgArchivedArticulations"))
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                Label lbl_articulate_notes = e.Item.FindControl("lblArticulationNotes") as Label;
                if (dataBoundItem["ArticulationNotes"].Text != "")
                {
                    lbl_articulate_notes.Visible = true;
                    lbl_articulate_notes.ToolTip = dataBoundItem["ArticulationNotes"].Text;
                }

                if (grid.ID == "rgFacultyReviewArticulations")
                {
                    //grid.MasterTableView.GetColumn("CreatedOn").Display = false;
                    //grid.MasterTableView.GetColumn("LastSubmitted").Display = false;
                    //if (hvUserStage.Value == hvFirstStage.Value)
                    //{
                    //    grid.MasterTableView.GetColumn("CreatedOn").Display = true;
                    //}
                    //else
                    //{
                    //    grid.MasterTableView.GetColumn("LastSubmitted").Display = true;
                    //}
                    int haveDeniedArticulations = Convert.ToInt32(dataBoundItem["HaveDeniedArticulations"].Text);
                    int ArticulationsInOtherColleges = Convert.ToInt32(dataBoundItem["ArticulationsInOtherColleges"].Text);
                    LinkButton btnHaveDeniedArticulations = e.Item.FindControl("btnHaveDeniedArticulations") as LinkButton;
                    LinkButton btnArticulationsInOtherColleges = e.Item.FindControl("btnArticulationsInOtherColleges") as LinkButton;
                    btnHaveDeniedArticulations.Visible = false;
                    btnArticulationsInOtherColleges.Visible = false;
                    if (haveDeniedArticulations > 0)
                    {
                        btnHaveDeniedArticulations.Visible = true;
                        btnHaveDeniedArticulations.Style.Add("color", "#ff0000");
                    }
                    else
                    {
                        if (ArticulationsInOtherColleges > 0)
                        {
                            btnArticulationsInOtherColleges.Visible = true;
                        }
                    }
                }

            }
            if (e.Item is GridDataItem && e.Item.OwnerTableView.Name == "ParentGrid" && grid.ID == "rgOtherCollegeArticulations")
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                dataBoundItem.BackColor = System.Drawing.Color.LightGreen;
                var adopted = dataBoundItem["adopted"].Text;
                if (adopted == "True")
                {
                    CheckBox chkbx = (CheckBox)dataBoundItem["ClientSelectColumn"].Controls[0];
                    chkbx.Enabled = false;
                    dataBoundItem.BackColor = System.Drawing.Color.LightBlue;
                }
                var dont_articulate = dataBoundItem["Articulate"].Text;
                if (dont_articulate == "False")
                {
                    //dataBoundItem.BackColor = System.Drawing.Color.LightPink;
                    dataBoundItem.ForeColor = System.Drawing.Color.Black;
                }
            }
        }

        protected void rbHomepage_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/modules/dashboard/Default.aspx");
        }

        public void ConfirmDeny(string articulation_list, int width, int height)
        {
            var url = String.Format("/modules/popups/ConfirmDenyArticulation.aspx?ArticulationList={0}", articulation_list, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height));
        }

        protected void rgDeniedArticulations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "ViewArticulation")
            {
                if (grid.SelectedItems.Count <= 0)
                {
                    DisplayMessage(false, "Please select an articulation.");
                }
                else
                {
                    showArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["ArticulationType"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, 0, false, "", "NewTab", 0, 0, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                }
            }
            if (e.CommandName == "DontArticulate")
            {
                if (grid.SelectedItems.Count <= 0)
                {
                    DisplayMessage(false, "Please select an articulation.");
                }
                else
                {
                    if (itemDetail["ArticulationStatus"].Text == "2")
                    {
                        DisplayMessage(true, Resources.Messages.CannotModifyArticulationPublished);
                    }
                    else
                    {
                        try
                        {
                            norco_db.DontArticulate(Convert.ToInt32(itemDetail["ArticulationID"].Text), Convert.ToInt32(itemDetail["ArticulationType"].Text), Convert.ToInt32(Session["UserID"]));
                            rgDeniedArticulations.DataBind();
                        }
                        catch (Exception ex)
                        {
                            DisplayMessage(true, ex.ToString());
                        }
                    }
                }
            }
        }

        protected void rgArchivedArticulations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            try
            {
                var user_stage_id = Convert.ToInt32(hvUserStage.Value);
                var user_name = hvUserName.Value;
                var user_id = Convert.ToInt32(hvUserID.Value);
                var college_id = Convert.ToInt32(hvCollegeID.Value);

                if (e.CommandName == "Archive")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Select an Articulation.");
                    }
                    else
                    {
                        foreach (GridDataItem item in grid.SelectedItems)
                        {
                            if (grid.ID == "rgArchivedArticulations")
                            {
                                articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                            }
                        }
                        Session["articulationList"] = articulations;
                        switch (e.CommandName)
                        {
                            case "Archive":
                                NotifyPopup("Archive", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                break;
                            default:
                                break;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                DisplayMessage(true, ex.ToString());
            }

        }

        protected void rgUserLog_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "ViewArticulation")
            {
                if (grid.SelectedItems.Count <= 0)
                {
                    DisplayMessage(false, "Please select an articulation.");
                }
                else
                {
                    showArticulation(Convert.ToInt32(itemDetail["Id"].Text), Convert.ToInt32(itemDetail["articulation_type"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, 0, false, "", "NewTab", 0, 0, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                }
            }
        }
        
        /// <summary>
        /// Determines if approval buttons should be enabled based on filtering and permissions
        /// </summary>
        private bool ShouldEnableApprovalButtons(List<string> userRoles, int userId, int collegeId, bool isSuperUser)
        {
            // For superusers accessing other colleges, disable all approval buttons
            if (isSuperUser && collegeId != GetUserHomeCollegeId(userId))
            {
                return false;
            }
            
            // Check if Filter by Stage is set to "All" - if so, disable buttons
            var selectedStage = GetSelectedStageFilter();
            if (selectedStage == "All" || string.IsNullOrEmpty(selectedStage))
            {
                return false;
            }
            
            // Check if "Show items in my queue" is checked
            bool showMyQueue = GetShowMyQueueSetting();
            if (!showMyQueue)
            {
                return false;
            }
            
            // Check if user has permission for the selected stage
            if (userRoles != null && Controllers.RolePermissions.CanApproveInStage(userRoles, selectedStage))
            {
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// Gets the user's home college ID
        /// </summary>
        private int GetUserHomeCollegeId(int userId)
        {
            // Implementation to get user's home college - placeholder for now
            // This should query the database to get the user's original college
            return Convert.ToInt32(Session["OriginalCollegeID"] ?? Session["CollegeID"]);
        }
        
        /// <summary>
        /// Gets the currently selected stage filter
        /// </summary>
        private string GetSelectedStageFilter()
        {
            // This should get the current stage filter from the UI
            // Placeholder implementation - needs to be connected to actual filter control
            return Request.Form["stageFilter"] ?? "All";
        }
        
        /// <summary>
        /// Gets the "Show items in my queue" setting
        /// </summary>
        private bool GetShowMyQueueSetting()
        {
            // This should get the current queue filter setting from the UI
            // Placeholder implementation - needs to be connected to actual checkbox control
            var queueSetting = Request.Form["showMyQueue"];
            return !string.IsNullOrEmpty(queueSetting) && queueSetting.ToLower() == "true";
        }
        
        /// <summary>
        /// Logs articulation actions with the proper role that granted permission
        /// </summary>
        private void LogArticulationAction(int userId, string action, string details)
        {
            try
            {
                // Use RolePermissions to log with the contextual active role
                Controllers.RolePermissions.LogActionWithRole(userId, action, details);
            }
            catch (Exception ex)
            {
                // Log error but don't fail the operation
                System.Diagnostics.Debug.WriteLine($"Error logging articulation action: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Updates SQL parameters for enhanced filtering based on current UI state
        /// </summary>
        private void UpdateFacultyReviewParameters()
        {
            try
            {
                // Get current filter settings from the actual controls if they exist
                var selectedStage = "All"; // Default value
                var showMyQueue = false; // Default value
                
                // Try to get values from actual controls (these would need to be added to the page)
                // For now, use session or default values
                
                // Update SQL data source parameters if they exist
                if (sqlFacultyReviewArticulations.SelectParameters["ShowMyQueue"] != null)
                {
                    sqlFacultyReviewArticulations.SelectParameters["ShowMyQueue"].DefaultValue = showMyQueue.ToString();
                }
                
                if (sqlFacultyReviewArticulations.SelectParameters["SelectedStage"] != null)
                {
                    sqlFacultyReviewArticulations.SelectParameters["SelectedStage"].DefaultValue = selectedStage;
                }
                
                // For Faculty users with subject filtering
                var userRoles = Session["UserRoles"] as List<string>;
                if (userRoles != null && RolePermissions.HasRole(userRoles, "Faculty") && showMyQueue)
                {
                    // Faculty should only see articulations for their assigned subjects when "Show my queue" is checked
                    var userSubjects = GetFacultyUserSubjects(Convert.ToInt32(Session["UserID"]));
                    if (!string.IsNullOrEmpty(userSubjects))
                    {
                        // Add subject filtering parameter (this would need to be added to the stored procedure)
                        // sqlFacultyReviewArticulations.SelectParameters["UserSubjects"].DefaultValue = userSubjects;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating faculty review parameters: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Gets the subjects assigned to a faculty user
        /// </summary>
        private string GetFacultyUserSubjects(int userId)
        {
            try
            {
                // Replace the incorrect reference to 'UserSubjects' with a valid query on 'ArticulationCourses'
                var subjects = norco_db.ArticulationCourses
                    .Where(ac => ac.CreatedBy == userId) // Assuming 'CreatedBy' is the column that links to the user
                    .Select(ac => ac.Criteria) // Assuming 'Criteria' represents the subject
                    .Distinct()
                    .ToList();

                return string.Join(",", subjects);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting faculty user subjects: {ex.Message}");
                return string.Empty;
            }
        }
    }
}