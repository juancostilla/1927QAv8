using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.cpl
{
    public partial class Exhibits : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlExhibit.Visible = false;
                rtEstimatedHours.Enabled = false;
                rtEndDate.Visible = false;
                rtAceID.Visible = false;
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
            rtCPLType.Visible = false;
            rtVersion.Visible = false;
            rtAceID.Visible = true;
            var url = $"'../reports/CPLExhibits.aspx?ExhibitID={hfExhibitID.Value}&CollegeID={hfCollegeID.Value}'";
            btnPrintExhibit.OnClientClick = $"javascript:OpenPopupWindow({url},1000,600,false)";
            rbUpdate.CausesValidation = false;
            rbUpdate.Text = "Update";
        }

        private void NewExhibit()
        {
            hfExhibitID.Value = "0";
            hfUserID.Value = Session["UserID"].ToString();
            rtbTeamRevd.SelectedDate = DateTime.Now.AddDays(30);
            rtStartDate.SelectedDate = DateTime.Now;
            rtEndDate.SelectedDate = null;
            rtVersion.Text = "001";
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
                        rcbCPLType.SelectedValue = row["CPLType"].ToString();
                        rtbTeamRevd.SelectedDate = Convert.ToDateTime(row["TeamRevd"].ToString());
                        rtStartDate.SelectedDate = Convert.ToDateTime(row["StartDate"].ToString());
                        if (row["EndDate"].ToString() != "")
                        {
                            rtEndDate.SelectedDate = Convert.ToDateTime(row["EndDate"].ToString());
                        }
                        rtEstimatedHours.Text = row["EstimatedUnits"].ToString();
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
                    cmd.Parameters.Add(new SqlParameter("@CPLName", rtCPLName.Text == "" ? null : rtCPLName.Text));
                    cmd.Parameters.Add(new SqlParameter("@UniformTitle", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@LocalTitle", rtLocalTitle.Text == "" ? null : rtLocalTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@VersionNumber", rtVersion.Text == "" ? null : rtVersion.Text));
                    cmd.Parameters.Add(new SqlParameter("@Revision", rtRevision.Text == "" ? null : rtRevision.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text.Trim()));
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
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", rtbTeamRevd.SelectedDate.ToString() == "" ? null : rtbTeamRevd.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", rtStartDate.SelectedDate.ToString() == "" ? null : rtStartDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", rtEndDate.SelectedDate.ToString() == "" ? null : rtEndDate.SelectedDate.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@CPLType", rcbCPLType.SelectedValue == "" ? null : rcbCPLType.SelectedValue));
                    cmd.Parameters.Add(new SqlParameter("@CPLName", rtCPLName.Text == "" ? null : rtCPLName.Text));
                    cmd.Parameters.Add(new SqlParameter("@UniformTitle", rtUniformTitle.Text == "" ? null : rtUniformTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@LocalTitle", rtLocalTitle.Text == "" ? null : rtLocalTitle.Text));
                    cmd.Parameters.Add(new SqlParameter("@VersionNumber", rtVersion.Text == "" ? null : rtVersion.Text));
                    cmd.Parameters.Add(new SqlParameter("@Revision", rtRevision.Text == "" ? null : rtRevision.Text));
                    cmd.Parameters.Add(new SqlParameter("@EstimatedUnits", rtEstimatedHours.Text == "" ? null : rtEstimatedHours.Text));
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
                hfAceID.Value = $"{rtCPLType.Text}-{rtTitleCode.Text}-{rtVersion.Text}";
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
            var result = rcbCPLType.SelectedItem.Text.Split(' ').Select(y => y[0]).ToList();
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
    }
}