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
using System.Diagnostics;
using System.Data.SqlClient;
using ems_app.Controllers;
using ems_app.Common.infrastructure;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using ems_app.modules.military;
using System.Web.Services.Description;
using System.Xml.Schema;
using ITPI.JSTranscriptPDFReader.Entities;
using System.Xml.Linq;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Drawing.Diagrams;

namespace ems_app.modules.popups
{
    public partial class DuplicateStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    var veteranID = DecryptVetID_SI(Request["VeteranID"]);
                    hfVeteranID.Value = veteranID;
                    Session["VeteranID"] = veteranID;
                }
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred retrieving Duplicate Veteran Page. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex,
                    userMessage + Logger.GetStandardErrorMessageEnding().ToString(),
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            
        }
        protected void DuplicateStudentsGrid_NeedDataSource(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("VeteranID", typeof(string)),
                new DataColumn("PotentialDuplicate", typeof(string)),
                new DataColumn("SelectedStudent", typeof(string))
            });

            List<int> duplicateIDs = GetPotentialDuplicateIDs();

            for (int i = 0; i < duplicateIDs.Count; i++)
            {
                var duplicateStudent = GetStudent(duplicateIDs[i]);
                if (i < 1)
                {
                    var selectedStudent = GetStudent(System.Convert.ToInt32(hfVeteranID.Value));
                    dt.Rows.Add(duplicateIDs[i], duplicateStudent, selectedStudent);
                }
                else
                {
                    dt.Rows.Add(duplicateIDs[i], duplicateStudent);
                }
            }

            DuplicateStudentsGrid.DataSource = dt;
        }

        private List<int> GetPotentialDuplicateIDs()
        {
            var ids = new List<int>();
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand("GetPotentialDuplicateIDs", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@id", System.Convert.ToInt32(hfVeteranID.Value)));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            
                            foreach (DataRow row in dt.Rows)
                            {
                                ids.Add(System.Convert.ToInt32(row["id"]));
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = "Could not retrieve potential duplicates. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            return ids;
        }

        private string GetStudent(int veteranID)
        {
            StringBuilder html = new StringBuilder();
            string topAceIDs = "";
            string cpltypes = "";
            string learningModes = "";
            string documents = "";
            string programOfStudy = "";
            string programGoals = "";


            #region Top 3 AceIDs
            try
            {
                string sql = "IF EXISTS(SELECT * FROM VETERAN WHERE ID = @id AND CPLDoc = 1) BEGIN SELECT TOP 3 AceID FROM VeteranACECourse WHERE VeteranId = @id END";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                topAceIDs = MultipleFieldStringBuilder("First 3 ACE IDs", dt, "ace");
                            }
                        }
                    }
                    if (string.IsNullOrWhiteSpace(topAceIDs))
                    {
                        sql = "SELECT DISTINCT AceID FROM VeteranCreditRecommendations WHERE VeteranId = @id";
                        using (var cmd = new SqlCommand(sql, connection))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                            using (SqlDataAdapter adapter = new SqlDataAdapter())
                            {
                                adapter.SelectCommand = cmd;
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);

                                topAceIDs = MultipleFieldStringBuilder("MAP Exhibit ID(s) listed in profile", dt, "ace");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Credit Recommendations for veteran" + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region CPL type
            try
            {
                string sql = "SELECT CPLTypeCode FROM CPLType cpl FULL JOIN VeteranCPLType vcpl on vcpl.CPLType = cpl.ID WHERE vcpl.VeteranID = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            cpltypes = MultipleFieldStringBuilder("CPL type(s)", dt, "cpl");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve CPL Types for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region Learning Modes
            try
            {
                string sql = "SELECT ModeofLearningCode FROM CPLModeofLearning cplmol FULL JOIN VeteranLearningMode vlm on vlm.LearningMode = cplmol.ID WHERE vlm.VeteranID = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            learningModes = MultipleFieldStringBuilder("Learning Mode(s)", dt, "learning");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Learning Modes for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region Documents Attached
            try
            {
                string sql = "SELECT documenttypeDescription, Filename FROM VeteranDocuments vd JOIN DocumentTypes dt on dt.documenttypeid = vd.DocumentTypeID WHERE VeteranID = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            documents = MultipleFieldStringBuilder("Documents attached", dt, "documents");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Documents for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region Program of Study
            try
            {
                string sql = "select ProgramStudy, program + ' - ' + cast(coalesce(ldt.short_degree,'') as varchar(50))  + ' - ' + cast(coalesce(description,'') as varchar(50)) as program from VeteranProgramStudy vps left join Program_IssuedForm pif on pif.program_id = vps.ProgramStudy LEFT join tblLookupDegreeType ldt ON pif.degree_id = ldt.degree_id where VeteranID = @id AND Value = 1";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            cpltypes = MultipleFieldStringBuilder("Program of Study", dt, "programOfStudy");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Program of Study for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region Program Goals
            try
            {
                string sql = "SELECT LocalAAAS as 'LocalAA/AS', ADT, CSU, UC, Certificate, Private, CareerAdvancement as 'Career Advancement', Other FROM VeteranProgramGoals WHERE VeteranID = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            programGoals = MultipleFieldStringBuilder("Program goals", dt, "programGoals");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Program Goals for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            catch (Exception ex)
            {
                var userMessage = $"Could not retrieve Program Goals for veteran. " + Logger.GetStandardErrorMessageEnding().ToString();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            #region Main Html
            try
            {
                string sql = "select FirstName, LastName, CONVERT(DATE, v.CreatedOn) as CreatedOn, Email, MobilePhone, StudentID, TransferDestination, lcy.CatalogYear, ls.Description, StudentPlanNotes from veteran v full join LookupCatalogYear lcy on lcy.ID = v.CatalogYear full join LookupService ls on ls.id = ServiceID where v.id = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            foreach (DataRow row in dt.Rows)
                            {
                                html.Append(GenericFieldStringBuilder("First Name", row["FirstName"].ToString()));
                                html.Append(GenericFieldStringBuilder("Last Name", row["LastName"].ToString()));
                                html.Append(GenericFieldStringBuilder("Date Created", ((DateTime)row["CreatedOn"]).ToString("M/d/yyyy")));
                                html.Append(GenericFieldStringBuilder("Email", row["Email"].ToString()));
                                html.Append(GenericFieldStringBuilder("Student ID", row["StudentID"].ToString()));
                                html.Append(GenericFieldStringBuilder("Phone Number", row["MobilePhone"].ToString()));
                                html.Append(GenericFieldStringBuilder("CPL Plan Year", row["CatalogYear"].ToString()));
                                html.Append(cpltypes);
                                html.Append(learningModes);
                                html.Append(GenericFieldStringBuilder("Branch", row["Description"].ToString()));
                                html.Append(programOfStudy);
                                html.Append(programGoals);
                                html.Append(GenericFieldStringBuilder("Transfer Destination", row["TransferDestination"].ToString()));
                                html.Append(topAceIDs);
                                html.Append(documents);
                                html.Append(GenericFieldStringBuilder("Notes", row["StudentPlanNotes"].ToString()));
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred retrieving veteran information. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex,
                    userMessage,
                    null,
                    1,
                    0,
                    Convert.ToInt32(Session["UserID"]),
                    null);
                lblError.Text = userMessage;
                lblError.Visible = true;
                rbApply.Visible = false;
            }
            #endregion

            return html.ToString();
        }

        private string GenericFieldStringBuilder(string label, string value)
        {
            StringBuilder html = new StringBuilder();

            if (label == "Notes")
            {
                html.Append($"<div class=\"notes-section\">");
                html.Append($"<div class=\"notes-label\">{label}:</div>");
                html.Append($"<div class=\"notes-content\">{value}</div>");
                html.Append($"</div>");
            }
            else
            {
                html.Append($"<div class=\"field-row\">");
                html.Append($"<div class=\"field-label\">{label}:</div>");
                html.Append($"<div class=\"field-value\">{value}</div>");
                html.Append($"</div>");
            }

            return html.ToString();
        }

        private string MultipleFieldStringBuilder(string label, DataTable dt, string type)
        {
            StringBuilder html = new StringBuilder();

            switch (type)
            {
                case ("cpl"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append(row["CPLTypeCode"] + ":");
                    }
                    if (dt.Rows.Count > 0)
                    {
                        html.Remove(html.Length - 1, 1);
                    }
                    if (dt.Rows.Count > 1)
                    {
                        html.Append($" <span class=\"mode-indicator\">(Multiple)</span>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("learning"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append(row["ModeofLearningCode"] + ":");
                    }
                    if (dt.Rows.Count > 0)
                    {
                        html.Remove(html.Length - 1, 1);
                    }
                    if (dt.Rows.Count > 1)
                    {
                        html.Append($" <span class=\"mode-indicator\">(Multiple)</span>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("ace"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    html.Append($"<div class=\"ace-ids\">");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append($"<div class=\"ace-id\">{row["AceID"]}</div>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("documents"):
                    html.Append($"<div class=\"documents\">");
                    html.Append($"<div class=\"document-title\">{label}:</div>");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append($"<div class=\"document-item\"><strong>Type:</strong> {row["documenttypeDescription"]}</div>");
                        html.Append($"<div class=\"document-item\"><strong>Name:</strong> {row["Filename"]}</div>");
                    }
                    html.Append($"</div>");
                    break;
                case ("programOfStudy"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append(row["program"] + "<br/>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("programGoals"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    var counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn column in dt.Columns)
                        {
                            if (row[column] is bool)
                            {
                                if (Convert.ToBoolean(row[column]))
                                {
                                    html.Append(column + ", ");
                                    counter++;
                                }
                            }
                        }
                    }

                    if (counter > 1)
                    {
                        html.Remove(html.Length - 2, 2);
                        html.Append($" <span class=\"mode-indicator\">(Multiple)</span>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("programOfStudy"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    foreach (DataRow row in dt.Rows)
                    {
                        html.Append(row["program"] + "<br/>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                case ("programGoals"):
                    html.Append($"<div class=\"field-row\">");
                    html.Append($"<div class=\"field-label\">{label}:</div>");
                    html.Append($"<div class=\"field-value\">");
                    var counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn column in dt.Columns)
                        {
                            if (row[column] is bool)
                            {
                                if (Convert.ToBoolean(row[column]))
                                {
                                    html.Append(column + ", ");
                                    counter++;
                                }
                            }
                        }
                    }

                    if (counter > 1)
                    {
                        html.Remove(html.Length - 2, 2);
                        html.Append($" <span class=\"mode-indicator\">(Multiple)</span>");
                    }
                    html.Append($"</div>");
                    html.Append($"</div>");
                    break;
                default:
                    break;
            }

            return html.ToString();
        }

        protected void DuplicateStudentsGrid_ItemDataBound(object sender, GridItemEventArgs  e)
        {
            if (e.Item is GridDataItem dataItem)
            {
                int rowIndex = dataItem.ItemIndex;

                RadRadioButtonList radioButtons = (RadRadioButtonList)dataItem.FindControl("rblOptions");
                if (radioButtons != null)
                {
                    // Hides radbuttons every row except the first
                    if (rowIndex != 0)
                    {
                        radioButtons.Visible = false;
                    }
                    else
                    {
                        // Select first potential duplicate student by default
                        e.Item.Selected = true;
                    }
                }                
            }

        }

        protected void rbCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModalWithRefresh();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "closeParent", "CloseParentWindow();", true);
        }

        protected void rbApply_Click(object sender, EventArgs e)
        {
            string value = null;
            GridDataItem selectedItem = null;
            foreach (GridDataItem item in DuplicateStudentsGrid.MasterTableView.Items)
            {
                var rbl = item.FindControl("rblOptions") as Telerik.Web.UI.RadRadioButtonList;
                if (rbl != null && rbl.SelectedIndex != -1)
                {
                    value = rbl.SelectedValue;
                }
                if (item.Selected)
                {
                    selectedItem = item;
                }
                if (value != null && selectedItem != null)
                {
                    break;
                }
            }

            if (selectedItem == null)
            {
                selectedItem = DuplicateStudentsGrid.MasterTableView.Items[0];
            }

            switch (value)
            {
                case "rbtnKeep":
                    try
                    {
                        SetPotentialDuplicateFlag(System.Convert.ToInt32(hfVeteranID.Value), false);
                        if (DuplicateStudentsGrid.MasterTableView.Items.Count == 1)
                        {
                            SetPotentialDuplicateFlag(System.Convert.ToInt32(selectedItem["veteranID"].Text), false);
                        }
                        Session["Saved"] = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "refresh", "window.parent.location.href = window.parent.location.href;", true);
                    }
                    catch (Exception ex)
                    {
                        var userMessage = "An error occurred setting veteran as unique. " + Logger.GetStandardErrorMessageEnding();
                        Logger.LogException(ex,
                            userMessage,
                            null,
                            1,
                            0,
                            Convert.ToInt32(Session["UserID"]),
                            null);
                        lblError.Text = userMessage;
                        lblError.Visible = true;
                        rbApply.Visible = false;
                    }
                    break;
                case "rbtnCombine":
                    Session["PotentialDuplicateID"] = selectedItem["veteranID"].Text;
                    rwDuplicateStudentPresubmission.NavigateUrl = $"~/modules/popups/DuplicateStudentsPresubmission.aspx";

                    var script = @"function f(){$find('" + rwDuplicateStudentPresubmission.ClientID + @"').show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    break;
                case "rbtnDeletePotentialDuplicate":
                    try
                    {
                        DeleteSelectedStudent(System.Convert.ToInt32(selectedItem["veteranID"].Text));
                        if (GetPotentialDuplicateIDs().Count == 0)
                        {
                            SetPotentialDuplicateFlag(System.Convert.ToInt32(hfVeteranID.Value), false);
                        }
                        Session["Saved"] = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "refresh", "window.parent.location.href = window.parent.location.href;", true);
                    }
                    catch (Exception ex)
                    {
                        var userMessage = "An error occurred deleting veteran. " + Logger.GetStandardErrorMessageEnding();
                        Logger.LogException(ex,
                            userMessage,
                            null,
                            1,
                            0,
                            Convert.ToInt32(Session["UserID"]),
                            null);
                        lblError.Text = userMessage;
                        lblError.Visible = true;
                        rbApply.Visible = false;
                    }
                    
                    break;
                case "rbtnDeleteSelectedStudent":
                    try
                    {
                        Session.Remove("Saved");
                        DeleteSelectedStudent(System.Convert.ToInt32(hfVeteranID.Value));
                        ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseParentWindow();", true);
                    }
                    catch (Exception ex)
                    {
                        var userMessage = "An error occurred deleting veteran. " + Logger.GetStandardErrorMessageEnding();
                        Logger.LogException(ex,
                            userMessage,
                            null,
                            1,
                            0,
                            Convert.ToInt32(Session["UserID"]),
                            null);
                        lblError.Text = userMessage;
                        lblError.Visible = true;
                        rbApply.Visible = false;
                    }
                    break;
                default:
                    break;
            }

        }

        private void SetPotentialDuplicateFlag(int veteranID, bool flag)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (var cmd = new SqlCommand("UPDATE veteran SET IsPotentialDuplicate = @flag WHERE id = @id;", connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@id", veteranID));
                    cmd.Parameters.Add(new SqlParameter("@flag", flag));
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        adapter.SelectCommand = cmd;
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void DeleteSelectedStudent(int id)
        {
            var strCommand = "DELETE FROM [Veteran] WHERE [ID] = @ID";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(strCommand, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    cmd.Parameters.Add(new SqlParameter("@ID", id));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string DecryptVetID_SI(string encVetID)
        {
            string cipherVetID = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Decryt_VeteranID_Student_Intake", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", encVetID);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherVetID = (string)reader["Decrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherVetID;
        }
    }

}
