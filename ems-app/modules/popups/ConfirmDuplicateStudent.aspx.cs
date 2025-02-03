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

public partial class ConfirmDuplicateStudent : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void DuplicateStudentsGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
    {
        // Sample data structure for the grid
        var duplicateStudents = new List<DuplicateStudentPair>();

        var student = Session["NewStudent"] as List<string>;

        var duplicateID = GetExistingStudentID(student[0], student[1], student[6]);
        foreach (String id in duplicateID)
        {
            var existingStudent = GetExistingStudentInformation(id, student[6]);
            duplicateStudents.Add(new DuplicateStudentPair()
            {
                FirstName = student[0],
                LastName = student[1],

                NewEmail = student[2],
                NewCPLType = student[3],
                NewStudentID = student[4],
                NewBranch = student[5],

                // First Name, Last Name, Email, StudentID, Branch, CPLType(s), First 3 AceIds
                ExistingDateCreated = DateTime.Parse(existingStudent[0]).ToString("MM/dd/yyyy"),
                ExistingEmail = existingStudent[3],
                ExistingCPLType = existingStudent[6],
                ExistingStudentID = existingStudent[4],
                ExistingBranch = existingStudent[5],
                ExistingACEIds = existingStudent[7],
            });
        }
        //{
        //    new DuplicateStudentPair
        //    {
        //        FirstName = "George",
        //        LastName = "Washington",
        //        ExistingDateCreated = "1/2/23",
        //        ExistingEmail = "gwash@gmail.com",
        //        ExistingCPLType = "M",
        //        ExistingStudentID = "12345",
        //        ExistingBranch = "Navy",
        //        ExistingACEIds = "MOS-42A-001\nAR-1402-0169\nMOS-25B-002",

        //        // turn \n to <br>

        //        NewEmail = "gwash@gmail.com",
        //        NewCPLType = "M",
        //        NewStudentID = "12345",
        //        NewBranch = "Navy",
        //        NewACEIds = "MOS-42A-001\nAR-1402-0169\nMOS-25B-002"
        //    },
        //    new DuplicateStudentPair
        //    {
        //        FirstName = "Josh",
        //        LastName = "Peck",
        //        ExistingDateCreated = "1/2/23",
        //        ExistingEmail = "jpeck@gmail.com",
        //        ExistingCPLType = "M",
        //        ExistingStudentID = "12345",
        //        ExistingBranch = "Navy",
        //        ExistingACEIds = "MOS-42A-001\nAR-1402-0169\nMOS-25B-002",

        //        NewEmail = "jpeck@gmail.com",
        //        NewCPLType = "M",
        //        NewStudentID = "12345",
        //        NewBranch = "Navy",
        //        NewACEIds = "MOS-42A-001\nAR-1402-0169\nMOS-25B-002"
        //    }
        //    // Add more duplicate pairs as needed
        //};

        DuplicateStudentsGrid.DataSource = duplicateStudents;
    }

    private List<string> GetExistingStudentID(string firstName, string lastName, string collegeID)
    {
        var duplicateStudentIDs = new List<string>();
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT id FROM Veteran WHERE FirstName like '" + firstName + "' and LastName like '" + lastName+ "' and CollegeID =" + collegeID, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var temp = dt.Rows[i].ItemArray[0].ToString();
                            duplicateStudentIDs.Add(dt.Rows[i].ItemArray[0].ToString());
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

    private List<string> GetExistingStudentInformation(string id, string collegeID)
    {
        // Returns in this order:
        // First Name, Last Name, Email, StudentID, Branch, CPLType(s), First 3 AceIds
        var studentInformation = new List<string>();
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                // First Name, Last Name, Email, StudentID, Branch
                using (SqlCommand command = new SqlCommand("SELECT CreatedOn, FirstName, LastName, Email, StudentID, ls.Description as Branch FROM veteran v INNER JOIN LookupService ls on v.ServiceID = ls.id WHERE v.id = " + id + " and v.CollegeID = " + collegeID, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows[0].ItemArray.Count(); i++)
                        {
                            studentInformation.Add(dt.Rows[0].ItemArray[i].ToString());
                        }
                    }
                }
                // CPL Type(s)
                using (SqlCommand command = new SqlCommand("SELECT CONCAT(CPLTypeDescription, ' (', CPLTypeCode, ')') FROM VeteranCPLType INNER JOIN CPLType cpl on CPLType = cpl.id WHERE VeteranID = " + id, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    string cplTypes = "";
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows[0].ItemArray.Count(); i++)
                        {
                            cplTypes += dt.Rows[0].ItemArray[i].ToString() + ", ";
                        }
                        if (cplTypes.Length > 0)
                        {
                            cplTypes = cplTypes.Substring(0, cplTypes.Length - 2);
                        }
                    }
                    studentInformation.Add(cplTypes);
                }
                // Top 3 AceIDs
                using (SqlCommand command = new SqlCommand("SELECT TOP 3 AceID FROM VeteranACECourse WHERE VeteranID = " + id, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    string cplTypes = "";
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            cplTypes += dt.Rows[i].ItemArray[0].ToString() + "<br>";
                        }
                        if (cplTypes.Length > 0)
                        {
                            cplTypes = cplTypes.Substring(0, cplTypes.Length - 4);
                        }
                    }
                    studentInformation.Add(cplTypes);
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return studentInformation;
    }

    protected void ApplyButton_Click(object sender, EventArgs e)
    {
        foreach (GridDataItem item in DuplicateStudentsGrid.Items)
        {
            RadRadioButtonList radioButtonList = item.FindControl("ActionRadioList") as RadRadioButtonList;

            string selectedAction = radioButtonList.SelectedValue;

            if (selectedAction == "cancel" || string.IsNullOrWhiteSpace(selectedAction))
            {
                Debug.WriteLine("cancel");
                // cancel the operation
            }
            if (selectedAction == "overwrite")
            {
                Debug.WriteLine("overwrite");
                // overwrite old student profile
            }
            if (selectedAction == "create")
            {
                Debug.WriteLine("create");
                // create new student profile
            }
        }
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        Debug.WriteLine("cancel");
    }
}

public class DuplicateStudentPair
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string ExistingDateCreated { get; set; }
    public string ExistingEmail { get; set; }
    public string ExistingCPLType { get; set; }
    public string ExistingStudentID { get; set; }
    public string ExistingBranch { get; set; }
    public string ExistingACEIds { get; set; }

    public string NewEmail { get; set; }
    public string NewCPLType { get; set; }
    public string NewStudentID { get; set; }
    public string NewBranch { get; set; }
    public string NewACEIds { get; set; }
}