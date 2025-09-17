using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.cpl
{
    public partial class Exhibits : System.Web.UI.Page
    {
        int fileId;
        byte[] fileData;
        string fileName;
        List<string> checkedOutlineIds;
        NORCODataContext db = new NORCODataContext();
        private bool _readOnly = false;
        private bool _readOnlyOverride = false;
        static int _MenuID = 67;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    // check if url was tampered
                    if (!TamperProofUrl.UrlIsValid(Request.Url.ToString()))
                    {
                        throw new UriFormatException("URL has been tampered with");
                    }



                    // SuperUser always has full access - check first
                    bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);

                    // Only apply read-only restrictions to non-SuperUsers with Faculty/AO roles
                    _readOnly = !isSuperUser && Session["RoleName"] != null &&
                               (Session["RoleName"].ToString() == "Faculty" ||
                                Session["RoleName"].ToString() == "Articulation Officer");

                    ViewState["NewAceID"] = "";
                    hfCollegeID.Value = Session["CollegeID"].ToString();
                    hfUserID.Value = Session["UserID"].ToString();
                    rcbCPLType.DataBind();
                    rcbSourceCode.DataBind();
                    rcbModelLearning.DataBind();
                    if (Request["ID"] != null)
                    {
                        hfExhibitID.Value = Request["ID"];
                        ShowExhibit(Request["ID"]);
                        if (Request["success"] != null)
                        {
                            rnLiteral.Text = $"CPL Exhibit {rtAceID.Text} Successfully saved.";
                            rnMessage.Show();
                        }
                        if (Request["ReadOnly"] != null)
                        {
                            if (Request["ReadOnly"] == "True")
                            {
                                _readOnly = true;
                            }
                        }

                        System.Diagnostics.Debug.WriteLine("Read only: " + _readOnly);

                        //if (Session["RoleName"].ToString() == "Ambassador" && hfCollegeID.Value == hfExhibitCollegeID.Value)
                        //{
                        //    divCPLStatus.Style["display"] = "block";
                        //}
                        rcbStatus.DataBind();

                        // Apply read-only settings 
                        if (_readOnly)
                        {
                            ApplyReadOnlySettings();
                        }
                        else
                        {
                            if ((Session["RoleName"].ToString() == "Ambassador" || Session["RoleName"].ToString() == "Initiator" || Convert.ToBoolean(Session["SuperUser"]) == true) && rcbStatus.SelectedItem.Text == "Draft")
                            {
                                rcbSourceCode.Enabled = true;
                                rtUniformTitle.Enabled = true;
                                rcbModelLearning.Enabled = true;
                                rcbCPLType.Enabled = true;
                                rcbSourceCode.BackColor = System.Drawing.Color.LightYellow;
                                rtUniformTitle.BackColor = System.Drawing.Color.LightYellow;
                                rcbModelLearning.BackColor = System.Drawing.Color.LightYellow;
                                rcbCPLType.BackColor = System.Drawing.Color.LightYellow;
                                rcbStatus.BackColor = System.Drawing.Color.LightYellow;
                            }
                            if (Convert.ToBoolean(Session["SuperUser"]) == true)
                            {
                                //_readOnly = false;
                                //_readOnlyOverride = true;
                                ShowSuperUser();
                            }
                        }

                        // handle CR add workflow (to "disable" Confirm Form Resubmission)
                        if (Session["ArticulationWorkflowContent"] != null && !string.IsNullOrEmpty(Session["ArticulationWorkflowContent"].ToString()))
                        {
                            // show message
                            rnLiteral.Text = Session["ArticulationWorkflowContent"].ToString();
                            rnMessage.Show();
                            // reset so wont show up on another refresh
                            Session["ArticulationWorkflowContent"] = null;
                        }
                    }
                    else
                    {
                        pnlExhibit.Visible = false;
                        rtAceID.Visible = false;
                        rtVersion.Visible = false;
                        rtRevision.Visible = false;
                        NewExhibit();
                    }
                }
                ValidateGenerationExhibitID();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading Exhibit Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void ApplyReadOnlySettings()
        {
            // Hide save button
            rbUpdate.Visible = false;

            // Disable all input controls
            rcbSourceCode.Enabled = false;
            rcbCPLType.Enabled = false;
            rcbModelLearning.Enabled = false;
            rcbStatus.Enabled = false;
            rtUniformTitle.Enabled = false;
            rtbTeamRevd.Enabled = false;
            rtStartDate.Enabled = false;
            rtEndDate.Enabled = false;
            rtEstimatedHours.Enabled = false;
            rtbNotes.Enabled = false;
            rtbRevisedBy.Enabled = false;
            rcbCollaborative.Enabled = false;
            rtCollaborativeNotes.Enabled = false;
            rsIsPrivate.Enabled = false;

            // Disable course selection
            rcbCourses.Enabled = false;
            rbAddCourses.Visible = false;
            rbClear.Visible = false;

            // Hide upload functionality
            divUpload.Visible = false;

            // Applies color to show it's marked as disabled
            rcbSourceCode.BackColor = System.Drawing.Color.White;
            rcbCPLType.BackColor = System.Drawing.Color.White;
            rcbModelLearning.BackColor = System.Drawing.Color.White;
            rcbStatus.BackColor = System.Drawing.Color.White;
            rtUniformTitle.BackColor = System.Drawing.Color.White;
            rtbTeamRevd.BackColor = System.Drawing.Color.White;
            rtStartDate.BackColor = System.Drawing.Color.White;
            rtEndDate.BackColor = System.Drawing.Color.White;
            rtEstimatedHours.BackColor = System.Drawing.Color.White;
            rtbNotes.BackColor = System.Drawing.Color.White;
            rtbRevisedBy.BackColor = System.Drawing.Color.White;
            rcbCollaborative.BackColor = System.Drawing.Color.White;
            rtCollaborativeNotes.BackColor = System.Drawing.Color.White;
            rsIsPrivate.BackColor = System.Drawing.Color.White;
            rcbCourses.BackColor = System.Drawing.Color.White;


            // Apply read-only to all grids
            ApplyGridReadOnlySettings();
        }

        private void ApplyGridReadOnlySettings()
        {
            // Hide command items and delete columns for all grids
            var grids = new[] { rgCreditRecommendations, rgEvidenceCompetency, rgRubricItems, rgCPLExhibitDocs };

            foreach (var grid in grids)
            {
                grid.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;

                var deleteColumn = grid.MasterTableView.Columns.Cast<GridColumn>()
                    .FirstOrDefault(c => c.UniqueName == "DeleteColumn");
                if (deleteColumn != null)
                    deleteColumn.Visible = false;
            }
        }

        private void ShowSuperUser()
        {
            rtEstimatedHours.BackColor = System.Drawing.Color.LightYellow;
            rcbCPLType.BackColor = System.Drawing.Color.LightYellow;
            rcbModelLearning.BackColor = System.Drawing.Color.LightYellow;
            rtUniformTitle.BackColor = System.Drawing.Color.LightYellow;
            rtStartDate.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rtEndDate.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rtbTeamRevd.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rcbCourses.BackColor = System.Drawing.Color.LightYellow;
            rcbCollaborative.BackColor = System.Drawing.Color.LightYellow;
            rtCollaborativeNotes.BackColor = System.Drawing.Color.LightYellow;
            rcbStatus.BackColor = System.Drawing.Color.LightYellow;
            rsIsPrivate.Enabled = true;
            rcbCPLType.Enabled = true;
            rcbModelLearning.Enabled = true;
            rtbTeamRevd.Enabled = true;
            rtEstimatedHours.Enabled = true;
            rtStartDate.Enabled = true;
            rtUniformTitle.Enabled = true;
            rtEndDate.Enabled = true;
            rbAddCourses.Enabled = true;
            rcbCourses.Enabled = true;
            rbClear.Enabled = true;
            rcbCollaborative.Enabled = true;
            rtCollaborativeNotes.Enabled = true;
            divCPLStatus.Style["display"] = "block";
            rcbSourceCode.Enabled = true;
            rcbSourceCode.BackColor = System.Drawing.Color.LightYellow;
        }
        private void ShowExhibit(string id)
        {
            GetExhibit(id);
            pnlExhibit.Visible = true;
            rtEstimatedHours.Enabled = true;
            rtUniformTitle.Enabled = false;
            rtbNotes.Enabled = true;
            rtbRevisedBy.Enabled = true;
            rtVersion.Visible = true;
            rtAceID.Visible = true;
            rtVersion.Visible = true;
            rtRevision.Visible = true;
            rtbTeamRevd.Enabled = false;
            rtStartDate.Enabled = false;
            rtEndDate.Enabled = false;
            rcbCollaborative.Enabled = true;
            rtCollaborativeNotes.Enabled = true;
            rtStartDate.DateInput.BackColor = System.Drawing.Color.White;
            rtEndDate.DateInput.BackColor = System.Drawing.Color.White;
            rlExhibitID.Visible = false;
            rsIsPrivate.Enabled = true;
            var url = $"'../reports/CPLExhibits.aspx?ExhibitID={hfExhibitID.Value}&CollegeID={hfCollegeID.Value}'";
            btnPrintExhibit.OnClientClick = $"javascript:OpenPopupWindow({url},1000,600,false)";
            rbUpdate.CausesValidation = false;
            rbUpdate.ConfirmSettings.ConfirmText = "Are you sure you want to update the information for this Exhibit ?";
            rgCreditRecommendations.MasterTableView.GetColumn("Notes").ItemStyle.BackColor = System.Drawing.Color.LightYellow;
            //divCPLStatus.Style["display"] = "none";
            rcbStatus.BackColor = System.Drawing.Color.LightYellow;
        }

        private void NewExhibit()
        {
            hfExhibitID.Value = "0";
            rcbSourceCode.SelectedValue = "4";
            rbUpdate.ConfirmSettings.ConfirmText = "Are you sure all the information for this Exhibit is correct?";
            hfUserID.Value = Session["UserID"].ToString();
            rtbTeamRevd.SelectedDate = null;
            rtStartDate.SelectedDate = null;
            rtEndDate.SelectedDate = null;
            rtVersion.Text = "1";
            rtRevision.Text = "001";
            btnPrintExhibit.Visible = false;
            rtEstimatedHours.BackColor = System.Drawing.Color.LightYellow;
            rcbSourceCode.BackColor = System.Drawing.Color.LightYellow;
            rcbCPLType.BackColor = System.Drawing.Color.LightYellow;
            rcbModelLearning.BackColor = System.Drawing.Color.LightYellow;
            rtUniformTitle.BackColor = System.Drawing.Color.LightYellow;
            rcbCollaborative.BackColor = System.Drawing.Color.LightYellow;
            rtCollaborativeNotes.BackColor = System.Drawing.Color.LightYellow;
            rtStartDate.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rtEndDate.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rtRevision.BackColor = System.Drawing.Color.LightYellow;
            rtVersion.BackColor = System.Drawing.Color.LightYellow;
            rtbTeamRevd.DateInput.BackColor = System.Drawing.Color.LightYellow;
            rtAceID.BackColor = System.Drawing.Color.LightYellow;
            rcbCourses.BackColor = System.Drawing.Color.LightYellow;
            rcbSourceCode.CssClass = "dropdownLightYellow";
            rcbCPLType.CssClass = "dropdownLightYellow";
            rcbModelLearning.CssClass = "dropdownLightYellow";
            rcbCollaborative.CssClass = "dropdownLightYellow";
            rsIsPrivate.Checked = false;
            rcbStatus.DataBind();
            rcbStatus.SelectedIndex = 1;
            rcbStatus.BackColor = System.Drawing.Color.LightYellow;
        }

        public static DataTable GetCoursesCreditRecommendations(string courses)
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetCoursesCreditRecommendations", conn);
                cmd.Parameters.Add("@Courses", SqlDbType.VarChar).Value = courses;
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

        protected void rbAddCourses_Click(object sender, EventArgs e)
        {
            var script = string.Empty;
            script = "function f(){$find(\"" + modalWorkflow.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

            // check and create course in case of variable course selected
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            var checkedValues = rcbCourses.CheckedItems.Cast<RadComboBoxItem>()
                .Select(item => item.Value)
                .ToList();
            string courses = string.Join(",", rcbCourses.CheckedItems.Cast<RadComboBoxItem>().Select(item => item.Text));
            string result = "";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("spCheckVariableUnitCourseExhibit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Courses", courses.Trim()));
                    command.Parameters.Add(new SqlParameter("@CollegeID", Convert.ToInt32(Session["CollegeID"].ToString())));

                    var resultParam = new SqlParameter("@OutlineIdList", SqlDbType.VarChar, 500)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(resultParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    result = resultParam.Value?.ToString();
                }
            }

            checkedOutlineIds = result.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(s => s.Trim())
                         .ToList();

            Session["CheckedOutlineIDs"] = checkedOutlineIds;
        }

        public static int AddCreditRecommendation(string exhibit_id, string outline_id, string criteria, string notes, string created_by)
        {
            int id = 0;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("AddCPLCreditRecommendation", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ExhibitID", exhibit_id));
                    cmd.Parameters.Add(new SqlParameter("@OutlineID", outline_id));
                    cmd.Parameters.Add(new SqlParameter("@Criteria", criteria));
                    cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                    cmd.Parameters.Add(new SqlParameter("@CreatedBy", created_by));
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);

                    cmd.ExecuteNonQuery();

                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }

        public static int DeleteCreditRecommendation(string criteria_id)
        {
            int id = 0;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("DeleteCPLCreditRecommendation", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@CriteriaID", criteria_id));
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);

                    cmd.ExecuteNonQuery();

                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }

        protected void rbClear_Click(object sender, EventArgs e)
        {
            ClearCourses();
        }

        private void ClearCourses()
        {
            rcbCourses.ClearSelection();

            foreach (RadComboBoxItem item in rcbCourses.CheckedItems)
            {
                item.Checked = false;
            }

            rcbCourses.Focus();
        }

        private void GetExhibit(string id)
        {
            DataTable dtExhibit = GetCPLExhibit(id);
            if (dtExhibit != null)
            {
                if (dtExhibit.Rows.Count > 0)
                {
                    foreach (DataRow row in dtExhibit.Rows)
                    {
                        hfAceID.Value = row["AceID"].ToString();
                        hfAceType.Value = row["AceType"].ToString();
                        hfSourceID.Value = row["SourceID"].ToString();
                        hfTitle.Value = row["Title"].ToString();
                        hfTeamRevd.Value = row["TeamRevd"].ToString();
                        ViewState["NewAceID"] = row["AceID"].ToString();
                        rtAceID.Text = row["AceID"].ToString();
                        rtOrigin.Text = row["College"].ToString();
                        rtUniformTitle.Text = row["Title"].ToString();
                        rtArticulatedAt.Text = row["ArticulatedAt"].ToString();
                        rtbNotes.Text = row["Notes"].ToString();
                        rtbRevisedBy.Text = row["RevisedBy"].ToString();
                        rcbStatus.SelectedValue = row["Status"].ToString();
                        rcbSourceCode.SelectedValue = row["SourceID"].ToString();
                        rcbCPLType.SelectedValue = row["CPLType"].ToString();
                        rcbModelLearning.SelectedValue = row["ModelOfLearning"].ToString();
                        rtCollaborativeNotes.Text = row["CollaborativeNotes"].ToString();

                        var defaultDate = DateTime.Parse("1/1/1900");
                        if (row["TeamRevd"] != DBNull.Value && (DateTime)row["TeamRevd"] != defaultDate)
                        {
                            rtbTeamRevd.SelectedDate = (DateTime)row["TeamRevd"];
                        }
                        if (row["StartDate"] != DBNull.Value && (DateTime)row["StartDate"] != defaultDate)
                        {
                            rtStartDate.SelectedDate = (DateTime)row["StartDate"];
                        }
                        if (row["EndDate"] != DBNull.Value && (DateTime)row["EndDate"] != defaultDate)
                        {
                            rtEndDate.SelectedDate = (DateTime)row["EndDate"];
                        }

                        rtEstimatedHours.Text = row["EstimatedUnits"].ToString();
                        rtVersion.Text = row["VersionNumber"].ToString();
                        rtRevision.Text = row["Revision"].ToString();
                        hfExhibitCollegeID.Value = row["CollegeID"].ToString();
                        if (row["ArticulatedAt"].ToString() != "0")
                        {
                            rcbCPLType.Enabled = false;
                            rcbModelLearning.Enabled = false;
                            rcbSourceCode.Enabled = false;
                        }
                        rtbLastUpdated.Text = row["LastUpdated"].ToString();
                        rsIsPrivate.Checked = Convert.ToBoolean(row["IsPrivate"]);
                        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            using (SqlCommand command = new SqlCommand("SELECT [CollaborativeID], [Value] FROM CPLExhibitCollaborative WHERE ExhibitID = '" + id + "'", connection))
                            {
                                SqlDataAdapter adapter = new SqlDataAdapter();
                                adapter.SelectCommand = command;
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);
                                if (dt.Rows.Count > 0)
                                {
                                    rcbCollaborative.DataBind();
                                    foreach (RadComboBoxItem item in rcbCollaborative.Items)
                                    {
                                        if (dt.AsEnumerable().Any(x => x.Field<Int32>("CollaborativeID").ToString() == item.Value && x.Field<bool>("Value") == true))
                                        {
                                            item.Checked = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private static DataTable GetCPLExhibit(string id)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand($"SELECT E.*, dbo.CapitalizeWords(C.College) College, ( SELECT dbo.CapitalizeWords(STRING_AGG(ART.College, ', ')) FROM ( SELECT DISTINCT COL.College FROM ViewActiveArticulations A JOIN LookupColleges COL ON A.CollegeID = COL.CollegeID WHERE A.ExhibitID = E.ID AND COL.TestCollege = 0 ) ART) ArticulatedAt, CASE WHEN E.UpdatedBy IS NULL THEN CONCAT(U1.FirstName,' ', U1.LastName) ELSE CONCAT(U1.FirstName,' ', U1.LastName) END LastUpdated FROM [dbo].[ACEExhibit] E LEFT OUTER JOIN LookupColleges C ON E.CollegeID = C.CollegeID  LEFT OUTER JOIN TBLUSERS U1 ON E.CreatedBy = U1.UserID LEFT OUTER JOIN TBLUSERS U2 ON E.UpdatedBy = U2.UserID WHERE [id] = '{id}'", connection);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();
                try
                {
                    adapter.Fill(dt);
                }
                finally
                {
                    connection.Close();
                }
                return dt;

            }
        }

        public void Save()
        {
            int id = 0;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("AddCPLExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@AceID", ViewState["NewAceID"].ToString() == "" ? null : ViewState["NewAceID"]));
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", rtbTeamRevd.SelectedDate.ToString() == "" ? null : rtbTeamRevd.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", rtStartDate.SelectedDate.ToString() == "" ? null : rtStartDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", rtEndDate.SelectedDate.ToString() == "" ? null : rtEndDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@CPLType", rcbCPLType.SelectedValue == "" ? null : rcbCPLType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@ModelLearning", rcbModelLearning.SelectedValue == "" ? null : rcbModelLearning.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@Title", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@VersionNumber", rtVersion.Text == "" ? null : rtVersion.Text));
                    cmd.Parameters.Add(new SqlParameter("@Revision", rtRevision.Text == "" ? null : rtRevision.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@Notes", rtbNotes.Text == "" ? null : rtbNotes.Text));
                    cmd.Parameters.AddWithValue("@CreatedBy", hfUserID.Value);
                    cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                    cmd.Parameters.AddWithValue("@SourceID", rcbSourceCode.SelectedValue == "" ? null : rcbSourceCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@CollaborativeNotes", rtCollaborativeNotes.Text == "" ? null : rtCollaborativeNotes.Text);
                    cmd.Parameters.AddWithValue("@RevisedBy", rtbRevisedBy.Text == "" ? null : rtbRevisedBy.Text);
                    cmd.Parameters.AddWithValue("@IsPrivate", rsIsPrivate.Checked);
                    // default to 1 (status of 1 for exhibit means Draft, 2 for Historical, and 0 for Active)
                    cmd.Parameters.AddWithValue("@Status", rcbStatus.SelectedValue == "" ? "1" : rcbStatus.SelectedValue);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);

                    cmd.ExecuteNonQuery();

                    id = Convert.ToInt32(outParm.Value);
                }
                hfExhibitID.Value = id.ToString();
            }
        }

        private void UpdateCollaborative()
        {
            string ids = string.Empty;
            foreach (RadComboBoxItem item in rcbCollaborative.CheckedItems)
            {
                ids = ids + item.Value + ",";
            }
            if (ids.Length > 0)
            {
                ids = ids.Substring(0, ids.Length - 1);
            }
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("UpdateCPLCollaborative", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", hfExhibitID.Value);
                    cmd.Parameters.AddWithValue("@CollaborativeIDs", ids);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private int UpdateCPLExhibit()
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("UpdateCPLExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ID", hfExhibitID.Value == "" ? null : hfExhibitID.Value));
                    if (ViewState["NewAceID"].ToString() == hfAceID.Value)
                    {
                        cmd.Parameters.Add(new SqlParameter("@AceID", hfAceID.Value));
                    }
                    else
                    {
                        cmd.Parameters.Add(new SqlParameter("@AceID", ViewState["NewAceID"]));
                    }
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", rtbTeamRevd.SelectedDate.ToString() == "" ? null : rtbTeamRevd.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", rtStartDate.SelectedDate.ToString() == "" ? null : rtStartDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", rtEndDate.SelectedDate.ToString() == "" ? null : rtEndDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@CPLType", rcbCPLType.SelectedValue == "" ? null : rcbCPLType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@ModelLearning", rcbModelLearning.SelectedValue == "" ? null : rcbModelLearning.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@Title", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text));
                    cmd.Parameters.Add(new SqlParameter("@Notes", rtbNotes.Text == "" ? null : rtbNotes.Text));
                    cmd.Parameters.AddWithValue("@UpdatedBy", hfUserID.Value);
                    cmd.Parameters.AddWithValue("@SourceID", rcbSourceCode.SelectedValue == "" ? null : rcbSourceCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@CollaborativeNotes", rtCollaborativeNotes.Text == "" ? null : rtCollaborativeNotes.Text);
                    cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                    cmd.Parameters.AddWithValue("@RevisedBy", rtbRevisedBy.Text == "" ? null : rtbRevisedBy.Text);
                    cmd.Parameters.AddWithValue("@Status", rcbStatus.SelectedValue == "" ? null : rcbStatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@IsPrivate", rsIsPrivate.Checked);
                    var outParm = new SqlParameter("@Output", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        private void SaveChanges()
        {
            if (hfExhibitID.Value == "0")
            {
                GenerateExhibitID();
                Save();
                if (hfExhibitID.Value == "-1")
                {
                    hfExhibitID.Value = "0";
                    rnLiteral.Text = $"MAP Exhibit {ViewState["NewAceID"]} already exists. Please adjust Type/Learning Mode or Exhibit Title.";
                    rnMessage.Show();
                }
                else
                {
                    UpdateCollaborative();
                    Response.Redirect(TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"Exhibits.aspx?ID={hfExhibitID.Value}&success=true"));
                }
            }
            else
            {
                ViewState["ExhibitFound"] = UpdateCPLExhibit().ToString();
                if (ViewState["ExhibitFound"].ToString() == "0")
                {
                    UpdateCollaborative();
                    rgCreditRecommendations.DataBind();
                    rgRubricItems.DataBind();
                    rgEvidenceCompetency.DataBind();
                    rnLiteral.Text = "CPL Exhibit Successfully Updated.";
                    rnMessage.Show();
                }
                else
                {
                    var url = TamperProofUrl.GetBaseUrl() + $"Exhibits.aspx?ID={ViewState["ExhibitFound"]}";
                    rbViewExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl($"{url}&ReadOnly=True");
                    string script = "function f(){$find(\"" + rw_customConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
            }
            // Redirect to the same page to refresh it
            Response.Redirect(Request.UrlReferrer.ToString());
        }
        protected void rbUpdate_Click(object sender, EventArgs e)
        {
            //try { 
            SaveChanges();
            //}
            //catch (Exception ex)
            //{
            //    Logger.LogException_Page(ex, "Save button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            //}
        }

        protected void rgCreditRecommendations_ItemDeleted(object sender, GridDeletedEventArgs e)
        {
            try
            {
                GetExhibit(hfExhibitID.Value);
                rgCoursesArticulated.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Credit Recomendation Item Delete button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        protected void rgCPLExhibitDocs_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                GridDataItem viewItem = e.Item as GridDataItem;
                if (e.CommandName == "Delete")
                {
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM [ExhibitDocument] WHERE ExhibitDocumentID = @ExhibitDocumentID", conn);
                        conn.Open();
                        cmd.Parameters.AddWithValue("@ExhibitDocumentID", viewItem["ExhibitDocumentID"].Text);
                        try
                        {
                            if (conn.State == ConnectionState.Open)
                            {
                                conn.Close();
                            }
                            conn.Open();
                            cmd.ExecuteScalar();
                            rgCPLExhibitDocs.DataBind();
                            RadWindowManager1.RadAlert("Document deleted", 330, 180, "Delete document", null);
                        }
                        catch (Exception ex)
                        {
                            RadWindowManager1.RadAlert(ex.Message, 330, 180, "Alert", null);
                            Console.WriteLine(ex.Message);
                        }
                        conn.Close();
                    }
                }
                if (e.CommandName == "Download")
                {
                    var id = viewItem["ExhibitDocumentID"].Text;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", $"window.open('/modules/popups/ConfirmDownloadExhibit.aspx?ID={id}');", true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "CPLExhibitDocs Item grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        protected void btnComplete_Click(object sender, EventArgs e)
        {
            try
            {
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {

                    List<UploadedFile> newFiles = new List<UploadedFile>();

                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        conn.Open();
                        foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                        {
                            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM [ExhibitDocument] WHERE FileName = @FileName and ExhibitID = @ExhibitID", conn);
                            checkCmd.Parameters.AddWithValue("@FileName", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                            checkCmd.Parameters.AddWithValue("@ExhibitID", hfExhibitID.Value);

                            int fileCount = (int)checkCmd.ExecuteScalar();

                            if (fileCount == 0)
                            {
                                newFiles.Add(uploadedFile);
                            }
                        }
                        conn.Close();
                    }

                    if (newFiles.Count == 0)
                    {
                        rgCPLExhibitDocs.DataBind();
                        RadWindowManager1.RadAlert("Some files had already been uploaded", 330, 180, "Upload document", null);
                        return;
                    }


                    foreach (UploadedFile uploadedFile in newFiles)
                    {
                        using (Stream stream = uploadedFile.InputStream)
                        {
                            byte[] fileBytes = new byte[stream.Length];
                            stream.Read(fileBytes, 0, Convert.ToInt32(stream.Length));

                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                SqlCommand cmd = new SqlCommand("INSERT INTO [ExhibitDocument] ([ExhibitID], [FileName], [DocumentTypeID], [BinaryData], [CreatedBy], [CreatedOn]) VALUES (@ExhibitID, @FileName, @DocumentTypeID, @BinaryData, @UserID, GETDATE())", conn);
                                conn.Open();
                                cmd.Parameters.AddWithValue("@ExhibitID", hfExhibitID.Value);
                                cmd.Parameters.AddWithValue("@FileName", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                                cmd.Parameters.AddWithValue("@DocumentTypeID", GetDocumentType(uploadedFile.FileName));
                                cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileBytes.Length).Value = fileBytes;
                                cmd.Parameters.AddWithValue("@UserID", Session["UserID"].ToString());
                                try
                                {
                                    if (conn.State == ConnectionState.Open)
                                    {
                                        conn.Close();
                                    }
                                    conn.Open();
                                    int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                                    rgCPLExhibitDocs.DataBind();
                                    RadWindowManager1.RadAlert("Upload completed", 330, 180, "Upload document", null);
                                }
                                catch (Exception ex)
                                {
                                    RadWindowManager1.RadAlert(ex.Message, 330, 180, "Alert", null);
                                    Console.WriteLine(ex.Message);
                                }
                                conn.Close();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Complete Upload button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                Console.WriteLine(ex.Message);
            }
        }
        public static string GetModeofLearningCode(int id)
        {
            string result = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select ModeofLearningCode from CPLModeofLearning where id = {id};";
                    result = cmd.ExecuteScalar().ToString();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static string GetCPLTypeCode(int id)
        {
            string result = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select CPLTypeCode from CPLType where id = {id};";
                    result = cmd.ExecuteScalar().ToString();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static string GetSourceCode(int id)
        {
            string result = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select SourceCode from ACEExhibitSource where id = {id};";
                    result = cmd.ExecuteScalar().ToString();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public void CreateExhibitID(string initials, int version, bool createNewVersion)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select AceID, VersionNumber, Revision from  dbo.CreateCPLExhibitID('{initials}', {version}, {createNewVersion});";
                    // Execute the query and read the results
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Retrieve the values of the three columns
                            ViewState["NewAceID"] = reader.GetString(0);
                            ViewState["VersionNumber"] = reader.GetString(1);
                            ViewState["Revision"] = reader.GetString(2);
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        protected void rgCreditRecommendations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                GridDataItem viewItem = e.Item as GridDataItem;
                if (e.CommandName == "Delete")
                {
                    var id = viewItem["CriteriaID"].Text;
                    var result = DeleteCreditRecommendation(id);
                    if (result == 0)
                    {
                        rnLiteral.Text = "There are articulations related to this Credit Recommendation.";
                    }
                    else
                    {
                        rnLiteral.Text = $"Credit Recommendation successfully deleted.";
                    }
                    rnMessage.Show();
                }
                if (e.CommandName == "StudentIntake")
                {
                    Session["SelectedCreditRecommendation"] = viewItem["Criteria"].Text;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../military/StudentList.aspx") + "');", true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Credit Recommendations Item", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }



        protected void rgCreditRecommendations_UpdateCommand(object sender, SqlDataSourceCommandEventArgs e)
        {
            var criteria = e.Command.Parameters[0].Value;
            var id = e.Command.Parameters[2].Value;

            if (criteria != null && id != null)
            {
                UpdateCreditRecommendationNotAceExhibits(id.ToString(), criteria.ToString());
            }
        }

        public static int UpdateCreditRecommendationNotAceExhibits(string criteria_id, string criteriaNormalized)
        {
            int id = 0;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE [ExhibitCriteria] SET CriteriaNormalized = @CriteriaNormalized WHERE CriteriaID = @CriteriaID and SourceID = 4", connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@CriteriaID", criteria_id));
                    cmd.Parameters.Add(new SqlParameter("@CriteriaNormalized", criteriaNormalized));
                    cmd.ExecuteNonQuery();
                }
                return id;
            }
        }
        private void ValidateGenerationExhibitID()
        {
            rbUpdate.Enabled = false;
            var result = rtUniformTitle.Text.Length > 0 ? rtUniformTitle.Text.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(y => y[0]).ToList() : null;
            var source = rcbSourceCode.SelectedValue == "" ? "" : GetSourceCode(Convert.ToInt32(rcbSourceCode.SelectedValue)).ToUpper();
            var type = rcbCPLType.SelectedValue == "" ? "" : GetCPLTypeCode(Convert.ToInt32(rcbCPLType.SelectedValue)).ToUpper();
            var learning = rcbModelLearning.SelectedValue == "" ? "" : GetModeofLearningCode(Convert.ToInt32(rcbModelLearning.SelectedValue)).ToUpper();

            if (source != "" && type != "" && learning != "" && result != null)
            {
                rbUpdate.Enabled = true;
            }
        }
        private void GenerateExhibitID()
        {
            rbUpdate.Enabled = false;
            var result = rtUniformTitle.Text.Length > 0 ? rtUniformTitle.Text.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(y => y[0]).ToList() : null;
            var title_code = "";
            if (result != null)
            {
                title_code = result.Count > 3 ? String.Join("", result).Substring(0, 4).ToUpper() : String.Join("", result).Substring(0, result.Count).ToUpper();
            }
            var source = rcbSourceCode.SelectedValue == "" ? "" : GetSourceCode(Convert.ToInt32(rcbSourceCode.SelectedValue)).ToUpper();
            var type = rcbCPLType.SelectedValue == "" ? "" : GetCPLTypeCode(Convert.ToInt32(rcbCPLType.SelectedValue)).ToUpper();
            var learning = rcbModelLearning.SelectedValue == "" ? "" : GetModeofLearningCode(Convert.ToInt32(rcbModelLearning.SelectedValue)).ToUpper();

            // #768 - exhibit title naming - if exhibit prefix exists (e.g., MAPICI-POST), increment sequence until we find a unique value (e.g., MAPICI-POST2)
            var exhibitPrefix = $"{source}{type}{learning}-{title_code}";
            if (!string.IsNullOrEmpty(title_code))
            {
                var sequence = 1;
                var sequentialTitleCode = title_code;
                while (Controllers.Exhibit.CheckExhibitPrefixExists(exhibitPrefix))
                {
                    sequentialTitleCode = $"{title_code}{sequence}";
                    exhibitPrefix = $"{source}{type}{learning}-{sequentialTitleCode}";
                    sequence++;
                }
            }

            var exhibitID = $"{exhibitPrefix}-1-001";
            rlExhibitID.Text = exhibitID;
            rtAceID.Text = exhibitID;
            ViewState["NewAceID"] = exhibitID;

            ValidateGenerationExhibitID();
        }

        protected void ExhibitID_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Request["ID"] == null)
            {
                GenerateExhibitID();
            }
        }

        protected void rtUniformTitle_TextChanged(object sender, EventArgs e)
        {
            if (Request["ID"] == null)
            {
                GenerateExhibitID();
            }
        }



        public void showArticulation(int id, Int32 outline_id, String AceID, String Title, DateTime TeamRevd, int ExhibitID)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
        }

        private static int CreateCPLExhibitNewVersion(string exhibit_id, string user_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CreateCPLExhibitNewVersion", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@UserID", user_id);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        private static int CreateCPLExhibitRevision(string exhibit_id, string user_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CreateCPLExhibitRevision", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@UserID", user_id);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        protected void rbConfirmNewVersion_OK_Click(object sender, EventArgs e)
        {
            try
            {
                var id = CreateCPLExhibitNewVersion(ViewState["ExhibitFound"].ToString(), Session["UserID"].ToString());
                rnMessage.Title = "Exhibit New Version";
                if (id == 0)
                {
                    rnLiteral.Text = $"Exhibit already exists. Please adjust Type/Learning Mode or Exhibit Title.";
                }
                else
                {
                    rnLiteral.Text = $"A New Version for Exhibit {ViewState["NewAceID"]} successfully created.";
                    HyperLink lnkExhibit = new HyperLink();
                    lnkExhibit.Text = $"Click here to view New Version Exhibit";
                    var url = $"Exhibits.aspx?ID={id}";
                    lnkExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}");
                    lnkExhibit.Target = "_blank";
                    rnMessage.ContentContainer.Controls.Add(lnkExhibit);
                }
                rnMessage.Show();
            }
            catch (Exception msg)
            {

                Logger.LogException_Page(msg, "Create a New Version button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnLiteral.Text = msg.Message;
                rnMessage.Title = "Error";
                rnMessage.Show();
            }
        }

        protected void rbConfirmRevision_OK_Click(object sender, EventArgs e)
        {
            try
            {
                var id = CreateCPLExhibitRevision(ViewState["ExhibitFound"].ToString(), Session["UserID"].ToString());
                rnMessage.Title = "Exhibit Revision";
                if (id == 0)
                {
                    rnLiteral.Text = $"Exhibit already exists. Please adjust Type/Learning Mode or Exhibit Title.";
                }
                else
                {
                    rnLiteral.Text = $"A revision for Exhibit {ViewState["NewAceID"]} successfully created.";
                    HyperLink lnkExhibit = new HyperLink();
                    lnkExhibit.Text = $"Click here to view revised Exhibit";
                    var url = $"Exhibits.aspx?ID={id}";
                    lnkExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}");
                    lnkExhibit.Target = "_blank";
                    rnMessage.ContentContainer.Controls.Add(lnkExhibit);
                }
                rnMessage.Show();
            }
            catch (Exception msg)
            {
                Logger.LogException_Page(msg, "Create a Revision button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnLiteral.Text = msg.Message;
                rnMessage.Title = "Error";
                rnMessage.Show();
            }
        }
        protected void rgCreditRecommendations_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                RadEditor txt = (RadEditor)item["Notes"].Controls[0];
                txt.Width = Unit.Pixel(500);
                txt.BackColor = System.Drawing.Color.LightYellow;
                txt.Attributes.Add("placeholder", "Enter any detail that might be used for this credit recommendation");
                TextBox criteria = (TextBox)item["Criteria"].Controls[0];
                criteria.Width = Unit.Pixel(500);
                criteria.BackColor = System.Drawing.Color.LightYellow;
            }
        }

        protected void rgEvidenceCompetency_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                TextBox txt = (TextBox)item["SubmissionGuidelines"].Controls[0];
                txt.Width = Unit.Pixel(500);
                txt.Attributes.Add("placeholder", "Add notes here");
                txt.BackColor = System.Drawing.Color.LightYellow;
                RadComboBox combo = (RadComboBox)item["EvidenceTypeID"].Controls[0];
                combo.Width = Unit.Pixel(525);
                combo.BackColor = System.Drawing.Color.LightYellow;
                CheckBox check = (CheckBox)item["Active"].Controls[0];
                check.LabelAttributes.Add("background-color", "yellow");
                check.BackColor = System.Drawing.Color.LightYellow;
            }
        }

        protected void rgRubricItems_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                TextBox txt = (TextBox)item["Rubric"].Controls[0];
                txt.Width = Unit.Pixel(500);
                txt.BackColor = System.Drawing.Color.LightYellow;
                RadNumericTextBox score = (RadNumericTextBox)item["ScoreRange"].Controls[0];
                score.Width = Unit.Pixel(100);
                score.BackColor = System.Drawing.Color.LightYellow;
                RadNumericTextBox minScore = (RadNumericTextBox)item["MinScore"].Controls[0];
                minScore.Width = Unit.Pixel(100);
                minScore.BackColor = System.Drawing.Color.LightYellow;
            }
        }

        private void ClearCreateArticulationForm()
        {
            rcbRoles.ClearSelection();
            rtOverrideNotes.Text = "";
            rtbRequestNotes.Text = "";
        }

        protected void btnArticulateWorkflow_Click(object sender, EventArgs e)
        {
            var button = sender as RadButton; // Cast the sender to RadButton
            if (button != null)
            {
                string script = string.Empty;
                string commandArgument = button.CommandArgument;
                ClearCreateArticulationForm();
                hfWorkflow.Value = "3";
                UpdateRoleName();
                switch (commandArgument)
                {
                    case "Articulate":
                        hfSubWorkflow.Value = "1";
                        // Use union-of-roles model - users with Initiator role can create articulations directly
                        var userRoles = Session["UserRoles"] as List<string>;
                        bool canCreateArticulationForArticulate = Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"]));

                        if (canCreateArticulationForArticulate)
                        {
                            // User has Initiator role, proceed directly to articulation creation
                            script = "function f(){$find(\"" + modalRequestArticulate.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        }
                        else
                        {
                            // User does not have Initiator role, show access denied message
                            rnLiteral.Text = "You do not have permission to create articulations. Only users with the Initiator role can create articulations.";
                            rnMessage.Show();
                        }
                        break;
                    case "Override":
                        hfSubWorkflow.Value = "2";
                        // Use union-of-roles model - users with Initiator role can override directly
                        bool canCreateArticulationForOverride = Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"]));

                        if (canCreateArticulationForOverride)
                        {
                            // User has Initiator role, proceed directly to override
                            script = "function f(){$find(\"" + modalOverride.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        }
                        else
                        {
                            // User does not have Initiator role, show access denied message
                            rnLiteral.Text = "You do not have permission to override articulations. Only users with the Initiator role can override articulations.";
                            rnMessage.Show();
                        }
                        break;
                    case "NoAction":
                        rnLiteral.Text = AddCourses(3);
                        rgCoursesArticulated.DataBind();
                        rnMessage.Show();
                        // save course add review later notification popup for next pageload
                        Session["ArticulationWorkflowContent"] = rnLiteral.Text;
                        // full refresh to "remove" Confirm Form Resubmission popup
                        Response.Redirect(Request.RawUrl);
                        break;
                    default:
                        // Optional: Handle any unexpected command arguments
                        break;
                }
            }
        }

        protected void rgCoursesArticulated_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "View")
            {
                showArticulation(Convert.ToInt32(itemDetail["ID"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), Convert.ToInt32(itemDetail["ExhibitID"].Text));
            }
        }

        public void RefreshData()
        {
            rgCoursesArticulated.DataBind();
        }
        protected void rgCoursesArticulated_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                LinkButton lbView = e.Item.FindControl("btnView") as LinkButton;
                RadDropDownList ddAction = e.Item.FindControl("ddlAction") as RadDropDownList;

                lbView.Visible = false;
                ddAction.Visible = true;

                // #1372 - if the page is read-only, users should not be allowed to create articulations. They should also not be able to view articulation details if the articulation is from another college.
                bool readOnlyRow = false;
                int.TryParse(dataBoundItem.GetDataKeyValue("CollegeID").ToString(), out int rowCollegeID);

                if (rowCollegeID != int.Parse(hfCollegeID.Value) && !_readOnlyOverride)
                {
                    readOnlyRow = true;
                }
                if (dataBoundItem["ID"].Text != "0" || _readOnly || readOnlyRow)
                {
                    if (!readOnlyRow)
                    {
                        lbView.Visible = true;
                    }
                    ddAction.Visible = false;
                }
            }
        }

        protected void ddlAction_SelectedIndexChanged(object sender, DropDownListEventArgs e)
        {
            if (e.Value != null)
            {
                ClearCreateArticulationForm();
                Telerik.Web.UI.RadDropDownList list = sender as Telerik.Web.UI.RadDropDownList;
                GridDataItem item = (GridDataItem)list.NamingContainer;
                hfOutlineID.Value = item["outline_id"].Text;
                hfCriteria.Value = item["criteria"].Text;
                hfCriteriaID.Value = item["CriteriaID"].Text;
                string script = string.Empty;
                switch (e.Value)
                {
                    case "1": // Request Articulate
                        hfWorkflow.Value = "1";
                        // Use union-of-roles model - users with Initiator role can request articulation directly
                        bool canCreateArticulationForRequest = Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"]));

                        if (canCreateArticulationForRequest)
                        {
                            // User has Initiator role, proceed directly to request articulation
                            script = "function f(){$find(\"" + modalRequestArticulate.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        }
                        else
                        {
                            // User does not have Initiator role, show access denied message
                            rnLiteral.Text = "You do not have permission to request articulations. Only users with the Initiator role can request articulations.";
                            rnMessage.Show();
                        }
                        break;
                    case "2": // Override Approval Process
                        hfWorkflow.Value = "2";
                        // Use union-of-roles model - users with Initiator role can override directly
                        bool canCreateArticulationForOverride = Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"]));

                        if (canCreateArticulationForOverride)
                        {
                            // User has Initiator role, proceed directly to override
                            script = "function f(){$find(\"" + modalOverride.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        }
                        else
                        {
                            // User does not have Initiator role, show access denied message
                            rnLiteral.Text = "You do not have permission to override articulations. Only users with the Initiator role can override articulations.";
                            rnMessage.Show();
                        }
                        break;
                }
            }
            rgCoursesArticulated.Rebind();
        }

        public static int GetStageOrder(string role_id)
        {
            int order = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select isnull(max([order]),1) from Stages where RoleID = {role_id}";
                    order = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return order;
        }

        private (int Id, string Message, string stage) AddArticulation(string notes, bool implemented, int stage_id)
        {
            string message = "";
            int order = GetStageOrder(Session["RoleID"].ToString());
            string evaluator_notes = "";
            string faculty_notes = "";
            string ao_notes = "";
            string stage = string.Empty;

            switch (order)
            {
                case 1:
                    evaluator_notes = notes;
                    stage = "Initiator";
                    break;
                case 2:
                    faculty_notes = notes;
                    stage = "Faculty";
                    break;
                case 3:
                    ao_notes = notes;
                    stage = "Articulation Officer";
                    break;
                default:
                    break;
            }
            var result = Articulation.CreateArticulation(Convert.ToInt32(hfOutlineID.Value), hfCriteria.Value, (int)Session["UserID"], (int)Session["CollegeID"], Convert.ToInt32(hfExhibitID.Value), Convert.ToInt32(hfCriteriaID.Value), Convert.ToInt32(Session["RoleID"]), hfAceID.Value, Convert.ToDateTime(hfTeamRevd.Value), hfTitle.Value, evaluator_notes, faculty_notes, ao_notes, Convert.ToInt32(hfAceType.Value), Convert.ToInt32(hfSourceID.Value), stage_id);
            if (result > 0)
            {
                message = implemented ? "Your articulation has been implemented." : "Your articulation was submitted.";
            }
            else if (result == -1)
            {
                message = "This articulation has already been submitted.";
            }
            return (result, message, stage);
        }
        // Fix for CS0136: Rename the inner variable to avoid shadowing the outer variable 'correctRoleId'.
        // This occurs in AddCourses(int workflow) method, in both workflow == 1 and workflow == 2 blocks.

        private string AddCourses(int workflow)
        {
            string message = "";
            string info = "";
            string role = Session["RoleName"].ToString() == "Ambassador" ? "Initiator" : Session["RoleName"].ToString();
            List<string> courses = new List<string>();

            courses = Session["CheckedOutlineIDs"] as List<string>;

            DataTable course_list = GetCoursesCreditRecommendations(string.Join(",", courses));
            if (course_list != null)
            {
                if (course_list.Rows.Count > 0)
                {
                    foreach (DataRow row in course_list.Rows)
                    {
                        var result = AddCreditRecommendation(hfExhibitID.Value, row["outline_id"].ToString(), row["CourseDescription"].ToString(), "", hfUserID.Value);
                        if (result == 0)
                        {
                            message += "<p>Credit Recommendation already exists</p>";
                        }
                        else
                        {
                            hfOutlineID.Value = row["outline_id"].ToString();
                            hfCriteriaID.Value = result.ToString();
                            hfCriteria.Value = row["CourseDescription"].ToString();
                            message += $"<p>Credit Recommendation {row["CourseDescription"]} was added to exhibit {hfAceID.Value}</p>";
                            if (workflow == 1)
                            {
                                (int articulationID, string articulationMessage, string stage) = AddArticulation(rtbRequestNotes.Text, false, Convert.ToInt32(rcbRoles.SelectedValue));
                                if (articulationID > 0)
                                {
                                    info = "Submitted to " + rcbRoles.SelectedItem.Text + " stage by";
                                    // CRITICAL FIX: Use correct Initiator role ID for articulation logging
                                    var correctRoleIdForLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                                    Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForLog);
                                    if (rtbRequestNotes.Text.Length > 0)
                                    {
                                        info = stage + " notes created by";
                                        // CRITICAL FIX: Use correct Initiator role ID for notes logging
                                        var correctRoleIdForNotesLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                                        Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForNotesLog);
                                    }
                                }
                                message += $"<p>{articulationMessage}</p>";
                            }
                            if (workflow == 2)
                            {
                                (int articulationID, string articulationMessage, string stage) = AddArticulation(rtOverrideNotes.Text, true, (int)db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"])));
                                if (articulationID > 0)
                                {
                                    info = "Submitted to Implementation stage by";
                                    // CRITICAL FIX: Use correct Initiator role ID for articulation logging
                                    var correctRoleIdForLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                                    Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForLog);
                                    if (rtOverrideNotes.Text.Length > 0)
                                    {
                                        info = stage + " notes created by";
                                        // CRITICAL FIX: Use correct Initiator role ID for notes logging
                                        var correctRoleIdForNotesLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                                        Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForNotesLog);
                                    }
                                }
                                message += $"<p>{articulationMessage}</p>";
                            }
                        }
                    }
                }
            }
            rgCreditRecommendations.DataBind();
            ClearCourses();
            return message;
        }
        protected void btnArticulate_Click(object sender, EventArgs e)
        {
            string info = "";
            string role = Session["RoleName"].ToString() == "Ambassador" ? "Initiator" : Session["RoleName"].ToString();
            rnLiteral.Text = "";
            if (hfWorkflow.Value == "1")
            {
                (int articulationID, string articulationMessage, string stage) = AddArticulation(rtbRequestNotes.Text, false, Convert.ToInt32(rcbRoles.SelectedValue));
                if (articulationID > 0)
                {
                    info = "Submitted to " + rcbRoles.SelectedItem.Text + " stage by";
                    // CRITICAL FIX: Use correct Initiator role ID for articulation logging
                    var correctRoleIdForArticulateLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                    Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForArticulateLog);
                    if (rtbRequestNotes.Text.Length > 0)
                    {
                        //articulation audit log entry
                        info = stage + " notes created by";
                        var correctRoleIdForNotesLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                        Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForNotesLog);
                    }
                }
                rnLiteral.Text += $"<p>{articulationMessage}</p>";
            }
            if (hfWorkflow.Value == "3")
            {
                rnLiteral.Text += AddCourses(1);
            }
            rgCoursesArticulated.DataBind();
            rnMessage.Show();
            UpdateRoleName();
            // save course add request articulation notification popup for next pageload
            Session["ArticulationWorkflowContent"] = rnLiteral.Text;
            // full refresh to "remove" Confirm Form Resubmission popup
            Response.Redirect(Request.RawUrl);
        }

        protected void btnOverride_Click(object sender, EventArgs e)
        {
            string info = "";
            string role = Session["RoleName"].ToString() == "Ambassador" ? "Initiator" : Session["RoleName"].ToString();
            rnLiteral.Text = "";
            // Override
            if (hfWorkflow.Value == "2")
            {
                (int articulationID, string articulationMessage, string stage) = AddArticulation(rtOverrideNotes.Text, true, (int)db.GetMaximumStageId(Convert.ToInt32(Session["CollegeID"])));
                if (articulationID > 0)
                {
                    info = "Submitted to Implementation stage by";
                    // CRITICAL FIX: Use correct Initiator role ID for articulation logging
                    var correctRoleIdForOverrideLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                    Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForOverrideLog);
                    if (rtOverrideNotes.Text.Length > 0)
                    {
                        //articulation audit log entry
                        info = stage + " notes created by";
                        var correctRoleIdForNotesLog = Controllers.RolePermissions.GetRoleIdForArticulationLogging((int)Session["UserID"], (int)Session["CollegeID"], "create");
                        Articulation.CreateArticulationLog(articulationID, (int)Session["UserID"], info, "", correctRoleIdForNotesLog);
                    }
                }
                rnLiteral.Text += $"<p>{articulationMessage}</p>";
            }
            if (hfWorkflow.Value == "3")
            {
                rnLiteral.Text += AddCourses(2);
            }
            rgCoursesArticulated.DataBind();
            rnMessage.Show();
            UpdateRoleName();
            // save course add override notification popup for next pageload
            Session["ArticulationWorkflowContent"] = rnLiteral.Text;
            // full refresh to "remove" Confirm Form Resubmission popup
            Response.Redirect(Request.RawUrl);
        }

        // for ambassador to initiator switch popup
        protected void btnCancelConfirm_Click(object sender, EventArgs e)
        {
            // full refresh to "remove" Confirm Form Resubmission popup
            Response.Redirect(Request.RawUrl);
        }

        protected void modalConfirm_PreRender(object sender, EventArgs e)
        {
            // This popup should no longer be used with union-of-roles model
            // Users with Initiator role should bypass this popup entirely
            bool canCreateArticulation = Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"]));

            if (canCreateArticulation)
            {
                // User has Initiator role, they should not see this popup at all
                lblMessage.InnerText = "";
                btnConfirm.Visible = false;
            }
            else
            {
                // User does not have Initiator role, show access denied message
                lblMessage.InnerText = "You do not have permission to create articulations. Only users with the Initiator role can create articulations.";
                btnConfirm.Visible = false;
            }
        }


        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            // This method is no longer needed with union-of-roles model
            // Users with Initiator role bypass this popup entirely
            // Users without Initiator role are denied access
            Response.Redirect(Request.RawUrl);
        }

        private void UpdateRoleName()
        {
            string changeRole = $"document.getElementById('lblUserName').innerText = '{Session["FirstName"]} {Session["LastName"]} - {Session["RoleName"]}';";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "updateLabel", changeRole, true);
        }

        protected void rcbRoles_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            // request to articulate via add CR based on course titles way
            if (hfWorkflow.Value == "3")
            {
                List<int> selectedSubjectIds = new List<int>();
                List<int> selectedOutlineIds = new List<int>();

                // if the user selected courses from the checkbox set list to selected outline ids 
                checkedOutlineIds = Session["CheckedOutlineIDs"] as List<string>;
                if (checkedOutlineIds.Count > 0)
                {
                    selectedOutlineIds = checkedOutlineIds.Select(int.Parse).ToList();
                    foreach (int outline_id in selectedOutlineIds)
                    {
                        int subject_id = GetSubjectIdFromOutlineId(outline_id);
                        if (!selectedSubjectIds.Contains(subject_id))
                        {
                            selectedSubjectIds.Add(subject_id);
                        }
                    }
                }
                else
                {
                    foreach (RadComboBoxItem course in rcbCourses.CheckedItems)
                    {
                        int outline_id = Convert.ToInt32(course.Value);
                        if (!selectedOutlineIds.Contains(outline_id))
                        {
                            selectedOutlineIds.Add(outline_id);
                        }
                        int subject_id = GetSubjectIdFromOutlineId(outline_id);
                        if (!selectedSubjectIds.Contains(subject_id))
                        {
                            selectedSubjectIds.Add(subject_id);
                        }
                    }
                }

                string subjectIds = string.Join("-", selectedSubjectIds);
                string outlineIds = string.Join("-", selectedOutlineIds);
                rwArticulationPresubmission.NavigateUrl = $"../popups/ArticulationPresubmission.aspx?subjectIDs={subjectIds}&outlineIDs={outlineIds}&sendToStage={rcbRoles.SelectedItem.Text.Replace(" ", "")}";
                var script = "function f(){$find(\"" + rwArticulationPresubmission.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
            // request to articulate via review later from college course(s) articulated to this exhibit way
            else if (hfWorkflow.Value == "1")
            {
                int outline_id = Convert.ToInt32(hfOutlineID.Value);
                int subject_id = GetSubjectIdFromOutlineId(outline_id);
                rwArticulationPresubmission.NavigateUrl = $"../popups/ArticulationPresubmission.aspx?subjectIDs={subject_id}&outlineIDs={outline_id}&sendToStage={rcbRoles.SelectedItem.Text.Replace(" ", "")}";
                var script = "function f(){$find(\"" + rwArticulationPresubmission.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
            rbConfirmArticulate.Enabled = true;
        }

        private int GetSubjectIdFromOutlineId(int outlineId)
        {
            int subjectId = -1;
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("GetSubjectIdFromOutlineId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@OutlineID", outlineId));

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        subjectId = Convert.ToInt32(result);
                    }
                }
            }

            return subjectId;
        }

        private int GetDocumentType(string fileName)
        {
            var documentTypeId = 0;
            if (fileName.ToLower().Contains("rubric"))
            {
                documentTypeId = 8;    // evaluation form
            }
            else if (fileName.ToLower().Contains("cert"))
            {
                documentTypeId = 5;    // cert
            }
            else if (fileName.ToLower().Contains("license"))
            {
                documentTypeId = 7;   // license
            }
            else
            {
                documentTypeId = 11;   // supporting document
            }
            return documentTypeId;
        }


    }
}