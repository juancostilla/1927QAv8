using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.com.hisoftware.api2;

namespace ems_app.modules.cpl
{
    public partial class Exhibits : System.Web.UI.Page
    {
        int fileId;
        byte[] fileData;
        string fileName;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlExhibit.Visible = false;
                pnlDocuments.Visible = false;
                rtEstimatedHours.Enabled = false;
                rtStartDate.Visible = false;
                rtEndDate.Visible = false;
                rtAceID.Visible = false;
                //divMAPCID.Visible = false;
                hfCollegeID.Value = Session["CollegeID"].ToString();
                if (Request["ID"] != null)
                {
                    ShowExhibit(Request["ID"]);
                    if (Request["success"] != null)
                    {
                        rnMessage.Text = "CPL Exhibit Successfully saved.";
                        rnMessage.Show();
                    }
                } else
                {
                    NewExhibit();
                }
            }
        }

        private void ShowExhibit(string id)
        {
            hfExhibitID.Value = id;
            GetExhibit(id);
            pnlExhibit.Visible = true;
            rtEstimatedHours.Enabled = true;
            rtUniformTitle.Enabled = false;
            rtTitleCode.Visible = false;
            rtbNotes.Enabled = true;
            rtCPLType.Visible = false;
            rtVersion.Visible = true;
            rtAceID.Visible = true;
            var url = $"'../reports/CPLExhibits.aspx?ExhibitID={hfExhibitID.Value}&CollegeID={hfCollegeID.Value}'";
            btnPrintExhibit.OnClientClick = $"javascript:OpenPopupWindow({url},1000,600,false)";
            rbUpdate.CausesValidation = false;
            rbUpdate.Text = "Update";
            pnlDocuments.Visible = true;
            //divMAPCID.Visible = true;
        }

        private void NewExhibit()
        {
            hfExhibitID.Value = "0";
            hfUserID.Value = Session["UserID"].ToString();
            //rtbTeamRevd.SelectedDate = DateTime.Now.AddDays(30);
            rtbTeamRevd.SelectedDate = DateTime.Now;
            rtStartDate.SelectedDate = DateTime.Now;
            rtEndDate.SelectedDate = null;
            rtVersion.Text = "1";
            rtRevision.Text = "001";
            btnPrintExhibit.Visible = false;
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
            List<string> courses = new List<string>();
            var collection = rcbCourses.CheckedItems;
            if (collection.Count != 0)
            {
                foreach (var item in collection)
                {
                    AddCourse(hfExhibitID.Value,hfCollegeID.Value, item.Value, hfUserID.Value);
                    courses.Add(item.Value);
                }
            }
            DataTable course_list = GetCoursesCreditRecommendations(string.Join(",", courses));
            if (course_list != null)
            {
                if (course_list.Rows.Count > 0)
                {
                    foreach (DataRow row in course_list.Rows)
                    {
                        AddCreditRecommendation(hfExhibitID.Value, hfCollegeID.Value, row["outline_id"].ToString(), row["CourseDescription"].ToString(), hfUserID.Value);
                    }
                }
            }
            GetExhibit(hfExhibitID.Value);
            rgCPLCourses.DataBind();
            rgCreditRecommendations.DataBind();
            ClearCourses();
        }

        public static int AddCourse(string exhibit_id, string college_id, string outline_id, string created_by)
        {
            int NewIdentifier = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "IF NOT EXISTS (SELECT * FROM [dbo].[CPLCourses] WHERE ExhibitID = @ExhibitID AND CollegeID = @CollegeID AND OutlineID = @OutlineID) BEGIN INSERT INTO [dbo].[CPLCourses] ([ExhibitID],[CollegeID],[OutlineID],[CreatedBy],[CreatedOn]) VALUES (@ExhibitID, @CollegeID, @OutlineID, @CreatedBy, GETDATE()) END";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@OutlineID", outline_id);
                    cmd.Parameters.AddWithValue("@CreatedBy", created_by);

                    try
                    {
                        connection.Open();

                        NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return NewIdentifier;
        }

        public static int AddCreditRecommendation(string exhibit_id, string college_id, string outline_id, string credit_recommendation, string created_by)
        {
            int NewIdentifier = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "INSERT INTO [dbo].[CPLCreditRecommendations] ([ExhibitID],[CollegeID],[OutlineID],[CreditRecommendation],[CreatedBy],[CreatedOn]) VALUES (@ExhibitID, @CollegeID, @OutlineID, @CreditRecommendation, @CreatedBy, GETDATE())";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@OutlineID", outline_id);
                    cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation);
                    cmd.Parameters.AddWithValue("@CreatedBy", created_by);

                    try
                    {
                        connection.Open();

                        NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return NewIdentifier;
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

        protected void rtUniformTitle_TextChanged(object sender, EventArgs e)
        {
            var result = rtUniformTitle.Text.Split(' ').Select(y => y[0]).ToList();
            if (result.Count > 3)
            {
                rtTitleCode.Text = String.Join("", result).Substring(0, 4).ToUpper();
            } else
            {
                rtTitleCode.Text = String.Join("", result).Substring(0, result.Count).ToUpper();
            }
            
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
                        rtAceID.Text = row["AceID"].ToString();
                        rtCPLName.Text = row["CPLName"].ToString();
                        rtUniformTitle.Text = row["Uniformtitle"].ToString();
                        rtLocalTitle.Text = row["LocalTitle"].ToString();
                        rtbNotes.Text = row["Notes"].ToString();
                        rcbCPLType.SelectedValue = row["CPLType"].ToString();
                        rcbModelLearning.SelectedValue = row["ModelOfLearning"].ToString();
                        rtbTeamRevd.SelectedDate = Convert.ToDateTime(row["TeamRevd"].ToString());
                        rtStartDate.SelectedDate = Convert.ToDateTime(row["StartDate"].ToString());
                        if (row["EndDate"].ToString() != "")
                        {
                            rtEndDate.SelectedDate = Convert.ToDateTime(row["EndDate"].ToString());
                        }
                        rtEstimatedHours.Text = row["EstimatedUnits"].ToString();
                        rtVersion.Text = row["VersionNumber"].ToString();
                        rtRevision.Text = row["Revision"].ToString();
                    }
                }
            }
        }

        private static DataTable GetCPLExhibit(string id)
        {
            DataTable dt = new DataTable();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand($"SELECT * FROM [dbo].[CPLExhibit] WHERE [id] = '{id}'", connection);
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

        private void Save()
        {
            int id = 0;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("AddCPLExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@AceID", hfAceID.Value == "" ? null : hfAceID.Value));
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", rtbTeamRevd.SelectedDate.ToString() == "" ? null : rtbTeamRevd.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", rtStartDate.SelectedDate.ToString() == "" ? null : rtStartDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", rtEndDate.SelectedDate.ToString() == "" ? null : rtEndDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@CPLType", rcbCPLType.SelectedValue == "" ? null : rcbCPLType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@ModelLearning", rcbModelLearning.SelectedValue == "" ? null : rcbModelLearning.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@CPLName", rtCPLName.Text == "" ? null : rtCPLName.Text));
                    cmd.Parameters.Add(new SqlParameter("@UniformTitle", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@LocalTitle", rtLocalTitle.Text == "" ? null : rtLocalTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@VersionNumber", rtVersion.Text == "" ? null : rtVersion.Text));
                    cmd.Parameters.Add(new SqlParameter("@Revision", rtRevision.Text == "" ? null : rtRevision.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@Notes", rtbNotes.Text == "" ? null : rtbNotes.Text));
                    cmd.Parameters.AddWithValue("@CreatedBy", hfUserID.Value);
                    cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);

                    cmd.ExecuteNonQuery();

                    id = Convert.ToInt32(outParm.Value);
                }
                hfExhibitID.Value = id.ToString();
            }
        }
        private void UpdateCPLExhibit()
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("UpdateCPLExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@AceID", hfAceID.Value == "" ? null : hfAceID.Value));
                    cmd.Parameters.Add(new SqlParameter("@AceID", rtAceID.Text == "" ? null : rtAceID.Text));
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", rtbTeamRevd.SelectedDate.ToString() == "" ? null : rtbTeamRevd.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", rtStartDate.SelectedDate.ToString() == "" ? null : rtStartDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", rtEndDate.SelectedDate.ToString() == "" ? null : rtEndDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@CPLType", rcbCPLType.SelectedValue == "" ? null : rcbCPLType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@ModelLearning", rcbModelLearning.SelectedValue == "" ? null : rcbModelLearning.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@CPLName", rtCPLName.Text == "" ? null : rtCPLName.Text));
                    cmd.Parameters.Add(new SqlParameter("@UniformTitle", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@LocalTitle", rtLocalTitle.Text == "" ? null : rtLocalTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@VersionNumber", rtVersion.Text == "" ? null : rtVersion.Text));
                    cmd.Parameters.Add(new SqlParameter("@Revision", rtRevision.Text == "" ? null : rtRevision.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text));
                    cmd.Parameters.Add(new SqlParameter("@Notes", rtbNotes.Text == "" ? null : rtbNotes.Text));
                    cmd.Parameters.AddWithValue("@UpdatedBy", hfUserID.Value);
                    cmd.Parameters.AddWithValue("@ID", hfExhibitID.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rbUpdate_Click(object sender, EventArgs e)
        {
            if (hfExhibitID.Value == "0")
            {
                //hfAceID.Value = $"{rtCPLType.Text}-{hfModeofLearningCode.Value}-{rtTitleCode.Text}-{rtVersion.Text}-{rtRevision.Text}";
                hfAceID.Value = $"{rtCPLType.Text}-{rtTitleCode.Text}-{rtVersion.Text}-{rtRevision.Text}";
                Save();
                Response.Redirect($"Exhibits.aspx?ID={hfExhibitID.Value}&success=true");
                
            } else
            {
                UpdateCPLExhibit();
                rnMessage.Text = "CPL Exhibit Successfully Updated.";
                rnMessage.Show();
            }
        }

        protected void rcbCPLType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //var result = rcbCPLType.SelectedItem.Text.Split(' ').Select(y => y[0]).ToList();
            var result = rcbCPLType.SelectedItem.Text.Substring(0, 1);
            rtCPLType.Text = String.Join("", result).ToUpper();
        }

        protected void rgCPLCourses_ItemDeleted(object sender, GridDeletedEventArgs e)
        {
            GetExhibit(hfExhibitID.Value);
            rgCreditRecommendations.DataBind();
        }

        protected void rgCreditRecommendations_ItemDeleted(object sender, GridDeletedEventArgs e)
        {
            GetExhibit(hfExhibitID.Value);
        }

        protected void rgCreditRecommendations_ItemUpdated(object sender, GridUpdatedEventArgs e)
        {
            GetExhibit(hfExhibitID.Value);
        }

        protected void rgCPLExhibitDocs_ItemCommand(object sender, GridCommandEventArgs e)
        {
            GridDataItem viewItem = e.Item as GridDataItem;
            if (e.CommandName == "Delete")
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM [CPLExhibitDocuments] WHERE id = @id", conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@id", viewItem["id"].Text);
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
                var id = viewItem["id"].Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", $"window.open('/modules/popups/ConfirmDownloadExhibit.aspx?ID={id}');", true);
            }
        }


        protected void btnComplete_Click(object sender, EventArgs e)
        {
            try
            {
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {
                    foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                    {
                        using (Stream stream = uploadedFile.InputStream)
                        {
                            byte[] fileBytes = new byte[stream.Length];
                            stream.Read(fileBytes, 0, Convert.ToInt32(stream.Length));

                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                SqlCommand cmd = new SqlCommand("INSERT INTO [CPLExhibitDocuments] ([FileName], [FileDescription],  [BinaryData], [CPLExhibitID], [CreatedBy]) VALUES (@FileName, @FileDescription, @BinaryData, @CPLExhibitID, @UserID)", conn);
                                conn.Open();
                                cmd.Parameters.AddWithValue("@FileName", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                                cmd.Parameters.AddWithValue("@FileDescription", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                                cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileBytes.Length).Value = fileBytes;
                                cmd.Parameters.AddWithValue("@CPLExhibitID", hfExhibitID.Value);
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
                                    RadWindowManager1.RadAlert("Upload completed", 330, 180, "Upload document",null);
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
                    //result = ((string)cmd.ExecuteScalar());
                    result = cmd.ExecuteScalar().ToString();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        protected void rcbModelLearning_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hfModeofLearningCode.Value = GetModeofLearningCode(Convert.ToInt32(rcbModelLearning.SelectedValue));
            var result = rcbCPLType.SelectedItem.Text.Substring(0, 1) + hfModeofLearningCode.Value.ToString();
            rtCPLType.Text = String.Join("", result).ToUpper();
        }
    }
}