using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Telerik.Web.UI;
using ems_app.Common.infrastructure;

namespace ems_app.modules.popups
{
    public partial class DuplicateStudentsPresubmission : System.Web.UI.Page
    {
        string _encryptedID;
        protected void Page_Load(object sender, EventArgs e)
        {
            hfVeteranID.Value = DecryptVetID_SI(Request["SelectedID"].ToString());
            hfDuplicateVeteranID.Value = DecryptVetID_SI(Request["PotentialID"].ToString());
            _encryptedID = Request["PotentialID"].ToString();
        }

        protected void rgConflicts_NeedDataSource(object sender, EventArgs e)
        {
            rgConflicts.DataSource = GetConflictingInformation();
            var studentName = GetStudentName();
            rgConflicts.MasterTableView.Columns.FindByUniqueName("DuplicateStudent").HeaderText = studentName;
            rgConflicts.MasterTableView.Columns.FindByUniqueName("SelectedStudent").HeaderText = studentName;
        }

        protected void rgConflicts_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem dataItem)
            {
                var rowValues = dataItem.DataItem as DataRowView;

                HashSet<string> seen = new HashSet<string>();
                seen.Add(string.Empty); // For rows with null values do not show

                foreach (var value in rowValues.Row.ItemArray)
                {
                    string val = value.ToString();
                    if (seen.Contains(val))
                    {
                        dataItem.Display = false;
                    }
                    else
                    {
                        seen.Add(val);
                    }
                }
            }
        }

        protected void rgConflicts_PreRender(object sender, EventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            foreach (GridDataItem dataItem in grid.Items)
            {
                if (dataItem.Display == true)
                {
                    return;
                }
            }
            rbApply_Click(sender, e);
        }
        private DataTable GetConflictingInformation()
        {
            // Student ID, Email Address, Phone Number, CPL Plan Year, and Branch
            var dt = new DataTable();
            try
            {
                // Get Temporary Data Table
                var dttemp = new DataTable();
                var sql = "SELECT StudentID as 'Student ID', Email, MobilePhone as 'Mobile Phone', lcy.CatalogYear as 'Catalog Year', ls.Description as 'Branch' FROM Veteran v FULL JOIN LookupCatalogYear lcy ON lcy.ID = v.CatalogYear FULL JOIN LookupService ls ON ls.id = ServiceID WHERE v.id = @id1 OR v.id = @id2 ORDER BY v.id";
                if (System.Convert.ToInt32(hfVeteranID.Value) < System.Convert.ToInt32(hfDuplicateVeteranID.Value))
                {
                    sql += " DESC";
                }
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id1", System.Convert.ToInt32(hfVeteranID.Value)));
                        cmd.Parameters.Add(new SqlParameter("@id2", System.Convert.ToInt32(hfDuplicateVeteranID.Value)));
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            connection.Open();
                            adapter.Fill(dttemp);
                        }
                    }
                }

                // Transpose the data table
                dt.Columns.Add("Field");
                dt.Columns.Add("DuplicateStudent");
                dt.Columns.Add("SelectedStudent");

                for (int i = 0; i < dttemp.Columns.Count; i++)
                {
                    DataRow newRow = dt.NewRow();
                    newRow[0] = dttemp.Columns[i].ColumnName;

                    for (int j = 0; j < dttemp.Rows.Count; j++)
                    {
                        newRow[j + 1] = dttemp.Rows[j][i];
                    }

                    dt.Rows.Add(newRow);
                }
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred retrieving conflicting information. " + Logger.GetStandardErrorMessageEnding();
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

            return dt;
        }

        private string GetStudentName()
        {
            var name = "";
            try
            {
                var sql = "SELECT CONCAT(FirstName, ' ', LastName) as Name FROM Veteran WHERE id = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        //cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@id", System.Convert.ToInt32(hfVeteranID.Value)));

                        connection.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                name = reader["Name"].ToString();
                                break;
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
            return name;
        }

        protected void rbCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "close", "closeWindowWithoutReload();", true);
        }

        protected void rbApply_Click(object sender, EventArgs e)
        {
            Dictionary<string, int> updateParams = new Dictionary<string, int>();
            DataTable dt = GetConflictingInformation();

            for (int i = 0; i < rgConflicts.Items.Count; i++)
            {
                GridDataItem item = rgConflicts.Items[i];
                RadioButton option1 = item.FindControl("DuplicateFieldGroup") as RadioButton;
                RadioButton option2 = item.FindControl("SelectedFieldGroup") as RadioButton;

                int selectedValue = 0; // By default, select the Selected Student

                // Only change selected value to 1 if the duplicate student parameter is explicitly selected
                // or if the value of the selected student is empty
                if (option1.Checked || String.IsNullOrWhiteSpace(dt.Rows[i][2].ToString()))
                {
                    selectedValue = 1;
                }
                updateParams.Add(dt.Rows[i][0].ToString(), selectedValue);
            }

            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("MergeVeterans", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@SelectedVeteranID", System.Convert.ToInt32(hfVeteranID.Value)));
                        cmd.Parameters.Add(new SqlParameter("@PotentialVeteranID", System.Convert.ToInt32(hfDuplicateVeteranID.Value)));

                        cmd.Parameters.Add(new SqlParameter("@StudentIDBit", updateParams["Student ID"] == 1 ? true : false));
                        cmd.Parameters.Add(new SqlParameter("@EmailBit", updateParams["Email"] == 1 ? true : false));
                        cmd.Parameters.Add(new SqlParameter("@MobilePhoneBit", updateParams["Mobile Phone"] == 1 ? true : false));
                        cmd.Parameters.Add(new SqlParameter("@CatalogYearBit", updateParams["Catalog Year"] == 1 ? true : false));
                        cmd.Parameters.Add(new SqlParameter("@BranchBit", updateParams["Branch"] == 1 ? true : false));

                        cmd.ExecuteNonQuery();
                    }
                }
                Session["Saved"] = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "redirect", $"top.location.href = '../military/Student.aspx?VeteranID={_encryptedID}'", true);
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred merging veterans. " + Logger.GetStandardErrorMessageEnding();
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

        }
        private static string EncryptVetID_SI(string veteranID)
        {
            string cipherVetID = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Encrypt_VeteranID_Student_Intake", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", veteranID);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherVetID = (string)reader["Encrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherVetID;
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

