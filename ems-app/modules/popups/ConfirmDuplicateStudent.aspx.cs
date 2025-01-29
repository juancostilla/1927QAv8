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
using System.Collections.Generic;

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
        duplicateStudents.Add(new DuplicateStudentPair()
        {
            FirstName = student[0],
            LastName = student[1],
            NewEmail = student[2],
            NewCPLType = student[3],
            NewStudentID = student[4],
            NewBranch = student[5]
        });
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

    protected void ApplyButton_Click(object sender, EventArgs e)
    {
        foreach (GridDataItem item in DuplicateStudentsGrid.Items)
        {
            RadRadioButtonList radioButtonList = item.FindControl("ActionRadioList") as RadRadioButtonList;

            string selectedAction = radioButtonList.SelectedValue;

            if (selectedAction == "cancel" || string.IsNullOrWhiteSpace(selectedAction))
            {
                // cancel the operation
            }
            if (selectedAction == "overwrite")
            {
                // overwrite old student profile
            }
            if (selectedAction == "create")
            {
                // create new student profile
            }
        }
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