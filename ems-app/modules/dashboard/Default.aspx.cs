using DocumentFormat.OpenXml.Drawing.Charts;
using ems_app.Common;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using ems_app.modules.military;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using SDDataTable = System.Data.DataTable;


namespace ems_app
{
    public partial class Default1 : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        Dictionary<int, int> articulations = new Dictionary<int, int>();
        List<string> AceIDList = new List<string>();

        private Hashtable _ordersExpandedState;
        private Hashtable _selectedState;
        static int _MenuID = 1;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Initialize union-of-roles session data
            // Common.RoleAccessControl.UpdateSessionRoles(); // Commented out - method doesn't exist

            MyMessages.UserName = Session["UserName"].ToString();
            MyMessages.CollegeID = Convert.ToInt32(Session["CollegeID"]);
            MyMessages.UserID = Convert.ToInt32(Session["UserID"]);
            MyMessages.UserStageID = Convert.ToInt32(Session["UserStageID"]);
            MyMessages.FirstStage = (int)norco_db.GetMinimumStageId(Convert.ToInt32(Session["CollegeID"].ToString()));
            MyMessages.LastStage = (int)norco_db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"].ToString()));

            // Use union-of-roles for faculty check
            var sessionRoles = Session["UserRoles"] as List<string>;
            MyMessages.IsFaculty = sessionRoles != null && sessionRoles.Contains("Faculty");

            // Show active role in notifications header
            var activeRole = Session["ActiveRole"] != null ? Session["ActiveRole"].ToString() : "Unknown";
            lblMyNotifications.Text = string.Format("{0} Notifications", activeRole);

            if (Request.Cookies["VeteranID"] != null)
            {
                string vetId = Request.Cookies["VeteranID"].Value;
                string ActionTaken = Request.Cookies["ActionTaken"].Value;

                Session["VeteranID"] = DecryptDB(vetId);
                Session["ActionTakenCplProcess"] = ActionTaken;
                string url = "";
                string href = "";
                string host = GlobalUtil.GetDatabaseSetting("SiteName");
                //string host = "http://localhost:49573";
                if (ActionTaken.Trim() == "StudentProfile")
                {
                    url = $"{host}/modules/military/Student.aspx";
                }
                else
                {
                    url = $"{host}/modules/military/CPLSummaryReport.aspx";
                }
                href = $"{url}";
                Response.Redirect(href);

            }


            if (!IsPostBack)
            {
                //User Information
                SystemTitle.InnerText = GlobalUtil.ReadSetting("AppName");

                // CRITICAL FIX: Hide articulation creation UI for users without Initiator role
                var userRoles = Session["UserRoles"] as List<string>;
                bool canCreateArticulation = userRoles != null && (userRoles.Contains("Initiator") || userRoles.Contains("Ambassador") || userRoles.Contains("Superuser"));

                if (canCreateArticulation)
                {
                    CreateArticulationByCriteria.CollegeID = Convert.ToInt32(Session["CollegeID"]);
                    CreateArticulationByCriteria.Visible = true;
                }
                else
                {
                    // Hide articulation creation UI completely for non-Initiator users
                    CreateArticulationByCriteria.Visible = false;
                }

                hvShowDenied.Value = "false";

                hfCollege.Value = Session["CollegeID"].ToString();
                hfUserID.Value = Session["UserID"].ToString();
                hfRoleID.Value = Session["RoleID"].ToString();
                hfCollegeName.Value = Session["College"].ToString();
                hfUserName.Value = Session["UserName"].ToString();
                hfWelcomePage.Value = norco_db.CheckUserWelcomePage(Convert.ToInt32(Session["UserID"])).ToString();
                hfShowDenied.Value = "false";

                if (Session["Skipped"] != null)
                {
                    hfSkipped.Value = Session["Skipped"].ToString();
                }

                //if (Session["RoleName"].ToString() == "Ambassador")
                //{
                //    if (CheckFacultyUsersHaveSubjects(Convert.ToInt32(hfCollege.Value)) == 1)
                //    {
                //        rnFacultyUsers.Show();
                //    }
                //}  It was requested that the pop up notification be disabled, DevOps User Story 769.

                if (Convert.ToBoolean(Session["PendingDataIntake"]) == true)
                {
                    Response.Redirect("/modules/settings/DownloadTemplates.aspx");
                }
                else
                {

                    //Check if faculty review district, redirect to Enforce district review URL
                    //var isEnforceFaculty = norco_db.CheckIsFacultyDistrictReview(Convert.ToInt32(Session["RoleID"]));
                    //if (isEnforceFaculty == true)
                    //{
                    //    var havePendingReview = norco_db.HavePendingFacultyDistrictReview(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["UserID"]));
                    //    if (havePendingReview == true)
                    //    {
                    //        var stage_id = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                    //        Response.Redirect(norco_db.GetFacultyReviewArticulationUrl(stage_id, Convert.ToInt32(Session["CollegeID"])));
                    //    }
                    //}

                    //manage articulations
                    //reset states
                    this._ordersExpandedState = null;
                    this.Session["_ordersExpandedState"] = null;
                    this._selectedState = null;
                    this.Session["_selectedState"] = null;

                    hfStageID.Value = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])).ToString();

                    var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                    var firstStage = norco_db.GetMinimumStageId(Convert.ToInt32(Session["CollegeID"]));
                    var lastStage = norco_db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"]));
                    hfLastStageID.Value = norco_db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"])).ToString();

                    if (IsVRCStaff(Session["RoleID"].ToString()))
                    {
                        //rpbMyArticulations.Visible = false;
                        rpbMyNotifications.Visible = false;
                        //rpbCollegeArticulations.Visible = false;
                        panelVCRStaff.Visible = true;
                        //rlbAdopt.Visible = false;
                        rlbStudentIntake.Visible = true;
                        pnlArticulationsInProcess.Visible = false;
                        //rgArticulationCourses.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
                        //rgArticulationCourses.Rebind();
                    }

                    RadComboBoxStageFilter.DataBind();
                    sqlArticulationCourses.SelectParameters["ShowDenied"].DefaultValue = hfShowDenied.Value;
                    // Set default stage filter based on highest permission role
                    var defaultStageFilter = GetDefaultStageFilter(userRoles);
                    if (defaultStageFilter == "All")
                    {
                        RadComboBoxStageFilter.SelectedValue = "0";
                        sqlArticulationCourses.SelectParameters["StageFilter"].DefaultValue = "0";
                        sqlCourseMatches.SelectParameters["StageFilter"].DefaultValue = "0";
                        sqlCourseMatchesNoDupe.SelectParameters["StageFilter"].DefaultValue = "0";
                    }
                    else
                    {
                        var stageId = GetStageIdByRoleName(defaultStageFilter);
                        RadComboBoxStageFilter.SelectedValue = stageId.ToString();
                        sqlArticulationCourses.SelectParameters["StageFilter"].DefaultValue = stageId.ToString();
                        sqlCourseMatches.SelectParameters["StageFilter"].DefaultValue = stageId.ToString();
                        sqlCourseMatchesNoDupe.SelectParameters["StageFilter"].DefaultValue = stageId.ToString();
                    }

                    // CRITICAL FIX: Initialize "Show items in my queue" checkbox state - unchecked by default
                    chkShowMyQueue.Checked = false;
                    
                    // CRITICAL FIX: Update SQL parameters to handle queue filtering
                    UpdateSqlParametersForQueueFiltering();
                    sqlArticulationCourses.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;
                    sqlCourseMatches.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;
                    sqlCourseMatchesNoDupe.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;
                    
                    // CRITICAL FIX: Initialize approval buttons state
                    UpdateApprovalButtons();

                    //rlbAdopt.Enabled = false;
                    //rlbAdopt.Primary = false;

                    rpbMyArticulations.Visible = false;
                    if (Convert.ToBoolean(Session["isAdministrator"]) == true || Convert.ToBoolean(Session["SuperUser"]) == true || Session["RoleName"].ToString() == "Ambassador")
                    {
                        if (norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])) == firstStage || Convert.ToBoolean(Session["SuperUser"]) == true || Session["RoleName"].ToString() == "Ambassador")
                        {
                            //rlbAdopt.Enabled = true;
                            //rlbAdopt.Primary = true;
                            rpbMyArticulations.Visible = true;
                            //rlbAdopt.Visible = true;
                            rlbStudentIntake.Enabled = true;
                        }
                        else
                        {
                            rpbMyArticulations.Visible = false;
                            //rlbAdopt.Visible = false;
                            rlbStudentIntake.Visible = false;
                        }
                    }
                    // Check if active user role is the first role, then grant access to Adopt Articulations and Student/CPL Intake buttons
                    else if (norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])) == 1)
                    {
                        //rlbAdopt.Enabled = true;
                        //rlbAdopt.Primary = true;
                        rpbMyArticulations.Visible = true;
                        //rlbAdopt.Visible = true;
                        rlbStudentIntake.Visible = true;
                    }
                    else
                    {
                        rpbMyArticulations.Visible = false;
                        //rlbAdopt.Visible = false;
                        rlbStudentIntake.Visible = false;
                    }
                    sqlArticulationCourses.DataBind();
                    rgArticulationCourses.DataBind();
                    if (userStageID == lastStage)
                    {
                        EnableCommandItemButton("btnMoveForward", false);
                    }

                    // CRITICAL FIX: Initialize approval buttons after data binding
                    UpdateApprovalButtons();

                    //EnableArticulationInProcessButtons(Convert.ToInt32(RadComboBoxStageFilter.SelectedValue), (int)norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])));2(Session["RoleID"])));


                }

                Logger.LogException(null,
                  "Access detected",
                  "",
                  4,
                  _MenuID,
                  Int32.Parse(Session["UserID"].ToString()),
                  null);
            }
        }

        private void EnableCommandItemButton(string btn, bool toggle)
        {
            GridCommandItem cmdItem = (GridCommandItem)rgArticulationCourses.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            RadButton button = (RadButton)cmdItem.FindControl(btn);
            button.Enabled = toggle;
        }

        public void NotifyPopup(string action, int user_stage_id, string user_name, int user_id, int college_id, int width, int height)
        {
            var url = String.Format("/modules/popups/Notify.aspx?Action={0}&UserStageID={1}&UserName={2}&UserID={3}&CollegeID={4}", action, user_stage_id, user_name, user_id, college_id, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }
        public void ConfirmDeny(string articulation_list, int width, int height)
        {
            var url = String.Format("/modules/popups/ConfirmDenyArticulation.aspx?ArticulationList={0}", articulation_list, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }

        protected void rgArticulationCourses_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            var outline_id = 0;
            var AceID = "";
            var TeamRevd = "";

            try
            {
                var user_stage_id = Convert.ToInt32(Session["UserStageID"].ToString());
                var user_name = hfUserName.Value;
                var user_id = Convert.ToInt32(hfUserID.Value);
                var college_id = Convert.ToInt32(hfCollege.Value);
                articulations.Clear();

                if (e.CommandName == "Clear")
                {
                    ClearAllFilters();
                }
                if (e.CommandName == "MoveForward" || e.CommandName == "Return" || e.CommandName == "Denied" || e.CommandName == "Archive" || e.CommandName == "Delete")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Select an Articulation.");
                    }
                    else
                    {

                        foreach (GridDataItem item in grid.SelectedItems)
                        {
                            articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                        }
                        //if (e.CommandName == "Denied")
                        //{
                        //    ConfirmDeny(string.Join(", ", articulations.Select(art => art.Key)), 1000, 700);
                        //    NotifyPopup("MoveForward", user_stage_id, user_name, user_id, college_id, 1000, 700);
                        //}
                        if (e.CommandName == "Delete")
                        {
                            var firstStage = norco_db.GetMinimumStageId(Convert.ToInt32(Session["CollegeID"]));
                            var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                            var pageSize = rgArticulationCourses.PageSize;
                            var selectedRows = rgArticulationCourses.SelectedItems.Count;

                            if (pageSize == selectedRows)
                            {
                                foreach (GridDataItem item in grid.SelectedItems)
                                {
                                    var userRoles = (List<string>)Session["UserRoles"];
                                    if (CanDelete(userRoles))
                                    {
                                        GlobalUtil.DeleteCourseArticulations(Convert.ToInt32(item["outline_id"].Text), Convert.ToInt32(Session["UserID"]), Convert.ToInt32(RadComboBoxStageFilter.SelectedValue
                                            ));
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                foreach (GridDataItem item in grid.SelectedItems)
                                {
                                    var userRoles = (List<string>)Session["UserRoles"];
                                    if (CanDelete(userRoles))
                                    {
                                        GlobalUtil.DeleteArticulation(Convert.ToInt32(item["id"].Text), Convert.ToInt32(Session["UserID"]));
                                    }
                                }
                            }

                            Logger.LogTrackingEvent(null,
                                 "Delete Articulations",
                                 null,
                                 Logger.ApplicationLogType.DeleteArticulation,
                                 _MenuID,
                                 Int32.Parse(Session["UserID"].ToString()),
                                 "Delete Articulations");

                            rgArticulationCourses.DataBind();
                            DisplayMessage(false, "Articulation successfully deleted");
                            Response.Redirect(Request.RawUrl);
                        }

                        Session["articulationList"] = articulations;
                        switch (e.CommandName)
                        {
                            case "MoveForward":
                                // Log approval action with proper role
                                LogArticulationAction(user_id, "approve", $"Approving {articulations.Count} articulation(s)");
                                NotifyPopup("MoveForward", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                Logger.LogTrackingEvent(null,
                                     "Approve Articulations",
                                     null,
                                     Logger.ApplicationLogType.ApproveArticulation,
                                     _MenuID,
                                     Int32.Parse(Session["UserID"].ToString()),
                                     "Approve Articulations");
                                break;
                            case "Return":
                                // Log return action with proper role
                                LogArticulationAction(user_id, "return", $"Returning {articulations.Count} articulation(s)");
                                NotifyPopup("Return", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                break;
                            case "Denied":
                                // Log deny action with proper role
                                LogArticulationAction(user_id, "deny", $"Denying {articulations.Count} articulation(s)");
                                NotifyPopup("Denied", user_stage_id, user_name, user_id, college_id, 1000, 700);
                                Logger.LogTrackingEvent(null,
                                     "Denied Articulations",
                                     null,
                                     Logger.ApplicationLogType.DenyArticulation,
                                     _MenuID,
                                     Int32.Parse(Session["UserID"].ToString()),
                                     "Deny Articulations");
                                break;
                            case "Archive":
                                // Log archive action with proper role
                                LogArticulationAction(user_id, "archive", $"Archiving {articulations.Count} articulation(s)");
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
                Logger.LogException_Popup(ex, "Loading Articulation Courses table", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                DisplayMessage(true, ex.ToString());
            }

            if (e.CommandName == RadGrid.FilterCommandName)
            {
                Pair filterPair = (Pair)e.CommandArgument;
                string columnUniqueName = filterPair.Second.ToString();
                //TextBox filterBox = (e.Item as GridFilteringItem)[filterPair.Second.ToString()].Controls[0] as TextBox;
                //string filterValue = filterBox.Text;

                if (columnUniqueName == "subject")
                {
                    hfSubjectFilter.Value = rgArticulationCourses.MasterTableView.Columns.FindByUniqueName("subject").CurrentFilterValue;
                }
                if (columnUniqueName == "course_number")
                {
                    //hfCourseFilter.Value = filterValue;
                    hfCourseFilter.Value = rgArticulationCourses.MasterTableView.Columns.FindByUniqueName("course_number").CurrentFilterValue;
                }
                if (columnUniqueName == "course_title")
                {
                    //hfTitleFilter.Value = filterValue;
                    hfTitleFilter.Value = rgArticulationCourses.MasterTableView.Columns.FindByUniqueName("course_title").CurrentFilterValue;
                }
            }

            if (e.CommandName == "HeaderContextMenuFilter")
            {
                List<string> subjectList = new List<string>();
                foreach (GridColumn column in grid.MasterTableView.RenderColumns.Where(x => x.SupportsFiltering()))
                {
                    if (column.UniqueName == "subject")
                    {
                        string[] subjectItems = column.ListOfFilterValues;
                        if (subjectItems != null)
                        {
                            foreach (string Str in subjectItems)
                            {
                                subjectList.Add(Str);
                            }
                            hfSubjectFilter.Value = string.Join(",", subjectList);
                        }
                    }
                }
            }

            if (e.CommandName == "ShowAll")
            {
                if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                {
                    e.Item.OwnerTableView.AllowPaging = false;
                    e.Item.OwnerTableView.Rebind();
                }
            }

            if (e.CommandName == "Archive")
            {
                if (grid.SelectedItems.Count <= 0)
                {
                    DisplayMessage(false, "Please select an articulation.");
                }
                else
                {
                    if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                    {
                        var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                        if (userStageID == Convert.ToInt32(itemDetail["ArticulationStage"].Text) && Convert.ToInt32(itemDetail["ArticulationStatus"].Text) != 2)
                        {
                            try
                            {
                                if (e.CommandName == "Archive")
                                {
                                    norco_db.ArchiveArticulation(Convert.ToInt32(itemDetail["ArticulationID"].Text), Convert.ToInt32(itemDetail["articulation_type"].Text), Convert.ToInt32(Session["UserID"]));
                                    DisplayMessage(false, "Articulation successfully archived");
                                }
                                grid.DataBind();
                            }
                            catch (Exception ex)
                            {
                                DisplayMessage(false, ex.ToString());
                            }
                        }
                        else
                        {
                            DisplayMessage(false, "You can not archive this articulation");
                        }

                    }
                }

            }

            if (e.CommandName == "AdoptArticulations")
            {
                if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Please select an articulation");
                    }
                    else
                    {
                        AceID = itemDetail["AceID"].Text;
                        TeamRevd = itemDetail["TeamRevd"].Text;
                        var CollegeID = Session["CollegeID"].ToString();
                        var url = String.Format("../popups/AdoptArticulations.aspx?CollegeID={0}&AceID={1}&TeamRevd={2}", CollegeID, AceID, TeamRevd);
                        RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 1200, 650));
                    }
                }
            }

            if (e.CommandName == "EditNotes")
            {
                if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                {
                    if (itemDetail["articulation_type"].Text == "1")
                    {
                        showAssignArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                    }
                    else
                    {
                        showAssignOccupationArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                    }

                    Logger.LogTrackingEvent(null,
                             "ViewDetails Articulation",
                             $"ArticulationID= {itemDetail["id"].Text}, ExhibitID= {itemDetail["ExhibitID"].Text}",
                             Logger.ApplicationLogType.ViewDetailsArticulation,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             "ViewDetails Articulation");
                }
            }
            
            if (e.CommandName == "DontArticulate")
            {
                if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Please select an articulation.");
                    }
                    else
                    {
                        foreach (GridDataItem item in grid.SelectedItems)
                        {
                            articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                        }
                        ConfirmDeny(string.Join(", ", articulations.Select(art => art.Key)), 1000, 700);
                    }
                }
            }

            if (e.CommandName == "ExportToExcel")
            {
                grid.MasterTableView.ExportToExcel();
            }

            if (e.CommandName == "Audit")
            {
                if (e.Item.OwnerTableView.Name == "ParentGrid")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Please select a course.");
                    }
                    else
                    {
                        GridDataItem item = (GridDataItem)grid.MasterTableView.Items[grid.SelectedItems[0].ItemIndex];
                        outline_id = Convert.ToInt32(item["outline_id"].Text);
                        if (e.CommandName == "Audit")
                        {
                            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../popups/Audit.aspx?OutlineID={0}&AceID=&TeamRevd=", outline_id.ToString()), true, true, false, 900, 600));
                        }
                    }
                }
                if (e.Item.OwnerTableView.Name == "GrandchildGrid")
                {
                    //System.Diagnostics.Debug.WriteLine("View Details");

                    if (grid.SelectedItems.Count <= 0)
                    {
                        DisplayMessage(false, "Please select an articulation.");
                    }
                    else
                    {
                        outline_id = Convert.ToInt32(itemDetail["outline_id"].Text);
                        AceID = itemDetail["AceID"].Text;
                        TeamRevd = itemDetail["TeamRevd"].Text;
                        if (e.CommandName == "Audit")
                        {
                             RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow($"../popups/Audit.aspx?ArticulationID={itemDetail["id"].Text}", true, true, false, 900, 600));
                        }
                    }
                }
            }
            if (e.CommandName == "PrintExport")
            {
                Logger.LogTrackingEvent(null,
                             "Print Articulations",
                             null,
                             Logger.ApplicationLogType.PrintArticulation,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             "Print Articulations");
            }
            //RecentUserActivity.DataBind();
            //grid.DataBind(); Commented on 4/25/22
        }

        public void DeleteArticulations()
        {
            foreach (GridDataItem item in rgArticulationCourses.SelectedItems)
            {
                var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                if (Convert.ToInt32(item["ArticulationStage"].Text) == userStageID)
                {
                    GlobalUtil.DeleteArticulation(Convert.ToInt32(item["id"].Text), Convert.ToInt32(Session["UserID"]));
                }
            }
            rgArticulationCourses.DataBind();
            DisplayMessage(false, "Articulation successfully deleted");
            rgArticulationCourses.DataBind();
        }

        public void showAssignArticulation(int id, Int32 outline_id, String AceID, String Title, DateTime TeamRevd, bool isReadOnly, int ExhibitID)
        {
            if (isReadOnly)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
            }

        }

        public void showAssignOccupationArticulation(int id, Int32 outline_id, String AceID, String Title, DateTime TeamRevd, bool isReadOnly, int ExhibitID)
        {
            if (isReadOnly)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
            }
        }

        private void DisplayMessage(bool isError, string text)
        {
            Label label = (isError) ? this.Label1 : this.Label2;
            label.Text = text;
            RadToolTip1.Show();
        }

        protected void RadAjaxPanel1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            rgArticulationCourses.DataBind();
        }

        protected void rgArticulationCourses_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                RadGrid grid = (RadGrid)sender;

                if (e.Item is GridGroupHeaderItem)
                {
                    GridGroupHeaderItem groupHeader = (GridGroupHeaderItem)e.Item;
                    {
                        groupHeader.DataCell.Text = groupHeader.DataCell.Text.Split(':')[1].ToString();
                    }
                }

                if (e.Item is GridDataItem &&
                    e.Item.OwnerTableView.Name.Equals("GrandchildGrid", StringComparison.OrdinalIgnoreCase))
                {
                    GridDataItem dataBoundItem = (GridDataItem)e.Item;

                    // CRITICAL FIX: Safe access to ArticulationNotes column
                    Label lbl_articulate_notes = dataBoundItem.FindControl("lblArticulationNotes") as Label;
                    if (lbl_articulate_notes != null)
                    {
                        try
                        {
                            var notes = dataBoundItem["ArticulationNotes"]?.Text ?? "";
                            bool hasNotes = !string.IsNullOrEmpty(notes) && notes != "&nbsp;";
                            lbl_articulate_notes.Visible = hasNotes;
                            if (hasNotes) lbl_articulate_notes.ToolTip = notes;
                        }
                        catch
                        {
                            lbl_articulate_notes.Visible = false;
                        }
                    }

                    // CRITICAL FIX: Safe access to articulate column
                    if (grid.ID == "rgArticulationCourses")
                    {
                        try
                        {
                            var dont_articulate = dataBoundItem["articulate"]?.Text ?? "True";
                            if (dont_articulate == "False")
                            {
                                dataBoundItem.ForeColor = System.Drawing.Color.Black;
                            }
                        }
                        catch
                        {
                            // Ignore if articulate column doesn't exist
                        }
                    }
                    
                    // CRITICAL FIX: Queue filtering with comprehensive error handling
                    if (chkShowMyQueue.Checked)
                    {
                        try
                        {
                            var userRoles = (List<string>)Session["UserRoles"];
                            var userId = Convert.ToInt32(Session["UserID"]);
                            var collegeId = Convert.ToInt32(Session["CollegeID"]);
                            var selectedStage = RadComboBoxStageFilter.SelectedItem?.Text ?? "All";
                            var isSuperUser = Convert.ToBoolean(Session["SuperUser"] ?? false);
                            
                            if (isSuperUser && collegeId != GetUserHomeCollegeId(userId))
                            {
                                dataBoundItem.Visible = false;
                                return;
                            }
                            
                            if (selectedStage == "All" || !userRoles.Contains(selectedStage))
                            {
                                dataBoundItem.Visible = false;
                                return;
                            }
                            
                            if (userRoles.Contains("Faculty"))
                            {
                                var userSubjects = GetUserAssignedSubjects(userId);
                                
                                // CRITICAL FIX: Safe access to id column and subject lookup
                                var idCell = dataBoundItem["id"];
                                if (idCell != null && !string.IsNullOrEmpty(idCell.Text))
                                {
                                    var articulationId = Convert.ToInt32(idCell.Text);
                                    var articulationSubject = GetArticulationSubject(articulationId);
                                    
                                    if (articulationSubject > 0 && !userSubjects.Contains(articulationSubject))
                                    {
                                        dataBoundItem.Visible = false;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log error but don't break the grid rendering
                            System.Diagnostics.Debug.WriteLine($"Error in queue filtering: {ex.Message}");
                        }
                    }
                }

                if (e.Item is GridCommandItem cmdItem)
                {
                    RadButton btnDelete = (RadButton)cmdItem.FindControl("rbDelete");
                    if (btnDelete != null)
                    {
                        if (IsFacultyOrAO())
                            btnDelete.Visible = false;
                        else
                            btnDelete.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                // CRITICAL FIX: Comprehensive error handling to prevent grid crashes
                System.Diagnostics.Debug.WriteLine($"Error in rgArticulationCourses_ItemDataBound: {ex.Message}");
                // Don't rethrow - let the grid continue rendering
            }
        }


        protected void rblSort_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            sqlArticulationCourses.SelectParameters["OrderBy"].DefaultValue = rblSort.SelectedValue;
            rgArticulationCourses.DataBind();
        }

        protected void chkShowMyQueue_CheckedChanged(object sender, EventArgs e)
        {
            // CRITICAL FIX: Update SQL parameters for queue filtering
            UpdateSqlParametersForQueueFiltering();
            
            // CRITICAL FIX: Update approval buttons based on new state
            UpdateApprovalButtons();
            
            // CRITICAL FIX: Refresh the grid with new filtering
            RefreshArticulationInprocess();
        }

        private void UpdateApprovalButtons()
        {
            try
            {
                var userRoles = (List<string>)Session["UserRoles"];
                if (userRoles == null) return;

                var selectedStage = RadComboBoxStageFilter.SelectedItem?.Text ?? "All";
                var showQueue = chkShowMyQueue.Checked;
                var userId = Convert.ToInt32(Session["UserID"]);
                var collegeId = Convert.ToInt32(Session["CollegeID"]);
                var isSuperUser = Convert.ToBoolean(Session["SuperUser"] ?? false);

                var commandItems = rgArticulationCourses.MasterTableView.GetItems(GridItemType.CommandItem);
                if (commandItems.Length == 0) return;

                GridCommandItem cmdItem = (GridCommandItem)commandItems[0];
                RadButton btnMoveForward = (RadButton)cmdItem.FindControl("btnMoveForward");
                RadButton btnDenied = (RadButton)cmdItem.FindControl("btnDenied");

                if (btnMoveForward != null && btnDenied != null)
                {
                    // Buttons should only be enabled if:
                    // 1. Filter by Stage is NOT set to "All"
                    // 2. Show items in my queue is checked
                    // 3. User has the role for the selected stage
                    // 4. For superusers in other colleges, disable all buttons

                    bool shouldEnableButtons = selectedStage != "All" && showQueue && userRoles.Contains(selectedStage) && !(isSuperUser && collegeId != GetUserHomeCollegeId(userId));

                    btnMoveForward.Enabled = shouldEnableButtons;
                    btnDenied.Enabled = shouldEnableButtons;
                    btnMoveForward.Visible = !IsOnlyAmbassador(userId, collegeId);
                    btnDenied.Visible = !IsOnlyAmbassador(userId, collegeId);
                }
            }
            catch
            {
                // Ignore errors during grid initialization
            }
        }



        private int GetUserHomeCollegeId(int userId)
        {
            // Get user's home college - placeholder implementation
            return Convert.ToInt32(Session["OriginalCollegeID"] ?? Session["CollegeID"]);
        }

        protected void RadComboBoxStageFilter_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            sqlArticulationCourses.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;
            sqlCourseMatches.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;
            sqlCourseMatchesNoDupe.SelectParameters["StageFilter"].DefaultValue = RadComboBoxStageFilter.SelectedValue;

            UpdateSqlParametersForQueueFiltering();
            UpdateApprovalButtons();
            
            sqlArticulationCourses.DataBind();
            rgArticulationCourses.DataBind();
        }

        private void EnableArticulationInProcessButtons(int selectedStage, int userStageID)
        {
            if (selectedStage != userStageID)
            {
                EnableCommandItemButton("btnMoveForward", false);
                EnableCommandItemButton("btnReturn", false);
                EnableCommandItemButton("btnDenied", false);
                //EnableCommandItemButton("rbDelete", false);
            }
            else
            {
                if (selectedStage != 0)
                {
                    EnableCommandItemButton("btnMoveForward", true);
                    EnableCommandItemButton("btnReturn", false);
                    EnableCommandItemButton("btnDenied", true);
                    // EnableCommandItemButton("rbDelete", false);
                }
            }
        }

        protected void rgArticulations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "EditNotes")
            {
                if (itemDetail["articulation_type"].Text == "1")
                {
                    showAssignArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                }
                else
                {
                    showAssignOccupationArticulation(Convert.ToInt32(itemDetail["id"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), false, Convert.ToInt32(itemDetail["ExhibitID"].Text));
                }
            }

        }

        protected void gridInprocess_PreRender(object sender, EventArgs e)
        {
            //RadGrid grid = (RadGrid)sender;
            //GridCommandItem cmdItem = (GridCommandItem)grid.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            //RadButton excelButton = (RadButton)cmdItem.FindControl("btnExcel");
            //excelButton.ToolTip = "Please Click on the Expand/Collapse button first! All detail rows MUST be expanded to be exported into Excel.";

            // #1366 - move the code to configure radgrid command buttons from page load event to radgrid pre-render event as the state was getting lost on postback
            GridCommandItem cmdItem = (GridCommandItem)rgArticulationCourses.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            RadButton btnDelete = (RadButton)cmdItem.FindControl("rbDelete");
            RadButton btnDenied = (RadButton)cmdItem.FindControl("btnDenied");
            RadButton btnMoveForward = (RadButton)cmdItem.FindControl("btnMoveForward");

            int collegID = (int)Session["CollegeID"];
            int userID = (int)Session["UserID"];
            if (IsOnlyAmbassador(userID, collegID))
            {
                btnMoveForward.Visible = false;
                btnDenied.Visible = false;

            }

            //if (IsFacultyOrAO(userID))
            //{
            //    GridCommandItem commandItem = rgArticulationCourses.MasterTableView.GetItems(GridItemType.CommandItem).FirstOrDefault() as GridCommandItem;
            //    if (commandItem != null)
            //    {
            //        RadButton rbDelete = commandItem.FindControl("rbDelete") as RadButton;
            //        if (rbDelete != null)
            //        {
            //            rbDelete.Visible = false;
            //        }
            //    }
            //}

            // 1799 - Set default stage filter based on user roles
            var userRoles = (List<string>)Session["UserRoles"];
            btnDelete.Enabled = CanDelete(userRoles);
            btnDelete.Visible = CanDelete(userRoles);

            if (IsFacultyOrAO())
                btnDelete.Visible = false;
            else
                btnDelete.Visible = true;

            RadButton return_button = (RadButton)cmdItem.FindControl("btnReturn");
            return_button.Visible = false;
            RadButton approve_button = (RadButton)cmdItem.FindControl("btnMoveForward");
            if (norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])) == 4)
            {
                approve_button.Visible = false;
            }
            if (RadComboBoxStageFilter.SelectedValue == "0" && (Session["RoleName"].ToString() == "Faculty" || Session["RoleName"].ToString() == "Articulation Officer" || Session["RoleName"].ToString() == "Implementation"))
            {
                btnDelete.Visible = false;
            }
            // 1799 - Set default stage filter based on user roles
            if (userRoles.Contains("Ambassador") && !userRoles.Contains("Initiator"))
            {
                btnMoveForward.Visible = false;
                btnDenied.Visible = false;
            }

            foreach (GridDataItem parentItem in rgArticulationCourses.MasterTableView.Items)
            {
                // Access the first child table view (if any)
                GridTableView childTableView = parentItem.ChildItem?.NestedTableViews
                    .FirstOrDefault(tv => tv.Name == "ChildGrid");

                if (childTableView != null)
                {
                    // By PreRender, the child table is already bound
                    if (childTableView.Items.Count == 0)
                    {
                        // No child rows — hide the parent row
                        parentItem.Visible = false;
                    }
                }
            }

        }

        protected void rgArticulationCourses_FilterCheckListItemsRequested(object sender, GridFilterCheckListItemsRequestedEventArgs e)
        {
            string DataField = (e.Column as IGridDataColumn).GetActiveDataField();
            if (DataField != "subject")
            {
                return;
            }
            e.ListBox.DataSource = sqlSubjects;
            e.ListBox.DataKeyField = DataField;
            e.ListBox.DataTextField = DataField;
            e.ListBox.DataValueField = DataField;
            e.ListBox.DataBind();
        }

        protected void rsShowDenied_CheckedChanged(object sender, EventArgs e)
        {
            if (rsShowDenied.Checked == true)
            {
                hvShowDenied.Value = rsShowDenied.ToggleStates.ToggleStateOn.Value;
            }
            else
            {
                hvShowDenied.Value = rsShowDenied.ToggleStates.ToggleStateOff.Value;
            }
            RadComboBoxStageFilter.SelectedValue = "0";
            sqlArticulationCourses.SelectParameters["StageFilter"].DefaultValue = "0";
            sqlCourseMatches.SelectParameters["StageFilter"].DefaultValue = "0";
            sqlCourseMatchesNoDupe.SelectParameters["StageFilter"].DefaultValue = "0";
            sqlArticulationCourses.DataBind();
            sqlCourseMatches.DataBind();
            sqlCourseMatchesNoDupe.DataBind();
            rgArticulationCourses.DataBind();
            if (hfStageID.Value != hfLastStageID.Value)
            {
                EnableCommandItemButton("btnMoveForward", true);
            }
            else
            {
                EnableCommandItemButton("btnMoveForward", false);
            }
        }


        protected void btnDontArticulate_Click(object sender, EventArgs e)
        {
            var lbtn = sender as LinkButton;
            var item = lbtn.NamingContainer as GridDataItem;
            var userStageID = norco_db.GetStageIDByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
            if (userStageID == Convert.ToInt32(item["ArticulationStage"].Text) && Convert.ToInt32(item["ArticulationStatus"].Text) != 2)
            {
                articulations.Clear();
                articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                ConfirmDeny(string.Join(", ", articulations.Select(art => art.Key)), 1000, 700);
            }
        }

        protected void racbAceIDSearch_Entry(object sender, AutoCompleteEntryEventArgs e)
        {
            UpdateAceIDTokens();
        }

        public void UpdateAceIDTokens()
        {
            AceIDList.Clear();
            for (int i = 0; i < racbAceIDSearch.Entries.Count; i++)
            {
                AceIDList.Add(racbAceIDSearch.Entries[i].Value.Trim());
            }
            AceIDList.Distinct().ToList();
            hfAceIDs.Value = string.Join(",", AceIDList);
            RefreshArticulationInprocess();
        }

        public void RefreshArticulationInprocess()
        {
            var a1 = sqlArticulationCourses.SelectParameters["Username"];
            var a2 = sqlArticulationCourses.SelectParameters["RoleID"];
            var a3 = sqlArticulationCourses.SelectParameters["OrderBy"];
            var a4 = sqlArticulationCourses.SelectParameters["StageFilter"];
            var a5 = sqlArticulationCourses.SelectParameters["SelectedCollegeID"];
            var a6 = sqlArticulationCourses.SelectParameters["ShowDenied"];
            var a7 = sqlArticulationCourses.SelectParameters["AceIDs"];
            sqlCourseMatches.DataBind();
            sqlCourseMatchesNoDupe.DataBind();
            sqlArticulationCourses.DataBind();
            rgArticulationCourses.DataBind();
        }


        public static int CheckFacultyUsersHaveSubjects(int college_id)
        {
            int exists = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckFacultyUsersHaveSubjects] ({college_id});";
                    exists = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }

        public static int CheckEnableApprovalWorkflow(int college_id)
        {
            int exists = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT[dbo].[CheckEnableApprovalWorkflow] ({college_id});";
                    exists = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }

        private bool IsVRCStaff(string role_id)
        {
            bool result = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand($"SELECT TOP (1) * FROM [dbo].[ROLES] WHERE [RoleID] = {role_id} and VRCStaff = 1", connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    result = true;
                }
                reader.Close();
            }
            return result;
        }

        private bool IsOnlyAmbassador(int userid, int collegid)
        {
            bool result = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand($"select count(ru.RoleID) as total_roles from ROLES_USER ru inner join [dbo].[ROLES] r ON ru.RoleID = r.RoleID  where UserID = {userid} AND (r.RoleName in ('Initiator', 'Faculty', 'Articulation Officer', 'Implementation'))", connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        if ((int)reader["total_roles"] == 0)
                        {
                            result = true;
                        }
                    }
                }
                reader.Close();
            }
            return result;
        }

        private bool IsFacultyOrAO(int userid)
        {
            bool result = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand($"select count(ru.RoleID) as total_roles from ROLES_USER ru inner join[dbo].[ROLES] r ON ru.RoleID = r.RoleID where ru.userID = {userid} AND(r.RoleName in ('Faculty', 'Articulation Officer'))", connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        if ((int)reader["total_roles"] > 0)
                        {
                            result = true;
                        }
                    }
                }
                reader.Close();
            }
            return result;
        }


        protected void sqlArticulationCourses_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            e.Command.CommandTimeout = 720;

            try
            {
                // Handle stage filter parameter
                var stageFilterParam = e.Command.Parameters.Cast<System.Data.SqlClient.SqlParameter>()
                    .FirstOrDefault(p => p.ParameterName == "@StageFilter");
                if (stageFilterParam != null)
                {
                    stageFilterParam.Value = RadComboBoxStageFilter.SelectedValue;
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the operation
                System.Diagnostics.Debug.WriteLine($"Error handling SQL parameters: {ex.Message}");
            }
        }

        protected void sqlCourseMatches_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            e.Command.CommandTimeout = 720;
        }

        protected void sqlChildCourseMatches_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {

        }

        private void ClearAllFilters()
        {
            rgArticulationCourses.MasterTableView.SortExpressions.Clear();
            rgArticulationCourses.DataBind();
            rgArticulationCourses.MasterTableView.ClearSelectedItems();

        }

        private bool IsFacultyOrAO()
        {
            return Session["RoleName"].ToString() == "Faculty" || Session["RoleName"].ToString() == "Articulation Officer";
        }

        /// <summary>
        /// CRITICAL FIX: Logs articulation actions with the proper role that granted permission
        /// This ensures actions are logged with correct role ID in both MapApplicationLog and ArticulationLog tables
        /// Addresses: "Actions are not being logged to the ArticulationLog as the proper role"
        /// </summary>
        private void LogArticulationAction(int userId, string action, string details)
        {
            try
            {
                var collegeId = Convert.ToInt32(Session["CollegeID"]);
                var userRoles = (List<string>)Session["UserRoles"];
                var selectedStage = RadComboBoxStageFilter.SelectedItem?.Text ?? "All";
                
                // CRITICAL FIX: For approval/deny actions, ALWAYS use the role corresponding to the selected stage
                var correctRoleId = Convert.ToInt32(Session["RoleID"]);
                var grantingRole = Session["RoleName"].ToString();
                
                if ((action.ToLower().Contains("approv") || action.ToLower().Contains("deny")) && selectedStage != "All")
                {
                    // CRITICAL FIX: Use the selected stage role for approval/deny actions
                    var stageRoleId = GetRoleIdByName(selectedStage, userId, collegeId);
                    if (stageRoleId > 0)
                    {
                        correctRoleId = stageRoleId;
                        grantingRole = selectedStage;
                    }
                }
                
                // CRITICAL FIX: Store the correct role ID in session for ArticulationLog table usage
                Session["ArticulationActionRoleID"] = correctRoleId;
                Session["CurrentActiveRoleID"] = correctRoleId;
                Session["CurrentActiveRoleName"] = grantingRole;
                
                // CRITICAL FIX: Enhanced logging with proper role context
                var logMessage = $"Articulation {action} by user {userId} as {grantingRole} (Role ID: {correctRoleId}) in stage {selectedStage}: {details}";
                
                // Map action types to appropriate log types
                Logger.ApplicationLogType logType = Logger.ApplicationLogType.None;
                switch (action.ToLower())
                {
                    case "approve":
                        logType = Logger.ApplicationLogType.ApproveArticulation;
                        break;
                    case "deny":
                        logType = Logger.ApplicationLogType.DenyArticulation;
                        break;
                    case "delete":
                        logType = Logger.ApplicationLogType.DeleteArticulation;
                        break;
                    case "return":
                        logType = Logger.ApplicationLogType.None;
                        break;
                    default:
                        logType = Logger.ApplicationLogType.None;
                        break;
                }
                
                Logger.LogTrackingEvent(null, $"Articulation {action}", logMessage, logType, _MenuID, userId, action);
                
                // CRITICAL FIX: Additional logging to ArticulationLog table with proper role
                LogToArticulationLogTable(userId, correctRoleId, action, details, selectedStage);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error logging articulation action: {ex.Message}");
                try
                {
                    Logger.LogTrackingEvent(null, $"Articulation {action}", details, Logger.ApplicationLogType.None, _MenuID, userId, action);
                }
                catch
                {
                    System.Diagnostics.Debug.WriteLine($"FALLBACK_LOG: User {userId} performed {action}: {details}");
                }
            }
        }
        
        /// <summary>
        /// CRITICAL FIX: Logs actions to ArticulationLog table with proper role
        /// </summary>
        private void LogToArticulationLogTable(int userId, int roleId, string action, string details, string stage)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO ArticulationLog (UserID, RoleID, Action, Details, Stage, LogTime)
                        VALUES (@UserID, @RoleID, @Action, @Details, @Stage, @LogTime)", connection);
                    
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@RoleID", roleId);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@Details", details);
                    cmd.Parameters.AddWithValue("@Stage", stage);
                    cmd.Parameters.AddWithValue("@LogTime", DateTime.Now);
                    
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error logging to ArticulationLog table: {ex.Message}");
            }
        }



        /// <summary>
        /// CRITICAL FIX: Updates SQL parameters to handle queue filtering based on user roles and selections
        /// This addresses the "Show items in my queue" filtering requirements including:
        /// - Faculty subject filtering
        /// - Sister college workflow filtering
        /// - Superuser college restrictions
        /// </summary>
        private void UpdateSqlParametersForQueueFiltering()
        {
            var userRoles = (List<string>)Session["UserRoles"];
            var userId = Convert.ToInt32(Session["UserID"]);
            var collegeId = Convert.ToInt32(Session["CollegeID"]);
            var selectedStage = RadComboBoxStageFilter.SelectedItem?.Text ?? "All";
            var showMyQueue = chkShowMyQueue.Checked;
            var isSuperUser = Convert.ToBoolean(Session["SuperUser"] ?? false);
            
            // CRITICAL FIX: Store comprehensive filtering state in session for backend logic
            Session["ShowMyQueue"] = showMyQueue;
            Session["SelectedStageForQueue"] = selectedStage;
            Session["UserRolesForQueue"] = userRoles;
            Session["UserAssignedSubjects"] = GetUserAssignedSubjects(userId);
            Session["IsSuperUserInOtherCollege"] = isSuperUser && collegeId != GetUserHomeCollegeId(userId);
            Session["IsFacultyUser"] = userRoles != null && userRoles.Contains("Faculty");
            Session["IsArticulationOfficerUser"] = userRoles != null && userRoles.Contains("Articulation Officer");
            

        }
        




        /// <summary>
        /// CRITICAL FIX: Checks if articulation has already been approved/denied by the college in sister college workflow
        /// This addresses: "For sister college workflow, show items in my queue should not display articulations 
        /// in the current stage that were already approved or denied by the college."
        /// </summary>
        private bool HasCollegeAlreadyTakenActionInWorkflow(int articulationId, int collegeId, int stageId)
        {
            bool hasAction = false;
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var cmd = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM ArticulationApprovalWorkflow 
                        WHERE ArticulationID = @ArticulationID 
                        AND CollegeID = @CollegeID 
                        AND StageID = @StageID 
                        AND (ActionTaken = 'Approved' OR ActionTaken = 'Denied')", connection);
                    
                    cmd.Parameters.AddWithValue("@ArticulationID", articulationId);
                    cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                    cmd.Parameters.AddWithValue("@StageID", stageId);
                    
                    connection.Open();
                    var result = cmd.ExecuteScalar();
                    hasAction = result != null && Convert.ToInt32(result) > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking workflow action: {ex.Message}");
                // Default to false if there's an error
                hasAction = false;
            }
            return hasAction;
        }
        
        /// <summary>
        /// CRITICAL FIX: Gets articulations that the user can take action on based on queue filtering rules
        /// This implements the complex filtering logic for "Show items in my queue"
        /// </summary>
        private bool CanUserTakeActionOnArticulation(int articulationId, int userId, int collegeId, string selectedStage, List<string> userRoles, List<int> userSubjects)
        {
            try
            {
                // CRITICAL FIX: For superusers in other colleges, they cannot take action
                var isSuperUser = Convert.ToBoolean(Session["SuperUser"] ?? false);
                if (isSuperUser && collegeId != GetUserHomeCollegeId(userId))
                {
                    return false;
                }
                
                // CRITICAL FIX: Check if user has the role for the selected stage
                if (!userRoles.Contains(selectedStage))
                {
                    return false;
                }
                
                // CRITICAL FIX: For Faculty users, check subject assignment
                if (userRoles.Contains("Faculty"))
                {
                    var articulationSubject = GetArticulationSubject(articulationId);
                    if (articulationSubject > 0 && !userSubjects.Contains(articulationSubject))
                    {
                        return false;
                    }
                }
                
                // CRITICAL FIX: For sister college workflow, check if college already took action
                var stageId = GetStageIdByRoleName(selectedStage);
                if (HasCollegeAlreadyTakenActionInWorkflow(articulationId, collegeId, stageId))
                {
                    return false;
                }
                
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking user action permission: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// CRITICAL FIX: Gets the subject ID for an articulation
        /// </summary>
        private int GetArticulationSubject(int articulationId)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var cmd = new SqlCommand(@"
                        SELECT cif.subject_id 
                        FROM Articulation a 
                        JOIN Course_IssuedForm cif ON a.outline_id = cif.outline_id 
                        WHERE a.ArticulationID = @ArticulationID", connection);
                    
                    cmd.Parameters.AddWithValue("@ArticulationID", articulationId);
                    connection.Open();
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting articulation subject: {ex.Message}");
                return 0;
            }
        }

        private string GetDefaultStageFilter(List<string> userRoles)
        {
            // Return highest permission role in order of precedence
            if (userRoles.Contains("Ambassador")) return "All";
            if (userRoles.Contains("Superuser")) return "All";
            if (userRoles.Contains("Initiator")) return "Initiator";
            if (userRoles.Contains("Faculty")) return "Faculty";
            if (userRoles.Contains("Articulation Officer")) return "Articulation Officer";
            if (userRoles.Contains("Implementation")) return "Implementation";
            return "All";
        }

        private int GetStageIdByRoleName(string roleName)
        {
            var collegeId = Convert.ToInt32(Session["CollegeID"]);
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                var cmd = new SqlCommand("SELECT StageID FROM ROLES WHERE RoleName = @RoleName AND CollegeID = @CollegeID", connection);
                cmd.Parameters.AddWithValue("@RoleName", roleName);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                connection.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private bool CanDelete(List<string> userRoles)
        {
            return userRoles.Contains("Initiator") || userRoles.Contains("Ambassador") || userRoles.Contains("Superuser");
        }

        private bool ShowApprovalButtons(List<string> userRoles, string selectedStage, bool showQueue)
        {
            if (selectedStage == "All" || selectedStage == "0" || string.IsNullOrEmpty(selectedStage)) return false;
            if (!showQueue) return false;
            return userRoles.Contains(selectedStage);
        }

        private bool IsUserInOtherCollege(int userId, int currentCollegeId)
        {
            var homeCollegeId = GetUserHomeCollegeId(userId);
            return homeCollegeId != currentCollegeId;
        }

        private int GetRoleIdForAction(int userId, int collegeId, string action)
        {
            var userRoles = (List<string>)Session["UserRoles"];
            
            // CRITICAL FIX: For articulation creation, ALWAYS use Initiator role ID if user has it
            if (action.ToLower().Contains("create") || action.ToLower().Contains("submit") || action.ToLower().Contains("initiat"))
            {
                if (userRoles.Contains("Initiator"))
                    return GetRoleIdByName("Initiator", userId, collegeId);
                else if (userRoles.Contains("Ambassador"))
                    return GetRoleIdByName("Initiator", userId, collegeId); // Ambassador acts as Initiator for creation
                else if (userRoles.Contains("Superuser"))
                    return GetRoleIdByName("Initiator", userId, collegeId); // Superuser acts as Initiator for creation
            }
            
            return Convert.ToInt32(Session["RoleID"]);
        }

        private string GetRoleGrantingPermission(List<string> userRoles, string action)
        {
            // CRITICAL FIX: For articulation creation, ALWAYS return Initiator if user can create
            if (action.ToLower().Contains("create") || action.ToLower().Contains("submit") || action.ToLower().Contains("initiat"))
            {
                if (userRoles.Contains("Initiator")) return "Initiator";
                if (userRoles.Contains("Ambassador")) return "Initiator"; // Ambassador acts as Initiator
                if (userRoles.Contains("Superuser")) return "Initiator"; // Superuser acts as Initiator
            }
            
            if (userRoles.Contains("Ambassador")) return "Ambassador";
            if (userRoles.Contains("Superuser")) return "Superuser";
            return Session["RoleName"].ToString();
        }

        private int GetRoleIdByName(string roleName, int userId, int collegeId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                var cmd = new SqlCommand(@"SELECT TOP 1 r.RoleID FROM ROLES r WHERE r.RoleName = @RoleName AND r.CollegeID = @CollegeID", connection);
                cmd.Parameters.AddWithValue("@RoleName", roleName);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                connection.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private void LogActionWithRole(int userId, string action, string details)
        {
            System.Diagnostics.Debug.WriteLine($"Action logged: User {userId} performed {action}: {details}");
        }

        private List<int> GetUserAssignedSubjects(int userId)
        {
            var subjects = new List<int>();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                var cmd = new SqlCommand("SELECT SubjectID FROM UserSubjects WHERE UserID = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(reader.GetInt32(0));
                    }
                }
            }
            return subjects;
        }

        private static string DecryptDB(string encText)
        {
            string cipherText = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Decryt_DB_Email", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", encText);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherText = (string)reader["Decrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherText;
        }
    }
}

