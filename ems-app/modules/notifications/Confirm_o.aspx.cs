using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Excel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.DynamicData;
using System.Web.Security;
using ems_app.Controllers;
using ems_app.Common.infrastructure;



namespace ems_app.modules.notifications
{
    public partial class Confirm_o : System.Web.UI.Page
    {
        Dictionary<int, int> articulations = new Dictionary<int, int>();
        NORCODataContext norco_db = new NORCODataContext();
        public static string hvTrd = "";
        public static string dttHvTrd = "";

        public static string valAceID = "";
        public static int ExhibitID = 0;
        public static int CriteriaID = 0;


        public static DataTable GetMessage(int message_id)
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetMessage", conn);
                cmd.Parameters.Add("@MessageID", SqlDbType.Int).Value = message_id;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }
            return myDataTable;
        }

        public static DataTable GetUserDataByID(int user_id)
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetUserDataByID", conn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = user_id;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }
            return myDataTable;
        }

        private string GetSecondaryRole(int userid, int mess_id)
        {
            string result = "";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlQuery = $"SELECT a.RoleID, a.UserID, RoleUserID, DefaultRole, R.RoleID as 'roleid', R.RoleName as 'rolename', DefaultUrl, SendArticulations, ReviewArticulations, ReviewArticulationUrl, isAdministrator, iconClass, R.collegeID, ApplicationID, isArticulationOfficer, AssessmentsBySubject, SyllabusBySubject, RoleDescription, VRCStaff, S.[Order] FROM ROLES_USER a LEFT OUTER JOIN ROLES R ON A.RoleID = R.RoleID INNER JOIN Stages s ON s.RoleId = r.RoleID WHERE A.UserID = {userid} AND R.collegeID = {Convert.ToInt32(Session["CollegeID"])} AND (R.RoleName = (select RoleName from TBLUSERS u inner join ROLES r ON u.RoleID = r.RoleID where u.UserID = {userid}) OR R.RoleID = (select ToRoleID from [Messages] m where m.MessageID = {mess_id}))";
                SqlCommand command = new SqlCommand(sqlQuery, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = reader["roleid"].ToString() + "|" + (string)reader["rolename"];
                    }
                }
                reader.Close();
            }
            return result;
        }

        private string GetCourseTitle(int outline_id)
        {
            string result = "";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand(@"
               select
                CASE 
	                WHEN CHARINDEX(CONCAT(sub.subject, ' ', CIF.course_number + '–'), CIF.course_title) > 0 THEN REPLACE(CIF.course_title, sub.subject + ' '+ CIF.course_number + '–' , '')
	                ELSE  CIF.course_title
                END AS course_title
                FROM Course_IssuedForm CIF 
                INNER JOIN tblSubjects sub
                ON CIF.subject_id = SUB.subject_id
                 WHERE CIF.outline_id = @OutlineId
            ", connection);
                command.Parameters.AddWithValue("@OutlineId", outline_id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = reader["course_title"].ToString();
                    }
                }
                reader.Close();
            }
            return result;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string MessageID = DecryptDB(Request["MessageID"]);
                string Action = DecryptDB(Request["Action"]);
                string AceID = DecryptDB(Request["AceID"]);
                string TeamRevd = DecryptDB(Request["TeamRevd"]);
                string ActionTaken = DecryptDB(Request["ActionTaken"]);
                string Criteria = DecryptDB(Request["Criteria"]);

                var subject = "";
                var course_number = "";


                if (!IsPostBack)
                {
                    var user_data = GetSecondaryRole(Convert.ToInt32(Session["UserID"]), Convert.ToInt32(MessageID));
                    var parts = user_data.Split('|');
                    int roleId = 0;
                    string rolename = "";

                    if (!string.IsNullOrEmpty(user_data) && user_data.Contains('|'))
                    {
                        roleId = Convert.ToInt32(parts[0]);
                        rolename = (string)parts[1];
                    }

                    Session["RoleID"] = roleId;
                    Session["RoleName"] = rolename;

                    if (GlobalUtil.CheckMultipleRoleIsFaculty(Convert.ToInt32(Session["UserID"])) == 1)
                    {
                        Session["reviewArticulations"] = "true";
                    }
                    else
                    {
                        Session["reviewArticulations"] = "false";
                    }

                    var authUser = norco_db.ValidateUser(DecryptDB(Request["AceID"]), DecryptDB(Request["TeamRevd"]));
                    if (authUser.Count() != 0)
                    {
                        var userData = norco_db.GetUserDataByUserName(DecryptDB(Request["AceID"]), 1);
                        foreach (GetUserDataByUserNameResult p in userData)
                        {
                            Session["UserID"] = p.UserID;
                            Session["LastName"] = p.LastName;
                            Session["FirstName"] = p.FirstName;
                            Session["UserName"] = p.UserName;
                            Session["CollegeID"] = p.CollegeID;
                            Session["College"] = p.College;
                            //Session["RoleID"] = p.RoleID;
                            //Session["RoleName"] = p.RoleName;
                            //Session["RoleID"] = roleId;
                            //Session["RoleName"] = rolename;

                            Session["StyleSheet"] = p.StyleSheet;
                            Session["isAdministrator"] = p.isAdministrator;
                            Session["reviewArticulations"] = p.reviewArticulations;
                            Session["isArticulationOfficer"] = p.isArticulationOfficer;
                            Session["PendingDataIntake"] = p.PendingDataIntake;
                            Session["UserStageID"] = norco_db.GetStageIDByRoleId(p.CollegeID, p.RoleID);
                            Session["CollegeLogo"] = p.CollegeLogo;
                            Session["OnBoarding"] = p.Welcome.ToString();
                            Session["SuperUser"] = p.SuperUser;
                            Session["DistrictAdministrator"] = p.DistrictAdministrator;
                            FormsAuthentication.SetAuthCookie(p.UserName, false);
                        }
                    }
                    //if (Decrypt(Request["ActionTaken"]) != "CriteriaPackage")
                    //{
                    //    LeftPane.Visible = false;
                    //    rgFacultyReviewArticulations.MasterTableView.GetColumn("subject").Display = true;
                    //    rgFacultyReviewArticulations.MasterTableView.GetColumn("course_number").Display = true;
                    //    rgFacultyReviewArticulations.MasterTableView.GetColumn("course_title").Display = true;
                    //}

                    DataTable messages = GetMessage(Convert.ToInt32(DecryptDB(Request["MessageID"])));
                    if (messages != null)
                    {
                        if (messages.Rows.Count > 0)
                        {
                            foreach (DataRow row in messages.Rows)
                            {
                                hfOutlineID.Value = row["outline_id"].ToString();
                                hfArticulations.Value = row["Articulations"].ToString();
                                hfUserID.Value = row["ToUserID"].ToString();
                                hvFromUserCollegeID.Value = row["FromUserCollegeID"].ToString();

                                txtACriteria.Value = Criteria;
                                lblCriteria2.InnerText = Criteria;

                                Session["FromUserID"] = row["FromUserID"].ToString();
                                Session["RoleID"] = row["ToRoleID"].ToString();
                                Session["RoleName"] = row["rolename"].ToString();

                                var course_info = norco_db.GetCourseInformation(Convert.ToInt32(row["outline_id"]));
                                foreach (GetCourseInformationResult course in course_info)
                                {
                                    subject = course.subject;
                                    course_number = course.course_number;
                                    Session["Department_Name"] = course.department_id;
                                }

                                string course0 = subject + " " + course_number;

                                lblCourse.InnerText = course0 + " - " + GetCourseTitle(Int32.Parse(row["outline_id"].ToString())).Trim();
                                txtATitle.Value = course0 + " - " + GetCourseTitle(Int32.Parse(row["outline_id"].ToString())).Trim();


                            }
                        }
                    }
                    DataTable user = GetUserDataByID(Convert.ToInt32(hfUserID.Value));
                    if (user != null)
                    {
                        if (user.Rows.Count > 0)
                        {
                            foreach (DataRow row in user.Rows)
                            {
                                hvUserName.Value = row["UserName"].ToString();
                                var codRol = Convert.ToInt32(row["RoleID"].ToString());
                                hvUserStage.Value = norco_db.GetStageIDByRoleId(Convert.ToInt32(row["CollegeID"].ToString()), roleId).ToString();
                                hvCollegeID.Value = row["CollegeID"].ToString();
                                Session["AOName"] = row["FirstName"].ToString().Trim() + " " + row["LastName"].ToString().Trim();
                            }
                        }
                    }
                    hvFirstStage.Value = norco_db.GetMinimumStageId(Convert.ToInt32(hvCollegeID.Value)).ToString();
                    hvLastStage.Value = norco_db.GetMaximumStageId(Convert.ToInt32(hvCollegeID.Value)).ToString();
                    lConfirmText.Visible = false;
                    //msgDeny.Visible = false;
                    //rtbNotes.Visible = false;

                    //if (Decrypt(Request["Action"]) != "View")
                    //{

                    rgFacultyReviewArticulations.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
                    switch (DecryptDB(Request["Action"]))
                    {
                        case "Approve":
                            lConfirmText.Text = "The approval of the selected credit recommendation articulation(s) has been performed successfuly.";
                            setPopupValues("Approved");
                            Logger.LogTrackingEvent(null,
                                     "Approve Articulations",
                                     $"ArticulationID= {hfArticulations.Value}, MessageID= {MessageID}",
                                     Logger.ApplicationLogType.ApproveArticulation,
                                     0,
                                     Int32.Parse(Session["UserID"].ToString()),
                                     "Approve Articulations");
                            break;
                        case "Deny":
                            lConfirmText.Text = "The denial of the selected credit recommendation articulation(s) has been performed successfuly.";
                            setPopupValues("Denied");
                            Logger.LogTrackingEvent(null,
                                     "Denied Articulations",
                                     $"ArticulationID= {hfArticulations.Value}, MessageID= {MessageID}",
                                     Logger.ApplicationLogType.DenyArticulation,
                                     0,
                                     Int32.Parse(Session["UserID"].ToString()),
                                     "Deny Articulations");
                            break;
                        default:
                            Logger.LogTrackingEvent(null,
                             "ViewDetails Articulation",
                             $"ArticulationID= {hfArticulations.Value}, MessageID= {MessageID}",
                             Logger.ApplicationLogType.ViewDetailsArticulation,
                             0,
                             Int32.Parse(Session["UserID"].ToString()),
                             "ViewDetails Articulation");
                            break;
                    }
                    //rtbNotes.Visible = true;
                    //if (DecryptDB(Request["Action"]) != "View")
                    //{
                    //    rbAction.Text = DecryptDB(Request["Action"]);
                    //}
                    //else
                    //{
                    //    rbAction.Text = "Approve";
                    //}
                    lConfirmText.Visible = false;
                    //}
                    rbAction.Text = "Approve";
                    rbDeny.Text = "Deny";

                }
                else
                {
                    Session["actionTaken"] = "";
                }

                if (IsSisterDistrictCollege())
                {
                    hiddenFieldTrue.Value = "true";
                }
                else
                {
                    //dcNotes.Visible = false;
                }

                rgFacultyReviewArticulations.DataBind();
                int total_rows = rgFacultyReviewArticulations.MasterTableView.Items.Count;
                if (total_rows.ToString() == hvDisabledArticulationsCount.Value || Convert.ToInt32(Session["TotalDenied"]) > 0)
                {
                    //ShowApproveAndDenyButtons(false);
                    lblResult.InnerText = $"was {(Convert.ToInt32(Session["TotalDenied"]) > 0 ? "Denied" : "Approved")}";
                    //msgDeny.Visible = true;
                }
                else
                {
                    lblResult.InnerText = "is Pending.";
                }

                populateNotesAndDocuments(subject, course_number, Criteria);
                LoadArticulationByMessageID(Convert.ToInt32(MessageID));

                // for ADOPT use only - Check stage articulation with stage user role
                var (idArticulation, outline) = GetArticulationByMessageID(Convert.ToInt32(MessageID));
                var (articulationStage, stageOrder) = GetArticulationByID(idArticulation);
                var stageOrderByRoleId = norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"]));
                bool showButtonsAction = true;
                if (stageOrderByRoleId != 0 && stageOrder != 0)
                {
                    showButtonsAction = (stageOrderByRoleId == stageOrder);
                }

                //2/1/1974 12:00:00
                //string formattedDate = DateTime.Parse(hvTrd).ToString("yyyy-dd-MM HH:mm:ss");
                //string formattedDate = DateTime.Parse(hvTrd).ToString("M/d/yyyy HH:mm:ss");
                DateTime parsedDate = DateTime.Parse(dttHvTrd);
                bool existNotes = (bool)norco_db.CheckArticulationExistOtherColleges(Convert.ToInt32(Session["CollegeID"]), subject, course_number, valAceID, parsedDate);
                if (existNotes)
                {
                    OtherCollegesNotes.Subject = subject;
                    OtherCollegesNotes.CourseNumber = course_number;
                    OtherCollegesNotes.ExhibitID = ExhibitID.ToString();
                    OtherCollegesNotes.CriteriaID = CriteriaID.ToString();
                    OtherCollegesNotes.CollegeID = Convert.ToInt32(hvCollegeID.Value);
                    pnlOtherCollegesNotes.Visible = true;
                }

                if (IsSisterDistrictCollege())
                {
                    HandleSisterDistrictCollegeActions(Action, ActionTaken, Convert.ToInt32(MessageID), Convert.ToInt32(hvCollegeID.Value));
                }
                else
                {
                    if (!IsApproveAnotherUserSameCollege(Convert.ToInt32(MessageID)))
                    {
                        switch (Action)
                        {
                            case "View":
                                ShowApproveAndDenyButtons(true);
                                break;
                            case "Approve":
                                rbDeny.Visible = false;
                                SimulateButtonClick("MoveForward");
                                break;
                            case "Deny":
                                rbAction.Visible = false;
                                SimulateButtonClick("Denied");
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        lblResult.InnerText = " is in progress.";
                        if (Session["status"] == "Denied" && Session["actionTaken"] == "taken")
                        {
                            lblResult.InnerText = " was Denied.";
                        }
                        if (Session["status"] == "Approved" && Session["actionTaken"] == "taken")
                        {
                            lblResult.InnerText = " was Approved.";
                        }
                        ShowApproveAndDenyButtons(false);

                        if (Session["RoleName"].ToString() == "Initiator" && ActionTaken == "Adopt") // for ADOPT use only
                        {
                            ShowApproveAndDenyButtons(showButtonsAction);
                        }
                    }
                    if (IsADeniedByAnotherUserSameCollege(Convert.ToInt32(MessageID), Convert.ToInt32(hvCollegeID.Value)))
                    {
                        rbAction.Visible = false;
                        if (Session["status"] != "Denied" && Session["actionTaken"] == "taken")
                        {
                            SimulateButtonClick("Denied");
                        }
                        ViewState["status"] = "Denied";
                        ShowApproveAndDenyButtons(false);
                    }
                }


                if (Session["actionTaken"] != null)
                {
                    if (Session["actionTaken"].ToString() == "taken")
                    {
                        var url = "/modules/popups/ArticulationConfirmation.aspx";
                        //SET RESULT TEXT FOR PRINT PREVIEW
                        if (Action == "Approve")
                        {
                            lblResult.InnerText = "was Approved.";
                        }
                        if (Action == "Deny")
                        {
                            lblResult.InnerText = "was Denied.";
                        }
                        RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, 500, 350));
                        Session["actionTaken"] = "";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading Confirm_o Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private bool ItHasAlreadyBeenDenied(int messageID)
        {

            return true;
        }

        private void SimulateButtonClick(string commandName)
        {
            GridItem dummyItem = null;
            var commandSource = new Button();
            CommandEventArgs commandEventArgs = new CommandEventArgs(commandName, null);
            GridCommandEventArgs args = new GridCommandEventArgs(dummyItem, commandSource, commandEventArgs);
            rgFacultyReviewArticulations_ItemCommand(rgFacultyReviewArticulations, args);
        }

        private void LoadArticulationByMessageID(int messageId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("GetArticulationByMessageID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MessageID", messageId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            valAceID = reader["AceID"] as string;
                            ExhibitID = Convert.ToInt32(reader["ExhibitID"]);
                            CriteriaID = Convert.ToInt32(reader["CriteriaID"]);
                            dttHvTrd = ((DateTime)reader["TeamRevd"]).ToString("yyyy-MM-dd HH:mm:ss");

                        }
                    }
                }
            }
        }

        private (int id, int outline_id) GetArticulationByMessageID(int messageId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("GetArticulationByMessageID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MessageID", messageId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                Convert.ToInt32(reader["id"]),
                                Convert.ToInt32(reader["outline_id"])
                            );
                        }
                    }
                }
            }

            return (0, 0);
        }

        private (int articulationStage, int stageOrder) GetArticulationByID(int Id)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("GetArticulationByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArticulationID", Id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                Convert.ToInt32(reader["ArticulationStage"]),
                                Convert.ToInt32(reader["Order"])
                            );
                        }
                    }
                }
            }

            return (0, 0);
        }

        private bool IsApproveAnotherUserSameCollege(int messageID)
        {
            bool res = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlCheckMessageActionTaken = "SELECT dbo.CheckMessageActionTaken(@MessageId)";
                SqlCommand command = new SqlCommand(sqlCheckMessageActionTaken, connection);
                command.Parameters.AddWithValue("@MessageId", messageID);
                connection.Open();
                res = (bool)command.ExecuteScalar();
            }
            return res;
        }
        private bool IsADeniedByAnotherUserSameCollege(int messageID, int collegeID)
        {
            int result = 0;
            bool res = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlUserInStage = $"select count(m.MessageID) as count_id from [Messages] m where Articulations = (SELECT STRING_AGG(id, ', ') AS ids FROM Articulation WHERE Combined = (select DISTINCT m.CriteriaPackageId from [Messages] m where m.MessageID = {messageID}) and CollegeID = {collegeID}) AND m.ActionTaken = 'Denied'";
                SqlCommand command = new SqlCommand(sqlUserInStage, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = (int)reader["count_id"];
                    }
                }
                reader.Close();
            }
            if (result > 0)
            {
                res = true;
            }
            return res;
        }
        private bool IsSisterDistrictCollege()
        {
            int result = 0;
            bool res = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlUserInStage = $"select D.DistrictID, COUNT(D.DistrictID) as 'TotalColleges' from tblDistrictCollege D join LookupColleges C ON D.CollegeID = C.CollegeID where C.SharedCurriculum = 1 AND D.DistrictID in (select DistrictID from tblDistrictCollege where CollegeID = {hvCollegeID.Value}) group by D.DistrictID";
                SqlCommand command = new SqlCommand(sqlUserInStage, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = (int)reader["TotalColleges"];
                    }
                }
                reader.Close();
            }
            if (result > 1)
            {
                res = true;
            }
            return res;
        }

        private void populateNotesAndDocuments(string hvSubject, string hvCourseNumber, string Criteria)
        {
            if (rgFacultyReviewArticulations.Items.Count > 0)
            {
                string dtTeamRevd = rgFacultyReviewArticulations.Items[0]["TeamRevd"].Text;
                hvTrd = dtTeamRevd;

                txtAInitiatorNotes.InnerText = rgFacultyReviewArticulations.Items[0]["Notes"].Text;
                txtAFacultyNotes.InnerText = rgFacultyReviewArticulations.Items[0]["Justification"].Text;
                txtAAONotes.InnerText = rgFacultyReviewArticulations.Items[0]["ArticulationOfficerNotes"].Text;
            }
            //rgNotes.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
            //rgNotes.DataBind();

            string ArticulationsID = "";
            string ArticulationIDs = "";
            foreach (GridDataItem item in rgFacultyReviewArticulations.Items)
            {
                ArticulationsID = ArticulationsID + item["ArticulationID"].Text + ",";
                ArticulationIDs = ArticulationIDs + item["id"].Text + ",";
                break;
            }

            hfArticulationsID.Value = ArticulationsID == "" ? "" : ArticulationsID.Substring(0, ArticulationsID.Length - 1);
            hfArticulationIDs.Value = ArticulationIDs == "" ? "" : ArticulationIDs.Substring(0, ArticulationIDs.Length - 1);

            rgArticulationDocs.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
            rgArticulationDocs.DataBind();


        }
        protected void rgFacultyReviewArticulations_GridCreated(object sender, EventArgs e)
        {
            RadGrid grid = sender as RadGrid;
            if (grid != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "markAllCheckboxes", "markAllCheckboxes();", true);
            }
        }
        protected void rgArticulationDocs_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                GridDataItem viewItem = e.Item as GridDataItem;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", $"window.open('/modules/popups/ConfirmDownload.aspx?ID={viewItem["id"].Text}&IsArticulation=true');", true);
            }
        }

        protected void rgFacultyReviewArticulations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (grid.Items.Count > 0)
            {
                foreach (GridDataItem item in grid.Items)
                {
                    item.Selected = true;
                }
            }
            try
            {
                var user_stage_id = Convert.ToInt32(hvUserStage.Value);
                var user_name = hvUserName.Value;
                var user_id = Convert.ToInt32(hfUserID.Value);
                var college_id = Convert.ToInt32(hvCollegeID.Value);

                if (e.CommandName == "MoveForward" || e.CommandName == "Return" || e.CommandName == "Denied" || e.CommandName == "Archive" || e.CommandName == "Adopt")
                {
                    //foreach (GridDataItem item in grid.Items)
                    //{
                    //    articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                    //}

                    DataView dv = (DataView)sqlFacultyReviewArticulations.Select(DataSourceSelectArguments.Empty);
                    DataTable dt = dv.ToTable();

                    foreach (DataRow row in dt.Rows)
                    {
                        articulations.Add(Convert.ToInt32(row["id"].ToString()), 0);
                    }

                    Session["articulationList"] = articulations;
                    switch (e.CommandName)
                    {
                        case "MoveForward":
                            NotifyPopup("MoveForward", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 1000, 700);
                            break;
                        case "Return":
                            NotifyPopup("Return", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 1000, 700);
                            break;
                        case "Denied":
                            NotifyPopup("Denied", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 800, 600);
                            break;
                        case "Archive":
                            NotifyPopup("Archive", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 1000, 700);
                            break;
                        case "Adopt":
                            ConfirmAdopt(string.Join(", ", articulations.Select(art => art.Key)), user_id, college_id, 1000, 700);
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Faculty review articulation Item Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);

                DisplayMessage(true, ex.ToString());
            }
        }
        protected void rgFacultyReviewArticulations_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try { 
                lblMessages.InnerHtml = "<i class='fa fa-exclamation - triangle' aria-hidden='true'></i> ";
                lblMessages.InnerHtml = string.Concat(lblMessages.InnerHtml, string.Format("Note: the disabled (grey out) articulations require no action because they are either notifications only or you already took action", hfActionTaken.Value));
                var is_disable = false;

                if (e.Item is GridHeaderItem)
                {
                    GridHeaderItem item = (GridHeaderItem)e.Item;
                    TableCell cell = item["ClientSelectColumn"];
                    cell.CssClass = "MyCssClass";
                }

                RadGrid grid = (RadGrid)sender;

                if (e.Item is GridDataItem)
                {
                    GridDataItem dataItem = (GridDataItem)e.Item;
                    CheckBox checkBox = (CheckBox)dataItem["ClientSelectColumn"].Controls[0];
                    //checkBox.Enabled = false;
                    if (checkBox != null)
                    {
                        checkBox.Enabled = false;
                    }
                }

                if (e.Item is GridDataItem && grid.ID == "rgFacultyReviewArticulations")
                {
                    GridDataItem dataBoundItem = e.Item as GridDataItem;
                    var articulation_stage = dataBoundItem["ArticulationStage"].Text;
                    var exhibitID = dataBoundItem["ExhibitID"].Text;
                    var course_exist = dataBoundItem["CourseExists"].Text;
                    var articulation_exist = dataBoundItem["ArticulationExists"].Text;
                    HyperLink hp = (HyperLink)dataBoundItem.FindControl("hlExhibit");
                    //HyperLink hpAceID = (HyperLink)dataBoundItem.FindControl("hlAceIDExhibit");
                    Label lblAceID = (Label)dataBoundItem.FindControl("lblAceIDExhibit");

                    string textTitle = dataBoundItem["Title"].Text;
                    string textTitleRep = textTitle.Replace('\'', ' ');
                    string Criteria = DecryptDB(Request["Criteria"]);

                    hp.NavigateUrl = $"javascript:showExhibitInfo({exhibitID}, '{Criteria}','{dataBoundItem["CriteriaID"].Text}')";

                    hp.Text = dataBoundItem["Title"].Text;
                    //hpAceID.NavigateUrl = $"javascript:showExhibit('{dataBoundItem["EntityType"].Text}','{dataBoundItem["AceID"].Text}','{dataBoundItem["TeamRevd"].Text}','{dataBoundItem["SelectedCriteria"].Text}','{dataBoundItem["StartDate"].Text}','{dataBoundItem["EndDate"].Text}','{textTitleRep}')";

                    //hpAceID.Text = dataBoundItem["AceID"].Text;
                    lblAceID.Text = dataBoundItem["AceID"].Text;

                    if (hvCollegeID.Value != hvFromUserCollegeID.Value)
                    {
                        if (course_exist == "False" || articulation_exist == "True")
                        {
                            if (!IsSisterDistrictCollege())
                            {
                                CheckBox chkbx = (CheckBox)dataBoundItem["ClientSelectColumn"].Controls[0];
                                chkbx.Enabled = false;
                                dataBoundItem.SelectableMode = GridItemSelectableMode.None;
                                dataBoundItem.ToolTip = "This course either does not exist in your college or the articulation has been already created.";
                                lblMessages.Style.Add("display", "block");
                                is_disable = true;
                            }
                        }
                    }
                    else
                    {
                        if (hvUserStage.Value != articulation_stage)
                        {
                            if (!IsSisterDistrictCollege())
                            {
                                CheckBox chkbx = (CheckBox)dataBoundItem["ClientSelectColumn"].Controls[0];
                                chkbx.Enabled = false;
                                dataBoundItem.SelectableMode = GridItemSelectableMode.None;
                                dataBoundItem.ToolTip = "You have already processed this articulation.";
                                lblMessages.Style.Add("display", "block");
                                is_disable = true;
                            }
                        }
                        else
                        {
                            if (hvCriteriaPackageID.Value != "0")
                            {
                                CheckBox chkbx = (CheckBox)dataBoundItem["ClientSelectColumn"].Controls[0];
                                dataBoundItem.Selected = true;
                                //chkbx.Enabled = false;
                                chkbx.Checked = true;
                            }
                        }
                    }
                    if (is_disable == true)
                    {
                        hvDisabledArticulationsCount.Value = (Convert.ToInt32(hvDisabledArticulationsCount.Value) + 1).ToString();
                    }
                }
                if (e.Item is GridCommandItem && grid.ID == "rgFacultyReviewArticulations")
                {
                    GridCommandItem cmditem = (GridCommandItem)e.Item;
                    RadButton adopt_button = (RadButton)cmditem.FindControl("btnAdopt");
                    RadButton approve_button = (RadButton)cmditem.FindControl("btnMoveForward");
                    RadButton deny_button = (RadButton)cmditem.FindControl("btnDenied");
                    RadButton return_button = (RadButton)cmditem.FindControl("btnReturn");
                    //RadButton archive_button = (RadButton)cmditem.FindControl("btnArchive");

                    string Action = DecryptDB(Request["Action"]);
                    if (Action == "View")
                    {
                        approve_button.Visible = false;
                        deny_button.Visible = false;
                        return_button.Visible = false;
                    }


                    if (hvUserStage.Value == hvFirstStage.Value)
                    {
                        return_button.Visible = false;
                        deny_button.Visible = false;
                    }
                    if (hvUserStage.Value == hvLastStage.Value)
                    {
                        approve_button.Visible = false;
                    }
                    adopt_button.Visible = false;
                    if (hvCollegeID.Value != hvFromUserCollegeID.Value)
                    {
                        adopt_button.Visible = true;
                        return_button.Visible = false;
                        deny_button.Visible = false;
                        approve_button.Visible = false;
                        //archive_button.Visible = false;
                    }
                    if (hvCriteriaPackageID.Value != "0")
                    {
                        adopt_button.Visible = false;
                    }
                }
            }

            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Faculty review articulation Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);

            }
        }

        protected void RadMenu1_ItemClick(object sender, RadMenuEventArgs e)
        {
            int radGridClickedRowIndex;
            radGridClickedRowIndex = Convert.ToInt32(Request.Form["radGridClickedRowIndex"]);
            var user_stage_id = Convert.ToInt32(hvUserStage.Value);
            var user_name = hvUserName.Value;
            var user_id = Convert.ToInt32(hfUserID.Value);
            var college_id = Convert.ToInt32(hvCollegeID.Value);
            var id = Convert.ToInt32(hvID.Value);
            var outline_id = Convert.ToInt32(hvOutlineID.Value);
            var team_revd = Convert.ToDateTime(hvTeamRevd.Value);
            var articulation_type = Convert.ToInt32(hvArticulationType.Value);
            var exhibit_id = Convert.ToInt32(hvExhibitID.Value);
            foreach (GridDataItem item in rgFacultyReviewArticulations.SelectedItems)
            {
                articulations.Add(Convert.ToInt32(item["id"].Text), 0);
            }
            Session["articulationList"] = articulations;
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
                    case "Adopt":
                        ConfirmAdopt(string.Join(", ", articulations.Select(art => art.Key)), user_id, college_id, 800, 600);
                        break;
                    default:
                        //articulations.Add(id,0);
                        NotifyPopup(e.Item.Value, user_stage_id.ToString(), user_name, user_id.ToString(), college_id.ToString(), 1000, 700);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Articulation Menu Selected", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);

                DisplayMessage(true, ex.ToString());
            }
        }
        protected void rgFacultyReviewArticulations_PreRender(object sender, EventArgs e)
        {
            hvDisabledArticulationsCount.Value = "0";
            rgFacultyReviewArticulations.MasterTableView.GetColumn("ArticulationCollege").Visible = false;
            rgFacultyReviewArticulations.MasterTableView.GetColumn("course_title").Visible = true;
            if (hvCollegeID.Value != hvFromUserCollegeID.Value)
            {
                rgFacultyReviewArticulations.MasterTableView.GetColumn("ArticulationCollege").Visible = false;
                rgFacultyReviewArticulations.MasterTableView.GetColumn("course_title").Visible = false;
            }
        }

        private void DisplayMessage(bool isError, string text)
        {
            Label label = (isError) ? this.Label1 : this.Label2;
            label.Text = text;
            RadToolTip1.Show();
        }

        public void NotifyPopup(string action, string user_stage_id, string user_name, string user_id, string college_id, int width, int height)
        {
            //var url = String.Format("/modules/popups/Notify.aspx?Action={0}&UserStageID={1}&UserName={2}&UserID={3}&CollegeID={4}&Notes={5}", action, user_stage_id, user_name, user_id, college_id, rtbNotes.Text);
            var url = String.Format("/modules/popups/Notify.aspx?Action={0}&UserStageID={1}&UserName={2}&UserID={3}&CollegeID={4}&Notes={5}", action, user_stage_id, user_name, user_id, college_id, "");
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, width, height));

        }
        public void ConfirmDeny(string articulation_list, int width, int height)
        {
            var url = String.Format("/modules/popups/ConfirmDenyArticulation.aspx?ArticulationList={0}", articulation_list, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height));
        }
        public void ConfirmAdopt(string articulation_list, int user_id, int college_id, int width, int height)
        {
            var url = String.Format("/modules/popups/ConfirmAdoptArticulation.aspx?ArticulationList={0}&UserID={1}&CollegeID={2}", articulation_list, user_id, college_id, width, height);
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height));
        }

        public void showArticulation(int id, int articulation_type, int outline_id, string AceID, string Title, DateTime TeamRevd, bool isReadOnly, int otherCollegeID, bool adoptArticulation, string collegeName, string modalWindow, int width, int height, int ExhibitID)
        {
            var urlPage = "/modules/popups/AssignOccupationArticulation.aspx";
            var readOnlyParameter = "";
            if (isReadOnly)
            {
                readOnlyParameter = "&isReadOnly=true";
            }
            if (modalWindow.Equals("NewTab"))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("{0}?articulationID={1}&outline_id={2}&AceID={3}&Title={4}&TeamRevd={5}&NewWindow=true{6}&OtherCollegeID={7}&AdoptArticulation={8}&CollegeName={9}", urlPage, id.ToString(), outline_id.ToString(), AceID, Title, TeamRevd.ToString(), readOnlyParameter, otherCollegeID.ToString(), adoptArticulation.ToString(), collegeName.ToString()) + "');", true);
            }
            else
            if (modalWindow.Equals("Popup"))
            {
                var url = String.Format("{0}?articulationID={1}&outline_id={2}&AceID={3}&Title={4}&TeamRevd={5}&NewWindow=true{6}&OtherCollegeID={7}&AdoptArticulation={8}&CollegeName={9}", urlPage, id.ToString(), outline_id.ToString(), AceID, Title, TeamRevd.ToString(), readOnlyParameter, otherCollegeID.ToString(), adoptArticulation.ToString(), collegeName.ToString());
                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, width, height));
            }
        }

        private string Decrypt(string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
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

        protected void rbAction_Click(object sender, EventArgs e)
        {
            try { 
                articulations.Clear();
                if (rgFacultyReviewArticulations.MasterTableView.Items.Count <= 0)
                {
                    DisplayMessage(false, "Select an Articulation.");
                }
                else
                {
                    //foreach (GridDataItem item in rgFacultyReviewArticulations.MasterTableView.Items)
                    //{
                    //    articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                    //}

                    DataView dv = (DataView)sqlFacultyReviewArticulations.Select(DataSourceSelectArguments.Empty);
                    DataTable dt = dv.ToTable();

                    foreach (DataRow row in dt.Rows)
                    {
                        articulations.Add(Convert.ToInt32(row["id"].ToString()), 0);
                    }


                    Session["articulationList"] = articulations;

                    setPopupValues("Approved");


                    if (!IsRadWindowOpen(RadWindowManager1))
                    {
                        NotifyPopup("MoveForward", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 1150, 700);
                    }


                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Approve Button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        public bool IsRadWindowOpen(RadWindowManager windowManager)
        {
            foreach (RadWindow window in windowManager.Windows)
            {
                if (window.VisibleOnPageLoad)
                {
                    return true;
                }
            }
            return false;
        }
        protected void rbDeny_Click(object sender, EventArgs e)
        {
            try { 
                articulations.Clear();
                if (rgFacultyReviewArticulations.MasterTableView.Items.Count <= 0)
                {
                    DisplayMessage(false, "Select an Articulation.");
                }
                else
                {
                    //foreach (GridDataItem item in rgFacultyReviewArticulations.MasterTableView.Items)
                    //{
                    //    if (item["ArticulationStatus"].Text != "2")
                    //    {
                    //        articulations.Add(Convert.ToInt32(item["id"].Text), 0);
                    //    }
                    //}

                    DataView dv = (DataView)sqlFacultyReviewArticulations.Select(DataSourceSelectArguments.Empty);
                    DataTable dt = dv.ToTable();

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["ArticulationStatus"].ToString() != "2") {
                            articulations.Add(Convert.ToInt32(row["id"].ToString()), 0);
                        }   
                    }

                    Session["articulationList"] = articulations;

                    setPopupValues("Denied");
                    if (!IsRadWindowOpen(RadWindowManager1))
                    {
                        NotifyPopup("Denied", hvUserStage.Value, hvUserName.Value, hfUserID.Value, hvCollegeID.Value, 1150, 700);
                    }


                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Deny Button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void setPopupValues(string status)
        {
            Session["status"] = status;
            Session["departmentName"] = Session["Department_Name"] == null ? "" : GetDepartmentName(Int32.Parse(Session["Department_Name"].ToString()));
            Session["multiCollege"] = rgFacultyReviewArticulations.Items.Count > 1 ? true : false; ;
        }
        public static string GetDepartmentName(int DepartmentID)
        {
            string result = "";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlUserInStage = $"select department from tblLookupDepartments where department_id= {DepartmentID}";
                SqlCommand command = new SqlCommand(sqlUserInStage, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = reader["department"].ToString();
                    }
                }
                reader.Close();
            }
            return result;
        }
        private void ShowApproveAndDenyButtons(bool isVisible)
        {
            rbAction.Visible = isVisible;
            rbDeny.Visible = isVisible;
        }

        private void HandleSisterDistrictCollegeActions(string Action, string ActionTaken, int MessageID, int CollegeID)
        {
            if (!IsApproveAnotherUserSameCollege(MessageID))
            {
                lblResult.InnerText = "is Pending.";
                switch (Action)
                {
                    case "View":
                        ShowApproveAndDenyButtons(true);
                        break;
                    case "Approve":
                        rbDeny.Visible = false;
                        SimulateButtonClick("MoveForward");
                        break;
                    case "Deny":
                        rbAction.Visible = false;
                        SimulateButtonClick("Denied");
                        break;
                    default:
                        break;
                }
            }
            else
            {
                lblResult.InnerText = " is in progress.";
                if (Session["status"] == "Denied")
                {
                    lblResult.InnerText = " was Denied.";
                }
                if (Session["status"] == "Approved")
                {
                    lblResult.InnerText = " was Approved.";
                }
                ShowApproveAndDenyButtons(false);
            }
            if (Session["RoleName"].ToString() == "Initiator" && ActionTaken != "CriteriaPackage")
            {
                ShowApproveAndDenyButtons(false);
            }
            if (IsADeniedByAnotherUserSameCollege(MessageID, CollegeID))
            {
                rbAction.Visible = false;
                if (Session["status"] != "Denied" && Session["actionTaken"] == "taken")
                {
                    SimulateButtonClick("Denied");
                }

                //SimulateButtonClick("Denied");
                Session["status"] = "Denied";
                ShowApproveAndDenyButtons(false);
            }
        }

        public string FormatUnits(object units)
        {
            if (units == null || string.IsNullOrWhiteSpace(units.ToString()))
                return "<span style='color:red;'>Error</span>";

            if (units.ToString().Contains('-'))
            {
                string unitsParsed = units.ToString().Split(' ')[0].ToString();
                return unitsParsed;
            }

            return units.ToString();
        }
    }
}