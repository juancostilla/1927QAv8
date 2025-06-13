// 855 - No Longer being used as of 6/11/2025

using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Collections.Generic;
using System.Diagnostics;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data.SqlClient;
using System.Linq;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using ems_app.Controllers;
using ems_app.modules.military;
using static ems_app.modules.military.StudentList;
using System.Web.Services.Description;
using DocumentFormat.OpenXml.ExtendedProperties;

public partial class ConfirmDuplicateStudent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
        }
    }
    protected void DuplicateStudentsGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
    {
        DuplicateStudentsGrid.DataSource = getNewStudents();
    }

    protected void DuplicateStudentsGrid_DetailTableDataBind(object sender, GridDetailTableDataBindEventArgs e)
    {
        var parentItem = e.DetailTableView.ParentItem;
        e.DetailTableView.DataSource = getExistingStudents(parentItem);
    }

    protected void DuplicateStudentsGrid_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem item = e.Item as GridDataItem;

            var radioButton1 = (RadRadioButton)item.FindControl("CancelRadioButton");
            var radioButton2 = (RadRadioButton)item.FindControl("OverwriteRadioButton");
            var radioButton3 = (RadRadioButton)item.FindControl("CreateRadioButton");

            if (radioButton1 != null)
            {
                radioButton1.CssClass = "RadioButton MasterGroup_" + item.OwnerTableView.ParentItem["StudentSessionID"].Text;
            }
            if (radioButton2 != null)
            {
                radioButton2.CssClass = "RadioButton MasterGroup_" + item.OwnerTableView.ParentItem["StudentSessionID"].Text;
            }
            if (radioButton3 != null)
            {
                radioButton3.CssClass = "RadioButton MasterGroup_" + item.OwnerTableView.ParentItem["StudentSessionID"].Text;
            }
        }
    }

    private DataTable getNewStudents()
    {
        var dt = new DataTable();

        dt.Columns.AddRange(new DataColumn[] {
            new DataColumn("FirstName", typeof(string)),
            new DataColumn("LastName", typeof(string)),
            new DataColumn("StudentSessionID", typeof(string))
        });

        var students = Session["NewStudents"] as List<Dictionary<string, object>>;
        var exactDuplicates = "";

        if (students != null)
        {
            for (int i = 0; i < students.Count(); i++)
            {
                var student = students[i];
                student["CatalogYear"] = getCatalogYear().ToString();
                var existingIDs = GetExistingStudentID(student["FirstName"].ToString(), student["LastName"].ToString(), student["CollegeID"].ToString());
                var isDuplicate = false;
                foreach (string id in existingIDs)
                {
                    var existingStudent = GetExistingStudentInformation(id, student["CollegeID"].ToString());

                    if (isExactDuplicate(student, existingStudent))
                    {
                        exactDuplicates += $"{student["FirstName"]} {student["LastName"]}, ";
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate)
                {
                    var tempRow = dt.NewRow();
                    tempRow["FirstName"] = student["FirstName"].ToString();
                    tempRow["LastName"] = student["LastName"].ToString();
                    tempRow["StudentSessionID"] = i.ToString();

                    dt.Rows.Add(tempRow);
                }
            }
            var div = (HtmlGenericControl)FindControl("exactDuplicates");
            
            if (exactDuplicates.Length > 1)
            {
                exactDuplicates = exactDuplicates.Substring(0, exactDuplicates.Length - 2);
                div.InnerText += exactDuplicates;
            }
            else
            {
                div.Visible = false;
            }
            
        }
        return dt;
    }

    private DataTable getExistingStudents(GridDataItem parentItem)
    {
        var dt = new DataTable();

        dt.Columns.AddRange(new DataColumn[] {
            new DataColumn("FirstName", typeof(string)),
            new DataColumn("LastName", typeof(string)),
            new DataColumn("StudentSessionID", typeof(string)),

            new DataColumn("NewEmail", typeof(string)),
            new DataColumn("NewCPLType", typeof(string)),
            new DataColumn("NewStudentID", typeof(string)),
            new DataColumn("NewBranch", typeof(string)),
            new DataColumn("NewACEIds", typeof(string)),

            new DataColumn("ExistingDateCreated", typeof(string)),
            new DataColumn("ExistingEmail", typeof(string)),
            new DataColumn("ExistingCPLType", typeof(string)),
            new DataColumn("ExistingStudentID", typeof(string)),
            new DataColumn("ExistingBranch", typeof(string)),
            new DataColumn("ExistingACEIds", typeof(string)),
            new DataColumn("VeteranID", typeof(string))
        });

        var students = Session["NewStudents"] as List<Dictionary<string, object>>;
        var temp = parentItem;
        if (students != null)
        {
            var student = students[System.Convert.ToInt32(parentItem.GetDataKeyValue("StudentSessionID"))];
            student["CatalogYear"] = getCatalogYear().ToString();
            var existingIDs = GetExistingStudentID(student["FirstName"].ToString(), student["LastName"].ToString(), student["CollegeID"].ToString());
            foreach (string id in existingIDs)
            {
                var existingStudent = GetExistingStudentInformation(id, student["CollegeID"].ToString());
                if (!isExactDuplicate(student, existingStudent))
                {
                    var tempRow = dt.NewRow();
                    tempRow["FirstName"] = student["FirstName"].ToString();
                    tempRow["LastName"] = student["LastName"].ToString();

                    tempRow["NewEmail"] = student["Email"].ToString();
                    tempRow["NewCPLType"] = student["CPLIds"].ToString();
                    tempRow["NewStudentID"] = student["StudentID"].ToString();
                    tempRow["NewBranch"] = student["Branch"].ToString();
                    tempRow["NewACEIds"] = student["ACEIDs"].ToString();

                    // Existing Student
                    // First Name, Last Name, Email, StudentID, Branch, CPLType(s), First 3 AceIds
                    tempRow["ExistingDateCreated"] = DateTime.Parse(existingStudent["CreatedOn"].ToString()).ToString("MM/dd/yyyy");
                    tempRow["ExistingEmail"] = existingStudent["Email"].ToString();
                    tempRow["ExistingCPLType"] = existingStudent["CPLIds"].ToString();
                    tempRow["ExistingStudentID"] = existingStudent["StudentID"].ToString();
                    tempRow["ExistingBranch"] = existingStudent["Branch"].ToString();
                    tempRow["ExistingACEIds"] = existingStudent["ACEIDs"].ToString();
                    tempRow["VeteranID"] = id;
                    tempRow["StudentSessionID"] = parentItem.GetDataKeyValue("StudentSessionID").ToString();

                    dt.Rows.Add(tempRow);
                }
            }
        }
        return dt;
    }

    private List<string> GetExistingStudentID(string firstName, string lastName, string collegeID)
    {
        var duplicateStudentIDs = new List<string>();
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT id FROM Veteran WHERE FirstName like '" + firstName + "' and LastName like '" + lastName+ "' and CollegeID = " + collegeID, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            duplicateStudentIDs.Add(row["id"].ToString());
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return duplicateStudentIDs;
    }

    private Dictionary<string, object> GetExistingStudentInformation(string id, string collegeID)
    {
        // Returns in this order:
        // First Name, Last Name, Email, StudentID, Branch, CPLType(s), First 3 AceIds
        var studentInformation = new Dictionary<string, object>();
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                // CreatedOn, First Name, Last Name, Email, StudentID, Branch
                using (SqlCommand command = new SqlCommand("SELECT v.CreatedOn, v.FirstName, v.LastName, v.Email, v.StudentID, ls.Description as Branch, ls.id as BranchID, v.CollegeID, v.MobilePhone, v.CatalogYear, v.TransferDestination FROM veteran v LEFT JOIN LookupService ls on v.ServiceID = ls.id WHERE v.id = " + id + " and v.CollegeID = " + collegeID, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        studentInformation.Add("CreatedOn", dt.Rows[0]["CreatedOn"].ToString());
                        studentInformation.Add("FirstName", dt.Rows[0]["FirstName"].ToString());
                        studentInformation.Add("LastName", dt.Rows[0]["LastName"].ToString());
                        studentInformation.Add("Email", dt.Rows[0]["Email"].ToString());
                        studentInformation.Add("StudentID", dt.Rows[0]["StudentID"].ToString());
                        studentInformation.Add("Branch", dt.Rows[0]["Branch"].ToString());
                        studentInformation.Add("BranchID", dt.Rows[0]["BranchID"].ToString());
                        studentInformation.Add("CollegeID", dt.Rows[0]["CollegeID"].ToString());
                        studentInformation.Add("MobilePhone", dt.Rows[0]["MobilePhone"].ToString());
                        studentInformation.Add("CatalogYear", dt.Rows[0]["CatalogYear"].ToString());
                        studentInformation.Add("TransferDestination", dt.Rows[0]["TransferDestination"].ToString());
                    }
                }
                // CPL Type(s)
                using (SqlCommand command = new SqlCommand("SELECT cpl.CPLTypeCode FROM VeteranCPLType vcpl LEFT JOIN CPLType cpl on vcpl.CPLType = cpl.id WHERE VeteranID = " + id, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    string cplTypes = "";
                    foreach (DataRow row in dt.Rows)
                    {
                        cplTypes += row["CPLTypeCode"] + ", ";
                    }
                    if (cplTypes.Length > 0)
                    {
                        cplTypes = cplTypes.Substring(0, cplTypes.Length - 2);
                    }
                    studentInformation.Add("CPLIds", cplTypes);
                }
                // Top 3 AceIDs
                using (SqlCommand command = new SqlCommand("SELECT TOP 3 AceID FROM VeteranACECourse WHERE VeteranID = " + id, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    string aceIDs = "";
                    foreach (DataRow row in dt.Rows)
                    {
                        aceIDs += row["AceID"].ToString() + "<br>";
                    }
                    if (aceIDs.Length > 0)
                    {
                        aceIDs = aceIDs.Substring(0, aceIDs.Length - 4);
                    }
                    studentInformation.Add("ACEIDs", aceIDs);
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return studentInformation;
    }

    private int getCatalogYear()
    {
        var catalogYearID = 0;
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT ID FROM LookupCatalogYear WHERE GETDATE() > StartDate AND GETDATE() < EndDate", connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        catalogYearID = System.Convert.ToInt32(dt.Rows[0]["ID"]);
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
        return catalogYearID;
    }

    private bool isExactDuplicate(Dictionary<string, object> student, Dictionary<string, object> existingStudent)
    {
        var isExact = true;

        foreach (string key in student.Keys)
        {
            // Student ID, Created By, and Notes don't matter if exact
            if (!key.Equals("StudentID") && !key.Equals("CreatedBy") && !key.Equals("Notes") && !key.Equals("BranchID") && !key.Equals("DDLGoals") && !key.Equals("DDLCPLType") && !key.Equals("DDLProgram") && !key.Equals("RCBModelLearning"))
            {
                // If key is Branch
                if (key.Equals("Branch"))
                {
                    // Default empty Branch/Service to Non-Military
                    if (string.IsNullOrWhiteSpace(student[key].ToString()) && !existingStudent[key].ToString().Equals("Non-Military"))
                    {
                        isExact = false;
                        break;
                    }
                    else if (student[key].ToString() != existingStudent[key].ToString())
                    {
                        isExact = false;
                        break;
                    }
                }
                // If key is CPLIds
                else if (key.Equals("CPLIds"))
                {
                    if (string.IsNullOrWhiteSpace(student[key].ToString()) && !existingStudent[key].ToString().Equals("M"))
                    {
                        isExact = false;
                        break;
                    }
                    else if (student[key].ToString() != existingStudent[key].ToString())
                    {
                        isExact = false;
                        break;
                    }
                }
                else
                {
                    if (student[key].ToString() != existingStudent[key].ToString())
                    {
                        isExact = false;
                        break;
                    }
                }
            }
        }
        // loop through dictionary of student and existing student
        // compare values for each key
        // if key is id, don't check
        // if there is one key that is not equal, break and isExact = false;
        return isExact;
    }

    protected void rbApply_Click(object sender, EventArgs e)
    {
        var studentsWithActionTaken = new List<int>();
        foreach (GridDataItem item in DuplicateStudentsGrid.Items)
        {
            int sessionID;
            if (!item.HasChildItems)
            {
                sessionID = System.Convert.ToInt32(item.OwnerTableView.ParentItem["StudentSessionID"].Text);

                var createRadioButton = (RadRadioButton)item.FindControl("CreateRadioButton");
                var ovewriteRadioButton = (RadRadioButton)item.FindControl("OverwriteRadioButton");
                var cancelRadioButton = (RadRadioButton)item.FindControl("CancelRadioButton");


                if (createRadioButton != null && createRadioButton.Checked == true)
                {
                    if (!studentsWithActionTaken.Contains(sessionID))
                    {
                        var veteranID = CreateStudent(sessionID);
                        var veteranIDEncrypted = EncryptVetID_SI(veteranID.ToString());
                        studentsWithActionTaken.Add(sessionID);

                        if ((Session["NewStudents"] as List<Dictionary<string, object>>).Count == 1)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "close", $"CloseModalLoadNewStudent('{veteranIDEncrypted}');", true);
                        }
                    }
                }
                else if (ovewriteRadioButton != null && ovewriteRadioButton.Checked == true)
                {
                    if (!studentsWithActionTaken.Contains(sessionID))
                    {
                        var veteranID = UpdateStudent(sessionID);
                        var veteranIDEncrypted = EncryptVetID_SI(veteranID.ToString());
                        studentsWithActionTaken.Add(sessionID);

                        if ((Session["NewStudents"] as List<Dictionary<string, object>>).Count == 1)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "close", $"CloseModalLoadNewStudent('{veteranIDEncrypted}');", true);
                        }
                    }
                }
                else if (cancelRadioButton != null && cancelRadioButton.Checked == true)
                {
                    studentsWithActionTaken.Add(sessionID);
                }
            }
        }

        Session.Remove("NewStudents");
        ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModalWithRefresh();", true);
    }

    protected void rbCancel_Click(object sender, EventArgs e)
    {
        Session.Remove("NewStudents");
        ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModalWithRefresh();", true);
    }

    private int CreateStudent(int index)
    {
        // add student
        // add student exhibit
        // add program goals
        // add cpl type
        // add learning mode
        // add program study
        var student = (Session["NewStudents"] as List<Dictionary<string, object>>)[index];
        var studentID = 0;
        if (string.IsNullOrWhiteSpace(student["BranchID"].ToString()))
        {
            student["BranchID"] = GetBranchID(student["Branch"].ToString()).ToString();
        }

        // Student
        studentID = AddVeteran(
            first_name: student["FirstName"].ToString() == "" ? null : student["FirstName"].ToString().Trim(),
            middle_name: string.Empty,
            last_name: student["LastName"].ToString() == "" ? null : student["LastName"].ToString().Trim(),
            student_id: student["StudentID"].ToString() == "" ? null : student["StudentID"].ToString().Trim(),
            mobile_phone: student["MobilePhone"].ToString() == "" ? null : student["MobilePhone"].ToString().Trim(),
            email: student["Email"].ToString() == "" ? null : student["Email"].ToString().Trim(),
            service_id: student["BranchID"].ToString() == "" ? 7 : System.Convert.ToInt32(student["BranchID"]),
            origin_id: 1,
            cpl_status: student["CPLIds"].ToString() == "" ? null : student["CPLIds"].ToString().Trim(),
            transfer_destination: student.ContainsKey("TransferDestination") ? student["TransferDestination"].ToString().Trim() : null,
            college_id: System.Convert.ToInt32(student["CollegeID"]),
            created_by: System.Convert.ToInt32(student["CreatedBy"]),
            notes: student["Notes"].ToString().Trim());

        // Add Student Exhibit
        ExhibitInfo exhibitInfo = GetExhibitInfo(student["ACEIDs"].ToString(), System.Convert.ToInt32(Session["CollegeID"]));
        if (exhibitInfo != null)
        {
            var start_date = !string.IsNullOrEmpty(exhibitInfo.StartDate) ? System.Convert.ToDateTime(exhibitInfo.StartDate) : (DateTime?)null;
            var end_date = !string.IsNullOrEmpty(exhibitInfo.EndDate) ? System.Convert.ToDateTime(exhibitInfo.EndDate) : (DateTime?)null;

            var veteran_exhibit_exists = CheckVeteranExhibitExists(exhibitInfo.ExhibitID, studentID);
            if (veteran_exhibit_exists == 0)
            {
                AddVeteranExhibit(student["ACEIDs"].ToString(), exhibitInfo.TeamRevd, start_date, start_date, studentID, exhibitInfo.ExhibitID, System.Convert.ToInt32(Session["CollegeID"]));
            }
        }

        UpdateGoalsCPLTypeLearningModeAndProgramStudy(student, studentID);
        return studentID;
    }


    private int GetBranchID(string branchName)
    {
        var branchID = 7;
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT id FROM LookupService WHERE Description like '" + branchName + "' or code like '" + branchName + "'", connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        branchID = System.Convert.ToInt32(dt.Rows[0]["id"]);
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
        return branchID;
    }
    private int UpdateStudent(int index)
    {
        // update student
        // update student exhibit
        // update program goals
        // update cpl type
        // update learning mode
        // update program study

        var student = (Session["NewStudents"] as List<Dictionary<string, object>>)[index];
        int studentID = System.Convert.ToInt32(GetExistingStudentID(student["FirstName"].ToString(), student["LastName"].ToString(), student["CollegeID"].ToString())[0]);

        // Student
        UpdateVeteran(
            //Student ID here is referring to the unique ID of the student within the database
            veteran_id: studentID,
            first_name: student["FirstName"].ToString() == "" ? null : student["FirstName"].ToString().Trim(),
            middle_name: string.Empty,
            last_name: student["LastName"].ToString() == "" ? null : student["LastName"].ToString().Trim(),
            //Student ID here is referring to the ID of the student at the college
            student_id: student["StudentID"].ToString() == "" ? null : student["StudentID"].ToString().Trim(),
            mobile_phone: student["MobilePhone"].ToString() == "" ? null : student["MobilePhone"].ToString().Trim(),
            email: student["Email"].ToString() == "" ? null : student["Email"].ToString().Trim(),
            service_id: student["BranchID"].ToString() == "" ? 7 : System.Convert.ToInt32(student["BranchID"]),
            origin_id: 1,
            transfer_destination: student.ContainsKey("TransferDestination") ? student["TransferDestination"].ToString().Trim() : null,
            college_id: System.Convert.ToInt32(student["CollegeID"]),
            updatedBy: System.Convert.ToInt32(student["CreatedBy"]),
            notes: student["Notes"].ToString().Trim());

        // Exhibit Info
        ExhibitInfo exhibitInfo = GetExhibitInfo(student["ACEIDs"].ToString(), System.Convert.ToInt32(Session["CollegeID"]));
        if (exhibitInfo != null)
        {
            var start_date = !string.IsNullOrEmpty(exhibitInfo.StartDate) ? System.Convert.ToDateTime(exhibitInfo.StartDate) : (DateTime?)null;
            var end_date = !string.IsNullOrEmpty(exhibitInfo.EndDate) ? System.Convert.ToDateTime(exhibitInfo.EndDate) : (DateTime?)null;

            var veteran_exhibit_exists = CheckVeteranExhibitExists(exhibitInfo.ExhibitID, studentID);
            if (veteran_exhibit_exists == 0)
            {
                AddVeteranExhibit(student["ACEIDs"].ToString(), exhibitInfo.TeamRevd, start_date, start_date, studentID, exhibitInfo.ExhibitID, System.Convert.ToInt32(Session["CollegeID"]));
            }
        }

        UpdateGoalsCPLTypeLearningModeAndProgramStudy(student, studentID);

        return studentID;
    }

    private void UpdateVeteran(int veteran_id, string first_name, string middle_name, string last_name, string mobile_phone, string email, int? service_id, string student_id, int college_id, string notes, int updatedBy, string transfer_destination = null, int? origin_id = null)
    {
        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            connection.Open();
            using (SqlCommand cmd = new SqlCommand("UpdateVeteran", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID", veteran_id));
                cmd.Parameters.Add(new SqlParameter("@FirstName", first_name));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", middle_name));
                cmd.Parameters.Add(new SqlParameter("@LastName", last_name));
                cmd.Parameters.Add(new SqlParameter("@StudentID", student_id));
                cmd.Parameters.Add(new SqlParameter("@MobilePhone", mobile_phone));
                cmd.Parameters.Add(new SqlParameter("@Email", email));
                cmd.Parameters.Add(new SqlParameter("@ServiceID", service_id));
                cmd.Parameters.Add(new SqlParameter("@OriginID", origin_id));
                cmd.Parameters.Add(new SqlParameter("@TransferDestination", transfer_destination));
                cmd.Parameters.Add(new SqlParameter("@CollegeID", college_id));
                cmd.Parameters.Add(new SqlParameter("@UpdatedBy", updatedBy));
                cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                cmd.ExecuteNonQuery();
            }
        }
    }

    private void UpdateGoalsCPLTypeLearningModeAndProgramStudy(Dictionary<string, object> student, int studentID)
    {
        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            connection.Open();

            // Program Goals
            if (student.ContainsKey("DDLGoals"))
            {
                using (SqlCommand cmd = new SqlCommand("UpdateveteranProgramGoal", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var collection = (IList<RadComboBoxItem>)student["DDLGoals"];
                    cmd.Parameters.AddWithValue("@VeteranID", studentID);
                    cmd.Parameters.AddWithValue("@LocalAAAS", collection.Any(x => x.Value == "0"));
                    cmd.Parameters.AddWithValue("@ADT", collection.Any(x => x.Value == "1"));
                    cmd.Parameters.AddWithValue("@CSU", collection.Any(x => x.Value == "2"));
                    cmd.Parameters.AddWithValue("@UC", collection.Any(x => x.Value == "3"));
                    cmd.Parameters.AddWithValue("@Certificate", collection.Any(x => x.Value == "4"));
                    cmd.Parameters.AddWithValue("@Private", collection.Any(x => x.Value == "5"));
                    cmd.Parameters.AddWithValue("@CareerAdvancement", collection.Any(x => x.Value == "6"));
                    cmd.Parameters.AddWithValue("@Other", collection.Any(x => x.Value == "7"));
                    cmd.ExecuteNonQuery();
                }
            }

            // CPL Types
            if (student.ContainsKey("DDLCPLType"))
            {
                var ids = string.Empty;
                foreach (RadComboBoxItem item in (IList<RadComboBoxItem>)student["DDLCPLType"])
                {
                    ids = ids + item.Value + ",";
                }
                if (ids.Length > 0)
                {
                    ids = ids.Substring(0, ids.Length - 1);
                }
                using (SqlCommand cmd = new SqlCommand("UpdateVeteranCPLType", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@VeteranID", studentID);
                    cmd.Parameters.AddWithValue("@CPLType", ids);
                    cmd.ExecuteNonQuery();
                }
            }

            // Learning Mode
            if (student.ContainsKey("RCBModelLearning"))
            {
                var ids = string.Empty;
                foreach (RadComboBoxItem item in (IList<RadComboBoxItem>)student["RCBModelLearning"])
                {
                    ids = ids + item.Value + ",";
                }
                if (ids.Length > 0)
                {
                    ids = ids.Substring(0, ids.Length - 1);
                }
                using (SqlCommand cmd = new SqlCommand("UpdateVeteranLearningMode", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@VeteranID", studentID);
                    cmd.Parameters.AddWithValue("@LearningMode", ids);
                    cmd.ExecuteNonQuery();
                }
            }

            //Program study
            if (student.ContainsKey("DDLProgram"))
            {
                var ids = string.Empty;
                foreach (RadComboBoxItem item in (IList<RadComboBoxItem>)student["DDLProgram"])
                {
                    ids = ids + item.Value + ",";
                }
                if (ids.Length > 0)
                {
                    ids = ids.Substring(0, ids.Length - 1);
                }

                using (SqlCommand cmd = new SqlCommand("UpdateVeteranProgramStudy", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@VeteranID", studentID);
                    cmd.Parameters.AddWithValue("@ProgramStudy", ids);
                    cmd.ExecuteNonQuery();
                }
            }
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
}