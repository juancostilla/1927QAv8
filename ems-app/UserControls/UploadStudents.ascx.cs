using DocumentFormat.OpenXml.Spreadsheet;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Telerik.Web.UI;
using Telerik.Windows.Documents.Spreadsheet.Model;
using static ems_app.modules.military.StudentList;

namespace ems_app.UserControls
{
    public partial class UploadStudents : System.Web.UI.UserControl
    {
        static int _MenuID = 64;

        private DataTable _studentsLocalTable;
        private List<string> _rowNumError = new List<string>();
        // valid values for columns
        private string[] _cplTypeAllowed = new string[] { "m", "ic", "pr", "we", "sa", "cx", "hsa", "nctc", "o" };
        private string[] _learningModeAllowed = new string[] { "m", "i", "a", "h", "n", "p", "g", "s", "v", "j", "o" };
        private string[] _programGoalsAllowed = new string[] { "", "local aa/as", "adt", "csu", "uc", "certificate", "private", "career advancement", "other" };
        private string[] _militaryBranchAllowed = new string[] { "", "army", "navy", "air force", "coast guard", "marine corps", "space force", "non-military" };
        private string[] _cplYearAllowed = new string[] { "2015-2016", "2016-2017", "2017-2018", "2018-2019", "2019-2020", "2020-2021", "2021-2022", "2022-2023", "2023-2024", "2024-2025", "2025-2026" };
        
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlStudentList.Visible = false;
            pnlError.Visible = false;
            pnlWarning.Visible = false;
            pnlSuccess.Visible = false;
            pnlUpload.Style["display"] = "block";

            // set the async postback timeout to 60 minutes in case uploading the file takes a long time
            var rsm = (RadScriptManager)Page.Master.FindControl("RadScriptManager1");
            rsm.AsyncPostBackTimeout = 3600;

            if (!IsPostBack)
            {
                ViewState["ErrorCount"] = 0;
                ViewState["CancelUpload"] = false;
                ViewState["RowNumError"] = null;
                InitializeLocalDataTable();
            }
            else
            {
                LoadRowNumErrorFromViewState();
            }
        }

        private void InitializeLocalDataTable()
        {
            _studentsLocalTable = new DataTable();

            _studentsLocalTable.Columns.Add("#", typeof(int));
            _studentsLocalTable.Columns.Add("StudentID", typeof(int));
            _studentsLocalTable.Columns.Add("FirstName", typeof(string));
            _studentsLocalTable.Columns.Add("LastName", typeof(string));
            _studentsLocalTable.Columns.Add("Email", typeof(string));
            _studentsLocalTable.Columns.Add("Phone", typeof(string));
            _studentsLocalTable.Columns.Add("CPLType", typeof(string));
            _studentsLocalTable.Columns.Add("LearningMode", typeof(string));
            _studentsLocalTable.Columns.Add("MilitaryBranch", typeof(string));
            _studentsLocalTable.Columns.Add("ProgramOfStudy", typeof(string));
            _studentsLocalTable.Columns.Add("ProgramGoals", typeof(string));
            _studentsLocalTable.Columns.Add("TransferDestination", typeof(string));
            _studentsLocalTable.Columns.Add("Notes", typeof(string));
            _studentsLocalTable.Columns.Add("MAPExhibitID", typeof(string));
            _studentsLocalTable.Columns.Add("CPLPlanYear", typeof(string));

            ViewState["LocalDataTable"] = _studentsLocalTable;
        }

        public event EventHandler FileUploaded;

        public string SampleFilePath
        {
            get
            {
                return lnkSampleFile.NavigateUrl;
            }
            set
            {
                lnkSampleFile.NavigateUrl = value;
            }
        }

        public string ErrorMessage
        {
            get
            {
                return lblErrorMessage.Text;
            }
            set
            {
                lblErrorMessage.Text = value;
                pnlError.Visible = true;
            }
        }

        public string WarningMessage
        {
            get
            {
                return lblWarningMessage.Text;
            }
            set
            {
                lblWarningMessage.Text = value;
                pnlWarning.Visible = true;
            }
        }

        public string SuccessMessage
        {
            get
            {
                return lblSuccessMessage.Text;
            }
            set
            {
                lblSuccessMessage.Text = value;
                pnlSuccess.Visible = true;
            }
        }


        public bool DeleteAndReplaceWarning
        {
            get
            {
                return pnlDeleteAndReplaceWarning.Visible;
            }
            set
            {
                pnlDeleteAndReplaceWarning.Visible = value;
            }
        }

        public bool ShowPanel
        {
            get
            {
                return pnlUpload.Visible;
            }
            set
            {
                pnlUpload.Visible = value;
            }
        }

        protected void radUpload_CheckedChanged(object sender, EventArgs e)
        {
            pnlEdit.Visible = false;
        }

        private bool ValidateHeaders(string[] headerCells, string[] headerColumnNames)
        {
            if (headerCells.Length < headerColumnNames.Length)
            {
                return false;
            }
            for (int i = 0; i < headerColumnNames.Length; i++)
            {
                if (!headerCells[i].Equals(headerColumnNames[i], StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }


        protected void rauUploadFile_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
        {
            ViewState["RowNumError"] = null;
            _rowNumError = new List<string>();

            using (StreamReader sr = new StreamReader(e.File.InputStream))
            {
                StringBuilder currentLine = new StringBuilder();
                bool insideQuotes = false;

                // Read uploaded file and write it to DataTable
                //StreamReader sr = new StreamReader(e.File.InputStream);
                // Get Coloumns and initialize row number column
                string[] rowNumberArray = new string[1];
                rowNumberArray[0] = "#";
                string line = sr.ReadLine();

                // Check if first line is the key
                while (string.IsNullOrEmpty(line))
                {
                    line = sr.ReadLine();
                }

                // Remove line breaks from the header
                line = line.Replace("\r", "").Replace("\n", "");
                string[] csvArray = rowNumberArray.Concat(line.Split(',')).ToArray(); // Header array with number column

                DataTable dt = new DataTable();
                DataRow row;

                for (int i = 0; i < csvArray.Length; i++)
                {
                    csvArray[i] = csvArray[i].Replace("*", "").Replace("ProgramControlNumber", "ProgramOfStudy");
                }
                foreach (string dc in csvArray)
                {
                    dt.Columns.Add(new DataColumn(dc));
                }

                string[] requiredColumns = new string[] {
                    "#",
                    "LastName",
                    "FirstName",
                    "StudentID",
                    "Email",
                    "Phone",
                    "CPLType",
                    "LearningMode",
                    "MilitaryBranch",
                    "ProgramOfStudy",
                    "ProgramGoals",
                    "TransferDestination",
                    "Notes",
                    "MAPExhibitID",
                    "CPLPlanYear" };

                // Check if upload doc matches columns
                if (!ValidateHeaders(csvArray, requiredColumns))
                {
                    ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                    return;
                }

                // Iterate file and add row number column count
                int j = 1;
                while (!sr.EndOfStream)
                {
                    line = sr.ReadLine();
                    line = Regex.Replace(line, @"\r\n|\r|\n", "");

                    // Check if the line contains an opening or closing quote
                    if (line.Contains("\""))
                    {
                        insideQuotes = !insideQuotes;
                    }

                    currentLine.Append(line);

                    if (!insideQuotes)
                    {
                        string processedLine = currentLine.ToString();
                        processedLine = processedLine.Replace("\"", "");
                        currentLine.Clear();

                        rowNumberArray[0] = j.ToString();
                        csvArray = rowNumberArray.Concat(processedLine.Split(',')).ToArray();
                        if (csvArray.Length == dt.Columns.Count && !csvArray[1].ToString().Contains("Key:") && !csvArray.Skip(1).All(string.IsNullOrEmpty))
                        {
                            row = dt.NewRow();
                            row.ItemArray = csvArray;
                            dt.Rows.Add(row);
                            j++;
                        }
                    }
                }

                sr.Close();

                // Add leading zeros to ProgramControlNumber
                foreach (DataRow dtRow in dt.Rows)
                {
                    if (dtRow["ProgramOfStudy"] != DBNull.Value && !string.IsNullOrEmpty(dtRow["ProgramOfStudy"].ToString()))
                    {
                        dtRow["ProgramOfStudy"] = dtRow["ProgramOfStudy"].ToString().PadLeft(5, '0');
                    }
                }

                // Save the DataTable to the ViewState for later use
                ViewState["LocalDataTable"] = dt;

                // Bind the DataTable to the grid
                pnlStudentList.Visible = true;

                rgStudentUpload.DataSource = dt;
                rgStudentUpload.DataBind();
            }

            
        }

        protected void btnSubmitUpload_Click(object sender, EventArgs e)
        {
            // Upload data that's in the grid.

            
        }

        protected void rgStudentUpload_ItemDataBound(object sender, GridItemEventArgs e)
        {
            // Validate Cells
            if (e.Item is GridDataItem)
            {
                bool errorInRow = false;

                GridDataItem dataBoundItem = e.Item as GridDataItem;

                if (string.IsNullOrEmpty(dataBoundItem["LastName"].Text) || dataBoundItem["LastName"].Text == "&nbsp;")
                {
                    var test = dataBoundItem["LastName"].Text;
                    dataBoundItem["LastName"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["LastName"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (string.IsNullOrEmpty(dataBoundItem["FirstName"].Text) || dataBoundItem["FirstName"].Text == "&nbsp;")
                {
                    dataBoundItem["FirstName"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["FirstName"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                else if (string.IsNullOrEmpty(dataBoundItem["Email"].Text) || dataBoundItem["Email"].Text == "&nbsp;" || !dataBoundItem["Email"].Text.Contains("@"))
                {
                    dataBoundItem["Email"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["Email"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (string.IsNullOrEmpty(dataBoundItem["CPLType"].Text) || dataBoundItem["CPLType"].Text == "&nbsp;" || !dataBoundItem["CPLType"].Text.Split(';').All(element => _cplTypeAllowed.Contains(element.Trim().ToLower())))
                {
                    dataBoundItem["CPLType"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["CPLType"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (string.IsNullOrEmpty(dataBoundItem["LearningMode"].Text) || dataBoundItem["LearningMode"].Text == "&nbsp;" || !dataBoundItem["LearningMode"].Text.Split(';').All(element => _learningModeAllowed.Contains(element.Trim().ToLower())))
                {
                    dataBoundItem["LearningMode"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["LearningMode"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (!_cplYearAllowed.Contains(dataBoundItem["CPLPlanYear"].Text) || string.IsNullOrEmpty(dataBoundItem["CPLPlanYear"].Text) || dataBoundItem["CPLPlanYear"].Text == "&nbsp;")
                {
                    dataBoundItem["CPLPlanYear"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["CPLPlanYear"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }

                if (!dataBoundItem["MilitaryBranch"].Text.Split(';').All(element => _militaryBranchAllowed.Contains(element.Trim().ToLower())) && !string.IsNullOrEmpty(dataBoundItem["MilitaryBranch"].Text) && dataBoundItem["MilitaryBranch"].Text != "&nbsp;")
                {
                    dataBoundItem["MilitaryBranch"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["MilitaryBranch"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (!dataBoundItem["ProgramGoals"].Text.Split(';').All(element => _programGoalsAllowed.Contains(element.Trim().ToLower())) && !string.IsNullOrEmpty(dataBoundItem["ProgramGoals"].Text) && dataBoundItem["ProgramGoals"].Text != "&nbsp;")
                {
                    dataBoundItem["ProgramGoals"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["ProgramGoals"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                if (!dataBoundItem["MAPExhibitID"].Text.Split(';').All(element => element.Trim().Substring(0, 3).ToLower().Contains("map") || element.Trim().Substring(0, 3).ToLower().Contains("cpl")) && !string.IsNullOrEmpty(dataBoundItem["MAPExhibitID"].Text) && dataBoundItem["MAPExhibitID"].Text != "&nbsp;") // check if each element contains "map"
                {
                    dataBoundItem["MAPExhibitID"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["MAPExhibitID"].BackColor = System.Drawing.Color.LightSalmon;
                    errorInRow = true;
                }
                var dataItem = dataBoundItem.DataItem as DataRowView;
                if (dataItem != null)
                {
                    string programOfStudy = dataItem["ProgramOfStudy"].ToString().Trim();

                    if (!programOfStudy.Split(';').All(element => element.Trim().All(char.IsDigit) || !string.IsNullOrEmpty(element) || element != "&nbsp;")) // Check if it's a string
                    {
                        dataBoundItem["ProgramOfStudy"].ForeColor = System.Drawing.Color.Red;
                        dataBoundItem["ProgramOfStudy"].BackColor = System.Drawing.Color.LightSalmon;
                        errorInRow = true;
                    }
                }
                if (errorInRow)
                {
                    dataBoundItem["#"].ForeColor = System.Drawing.Color.Red;
                    dataBoundItem["#"].BackColor = System.Drawing.Color.LightSalmon;

                    if (_rowNumError[0] == "")
                    {
                        _rowNumError.RemoveAt(0);
                    }
                    divErrorMessage.InnerHtml = "<i class=\"fa-regular fa-circle-exclamation\" style=\"font-weight: 500; font-size: 14px;\"></i>  Highlighted fields are either empty or contain invalid information. Please update accordingly and select \"<i class=\"fa-solid fa-floppy-disk\"></i>  Save changes\".<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Row(s) that contain errors: " + String.Join(", ", _rowNumError);

                    if (pnlStudentListError != null)
                        pnlStudentListError.Visible = true;

                    SaveRowNumErrorToViewState();
                }
                else if (_rowNumError.Contains(dataBoundItem["#"].Text))
                {
                    _rowNumError.Remove(dataBoundItem["#"].Text);
                    ViewState["ErrorCount"] = _rowNumError.Count;
                    if (!_rowNumError.Contains(dataBoundItem["#"].Text))
                    {
                        _rowNumError.Add(dataBoundItem["#"].Text);
                        ViewState["ErrorCount"] = _rowNumError.Count;
                    }

                    if (_rowNumError[0] == "")
                    {
                        _rowNumError.RemoveAt(0);
                    }
                    divErrorMessage.InnerHtml = "<i class=\"fa-regular fa-circle-exclamation\" style=\"font-weight: 500; font-size: 14px;\"></i>  Highlighted fields are either empty or contain invalid information. Please update accordingly and select \"<i class=\"fa-solid fa-floppy-disk\"></i>  Save changes\".<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Row(s) that contain errors: " + String.Join(", ", _rowNumError);

                    if (pnlStudentListError != null)
                        pnlStudentListError.Visible = true;

                    SaveRowNumErrorToViewState();
                }
                else if (_rowNumError.Contains(dataBoundItem["#"].Text))
                {
                    _rowNumError.Remove(dataBoundItem["#"].Text);
                    ViewState["ErrorCount"] = _rowNumError.Count;

                    SaveRowNumErrorToViewState();
                }
            }
        }

        private void SaveRowNumErrorToViewState()
        {
            ViewState["RowNumError"] = string.Join(",", _rowNumError);

            if (ViewState["RowNumError"].ToString().Length >= 2 && ViewState["RowNumError"].ToString().Substring(0, 2) == ", " )
            {
                ViewState["RowNumError"] = ViewState["RowNumError"].ToString().Remove(0, 2);
            }
        }

        private void LoadRowNumErrorFromViewState()
        {
            if (ViewState["RowNumError"] != null)
            {
                _rowNumError = ViewState["RowNumError"].ToString().Split(',').ToList();
            }
        }

        protected void rbUploadRadGridData_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            foreach (GridColumn column in rgStudentUpload.MasterTableView.Columns)
            {
                if (column is GridBoundColumn)
                {
                    dt.Columns.Add(column.UniqueName);
                }
            }

            foreach (GridDataItem item in rgStudentUpload.MasterTableView.Items)
            {
                DataRow dr = dt.NewRow();
                foreach (DataColumn column in dt.Columns)
                {
                    dr[column.ColumnName] = item[column.ColumnName].Text;
                }
                dt.Rows.Add(dr);
            }
        }

        private void SaveDataToDatabase(DataTable dt)
        {
            dt.Columns.Remove("#");

            try
            {
                // Save data to database
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("spBatchStudentUpload", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 900;

                        SqlParameter param = new SqlParameter();
                        param.ParameterName = "@StudentData";
                        param.SqlDbType = SqlDbType.Structured;
                        param.TypeName = "dbo.StudentDataType";
                        param.Value = dt;
                        cmd.Parameters.Add(param);

                        SqlParameter collegeIDParam = new SqlParameter();
                        collegeIDParam.ParameterName = "@CollegeID";
                        collegeIDParam.SqlDbType = SqlDbType.Int;
                        collegeIDParam.Value = (int)Session["CollegeID"];
                        cmd.Parameters.Add(collegeIDParam);

                        SqlParameter userIDParam = new SqlParameter();
                        userIDParam.ParameterName = "@UserID";
                        userIDParam.SqlDbType = SqlDbType.Int;
                        userIDParam.Value = (int)Session["UserID"];
                        cmd.Parameters.Add(userIDParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                Logger.LogTrackingEvent(null,
                                     "Upload Multiple Students",
                                     $"# Student= {dt.Rows.Count}",
                                     Logger.ApplicationLogType.UploadMultipleStudents,
                                     _MenuID,
                                     Int32.Parse(Session["UserID"].ToString()),
                                     "Upload Students");
            }
            catch (SqlException ex)
            {
                // Log the exception details
                ErrorMessage = $"SQL Error: {ex.Message}";
                // Optionally, rethrow or handle the exception as needed
                throw;
            }
            catch (Exception ex)
            {
                // Log the exception details
                ErrorMessage = $"General Error: {ex.Message}";
                // Optionally, rethrow or handle the exception as needed
                Logger.LogException(ex,
                           $"Error Upload Multiple Students",
                           "",
                           Logger.ApplicationLogType.Error,
                           _MenuID,
                           Int32.Parse(Session["UserID"].ToString()),
                           "Upload CPL Docs Button", null);
                throw;
            }

        }

        private void CheckGridForErrors()
        {
            // Your condition-checking logic here
            if ((int)ViewState["ErrorCount"] > 0)
            {
                // Perform actions based on the condition
                pnlStudentListError.Visible = true;
            }
            else
            {
                pnlStudentListError.Visible = false;
                pnlStudentList.Visible = false;

                rgStudentUpload.DataSource = null;
                rgStudentUpload.Rebind();
                SaveDataToDatabase(ViewState["LocalDataTable"] as DataTable);
                pnlUpload.Visible = false;
                pnlSuccess.Visible = true;
                lblSuccessMessage.Text = "Successfully Uploaded Student Data";

                ViewState["LocalDataTable"] = null;
                ViewState["ErrorCount"] = 0;

                // Refresh student list table
                RefreshStudentList();
            }
        }

        public void RefreshStudentList()
        {
            modules.military.StudentList studentList = this.Page as modules.military.StudentList;
            studentList.RebindStudentList();
        }

        protected void rbUploadRadGridDataCancel_Click(object sender, EventArgs e)
        {
            pnlStudentList.Visible = false;
            ViewState["CancelUpload"] = true;
            ViewState["LocalDataTable"] = null;
            ViewState["ErrorCount"] = 0;
            ViewState["RowNumError"] = null;

            rgStudentUpload.DataSource = null;
            rgStudentUpload.DataBind();
        }

        protected void rgStudentUpload_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {
            _studentsLocalTable = ViewState["LocalDataTable"] as DataTable;

            foreach (GridBatchEditingCommand command in e.Commands)
            {
                if (command.Type == GridBatchEditingCommandType.Update)
                {
                    string rowNumber = command.OldValues["#"].ToString();
                    DataRow[] rows = _studentsLocalTable.AsEnumerable().Where(row => row.Field<string>("#") == rowNumber).ToArray();
                     
                    if (rows.Length > 0)
                    {
                        DataRow row = rows[0];
                        foreach (DictionaryEntry entry in command.NewValues)
                        {
                            row[entry.Key.ToString()] = entry.Value;
                        }
                    }

                    if (command.NewValues.Contains("ProgramOfStudy") && command.NewValues["ProgramOfStudy"].ToString().Contains("-"))
                    {
                        string programOfStudy = command.NewValues["ProgramOfStudy"]?.ToString();
                        string[] programOfStudyArray = programOfStudy.Split(',');

                        List<string> processedValues = new List<string>();
                        foreach (string value in programOfStudyArray)
                        {
                            string trimmedValue = value.Trim();
                            if (!string.IsNullOrEmpty(trimmedValue))
                            {
                                string[] programControlNumber = trimmedValue.Split('-');
                                processedValues.Add(programControlNumber[programControlNumber.Length - 1]);
                            }
                        }

                        string joinedProgramOfStudy = string.Join(";", processedValues);

                        // Update the DataTable
                        rowNumber = command.OldValues["#"].ToString();
                        rows = _studentsLocalTable.AsEnumerable().Where(row => row.Field<string>("#") == rowNumber).ToArray();
                        if (rows.Length > 0)
                        {
                            rows[0]["ProgramOfStudy"] = joinedProgramOfStudy;
                        }
                    }
                }
            }
            ViewState["LocalDataTable"] = _studentsLocalTable;

            pnlStudentList.Visible = true;
            rgStudentUpload.DataSource = _studentsLocalTable;
            rgStudentUpload.Rebind();
        }

        protected void rgStudentUpload_DataBound(object sender, EventArgs e)
        {
            if (rgStudentUpload.Items.Count > 0 && !(bool)ViewState["CancelUpload"] && (int)ViewState["ErrorCount"] == 0)
                CheckGridForErrors();
        }
    }
}