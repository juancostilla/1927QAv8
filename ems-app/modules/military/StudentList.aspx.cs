using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ITPI.JSTranscriptPDFReader.AzureComputerVision;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using DocumentFormat.OpenXml.Bibliography;
using System.Web.UI.HtmlControls;
using DocumentFormat.OpenXml.Wordprocessing;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using GridColumn = Telerik.Web.UI.GridColumn;
using Microsoft.VisualBasic.FileIO;
using static ems_app.modules.military.VeteranManagement;
using System.Text;
using Telerik.Web.Spreadsheet;
using Telerik.Web.Data;
using ems_app.Common.infrastructure;using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ITPI.JSTranscriptPDFReader.AzureComputerVision;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using DocumentFormat.OpenXml.Bibliography;
using System.Web.UI.HtmlControls;
using DocumentFormat.OpenXml.Wordprocessing;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using GridColumn = Telerik.Web.UI.GridColumn;
using Microsoft.VisualBasic.FileIO;
using static ems_app.modules.military.VeteranManagement;
using System.Text;
using Telerik.Web.Spreadsheet;
using Telerik.Web.Data;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Diagnostics;
using Telerik.Web.UI.Widgets;


namespace ems_app.modules.military
{
    public partial class StudentList : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        int _VeteranID = 0;
        static int _MenuID = 64;
        public class ExhibitInfo
        {
            public int ExhibitID { get; set; }
            public string AceID { get; set; }
            public DateTime TeamRevd { get; set; }
            public String StartDate { get; set; }
            public String EndDate { get; set; }
        }

        private int totalItemCount;

        List<string> selectedFilters = new List<string>();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Session["CPLSearchUpload"] = 0;
                    ucUploadStudents.SampleFilePath = "~/Common/sampleFiles/Students.csv?v=0";
                    ucUploadStudents.DeleteAndReplaceWarning = false;
                    pnlUpload.Style["display"] = "none";
                    pnlUploadCPLDoc.Style["display"] = "none";
                    rbCloseUpload.Visible = false;
                    if (Session["PotentialStudent"] != null && Session["PotentialStudent"].ToString() == "1")
                    {
                    }
                    else
                    {
                        Session["PotentialStudent"] = 0;
                    }
                    RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));
                    RadButton1.NavigateUrl = "../military/Student.aspx?VeteranID=" + EncryptVetID_SI("0");
                }
    
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "StudentList Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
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

        protected void rgStudents_OnItemEvent(object sender, GridItemEventArgs e)
        {
            if (e.EventInfo is GridInitializePagerItem)
            {
                totalItemCount = (e.EventInfo as GridInitializePagerItem).PagingManager.DataSourceCount;
            }
        }

        protected void rgStudents_OnItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridPagerItem)
            {
                GridPagerItem pagerItem = (GridPagerItem)e.Item;
                RadComboBox PageSizeCombo = (RadComboBox)pagerItem.FindControl("PageSizeComboBox");
                RadComboBoxItem item1 = new RadComboBoxItem();
                item1 = new RadComboBoxItem("Show All", totalItemCount.ToString());
                item1.Attributes.Add("ownerTableViewId", e.Item.OwnerTableView.ClientID);
                PageSizeCombo.Items.Add(item1);

            }
        }

        protected void rgStudents_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.CommandName == "ExportToExcel")
            {
                grid.MasterTableView.ExportToExcel();
            }
            if (e.CommandName == "Clear")
            {
                ClearAllFilters();
                ClearGridFilters();
                ResetFilters();
            }
			if (e.CommandName == "Refresh")
            {
                rgStudents.Rebind();
            }						   
            if (e.CommandName == "btnEditStudent")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                Session["EditStudent"] = "True";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", string.Format("window.open('../military/Student.aspx?VeteranID={0}')", EncryptVetID_SI(itemDetail["id"].Text)), true);
            }
            if (e.CommandName == "ViewMilitarCredits")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/CPLSummaryReport.aspx')", true);
            }
            /* if (e.CommandName == "NewStudent")
            {
                Session["EditStudent"] = "False";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/Student.aspx')", true);
            }
            */
            if (e.CommandName == "UpdateStatus")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                switch (e.CommandArgument)
                {
                    case "CPLDoc":
                        if (itemDetail["CPLDoc"].Text == "True")
                        {
                            UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", itemDetail["CPLDoc"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        }
                        else
                        {
                            if (itemDetail["NeedsFurtherReview"].Text == "True" || itemDetail["IsValidPDFFormat"].Text == "False")
                            {
                                hfStudentID.Value = itemDetail["id"].Text;
                                var script = "function f(){$find(\"" + modalConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            }
                            else
                            {
                                UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", itemDetail["CPLDoc"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                            }
                        }
                        break;
                    case "EdPlan":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "2", itemDetail["EdPlan"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Analysis":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "4", itemDetail["Analysis"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Counselor":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "6", itemDetail["Counselor"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Student":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "7", itemDetail["Student"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Transcribed":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "8", itemDetail["Transcribed"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "GlobalCR":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "3", itemDetail["GlobalCR"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Applied":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "5", itemDetail["Applied"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    default:
                        break;
                }
                rgStudents.Rebind();

            }
        }
               
        protected void btnDownloadJst_OnClick(object sender, EventArgs e)
        {
            // Get the selected items from the grid
            var students = rgStudents.SelectedItems;
            if (students.Count <= 0)
            {
                selectNoJstWindowManager.RadAlert("No rows selected.", 300, 150, "Alert", null);
                return;
            }
            Session["batchJSTDownload"] = new List<int>();
            List<int> batchJSTDownloadArray = Session["batchJSTDownload"] as List<int>;
            // Iterate through the selected items (NOTE: the selected items are guaranteed to have JST's)
            foreach (GridDataItem student in students)
            {
                // with user's ID, get the ID of each user's JST file
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string selectQuery = $"SELECT id, Filename, BinaryData, FileDescription FROM VeteranDocuments WHERE VeteranID={student["id"].Text} AND DocumentTypeID=1;";
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(selectQuery, conn))
                    {
                        // Execute the command and obtain a reader
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Iterate through the results
                            while (reader.Read())
                            {
                                // Access the column values by column name or index
                                // store ID of user's JST file
                                int jstId = reader.GetInt32(0);
                                // store in session batch jst array to be sent to download handler
                                batchJSTDownloadArray.Add(jstId);
                            }
                        }
                    }
                }
            }
            // save all jst file ids for download handler
            Session["batchJSTDownload"] = batchJSTDownloadArray;
            // send to download handler
            string url = "../popups/BatchJstDownload.aspx"; // Replace with your target URL
            string script = $"window.open('{url}', '_blank');";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenNewTab", script, true);
        }

        protected void rgStudents_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            GridTableView tableView = e.Item.OwnerTableView;
            if (e.SortExpression == "EligibleCredits" || e.SortExpression == "CreditsInReview" || e.SortExpression == "AppliedCredits" || e.SortExpression == "TranscribedCredits" || e.SortExpression == "Email"  || e.SortExpression == "DocUpload" || e.SortExpression == "EdPlan" || e.SortExpression == "Analysis" || e.SortExpression == "Counselor" || e.SortExpression == "Student" || e.SortExpression == "Transcribed" || e.SortExpression == "CreatedOn"  )
            {
                e.Canceled = true;
                GridSortExpression expression = new GridSortExpression();
                expression.FieldName = e.SortExpression;

                GridSortExpression sortExpressionFound;
                bool trySortExpression = tableView.SortExpressions.TryGetExpression(e.SortExpression, out sortExpressionFound);

                if (tableView.SortExpressions.Count == 0 || trySortExpression == false)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.None)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Descending)
                {
                    expression.SortOrder = GridSortOrder.Ascending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Ascending)
                {
                    expression.SortOrder = GridSortOrder.None;
                }

                tableView.SortExpressions.AddSortExpression(expression);
                tableView.Rebind();
            }
        }

        protected void rbScanJST_Click(object sender, EventArgs e)

        //DO NOT MODIFY - USED FOR BATCH SCANNING JSTs IN THE DATABASE
        {

            //for each veteranID
            var dt = GlobalUtil.GetDataTable("SELECT Veteran.id FROM Veteran inner join VeteranDocuments vd on vd.VeteranID = Veteran.id order by Veteran.id");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)

                {
                    var VeteranID = dt.Rows[i].ItemArray[0].ToString();
                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@VeteranID", VeteranID)
                    };

                    var dt2 = GlobalUtil.GetDataTableWithParameters("SELECT * FROM [dbo].[VeteranDocuments] WHERE [VeteranID] = @VeteranID AND [Field] = 'student_joint_services' AND FileName not like '%EducationInformation.pdf' ORDER BY [id] DESC", CommandType.Text, parameters);


                    if (dt2.Rows.Count > 0)
                    {
                        byte[] fileBytes = (byte[])dt2.Rows[0]["BinaryData"];
                        var VeteranDocumentID = (int)dt2.Rows[0]["id"];
                        Stream outStream = new MemoryStream(fileBytes);
                        TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();

                        var valid = pdf.IsValidPDFFormatForScan(outStream);
                        switch (valid)
                        {
                            //case 0:
                            //    //image file, update valid PDF flag in veteran document table = false
                            //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //    {
                            //        SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                            //        conn.Open();

                            //        cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                            //        cmd.ExecuteNonQuery();
                            //    }
                            //    break;
                            //case 1:
                            //    //unreadable, update valid PDF flag in veteran document table = false
                            //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //    {
                            //        SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                            //        conn.Open();

                            //        cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                            //        cmd.ExecuteNonQuery();
                            //    }
                            //    break;
                            case 2:
                                //found SSN, update valid PDF flag in veteran document table = false
                                //or multiple JST's in PDF(depending on scan)
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                                    conn.Open();

                                    cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                                    cmd.ExecuteNonQuery();
                                }
                                break;
                            case 0:
                            case 1:
                                //OK update valid PDF flag in veteran document table = true
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 1 WHERE id = @VeteranDocumentID", conn);
                                    conn.Open();

                                    cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                                    cmd.ExecuteNonQuery();
                                }
                                break;


                        }

                    }
                }


            }
        }


        protected void btnCompleteUpload_Click(object sender, EventArgs e)
        {
            //COMMENTED STUDENT INTAKE
            int JstUploadCount = 0;
            int JstProcessCount = 0;
            int JstErrorCount = 0;
            int JstNoticeCount = 0;

            bool exist = false;
            string msg = "";
            List<string> images = new List<string>(); // 2022-11-28
            List<string> errors = new List<string>(); // 2022-11-28
            List<string> veteransWithImages = new List<string>();
            List<string> veteransWithMultipleJSTs = new List<string>();
            List<string> veteransWithErrors = new List<string>();
            List<string> veteransWithNotices = new List<string>();
            List<string> veteransSuccessful = new List<string>();
            List<string> unreadable = new List<string>();
            List<string> veteransWithUnreadablePDF = new List<string>();

            TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();
            List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = new List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse>();
            try
            {
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {
                    bool validPdfFormat = false;
                    bool readablePDF = false;
                    bool redactedSSN = false;
                    bool jstLooksGood = false;

                    foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                    {
                        using (Stream streamJST = uploadedFile.InputStream)
                        {
                            // First check for an image. If it's an image, we can't redact it so we need to ask what the user wants to do.
                            // The challenge is that the user may upload a mix of images and pdfs, so we need to decide how to handle these.
                            var valid = pdf.IsValidPDFFormatForScan(streamJST);
                            switch (valid)
                            {
                                case 0:
                                    jstLooksGood = false;
                                    validPdfFormat = false;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 1:
                                    jstLooksGood = false;
                                    validPdfFormat = true;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 2:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = false;
                                    break;
                                case 3:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = true;
                                    break;
                            }

                            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                try
                                {
                                    int vetIndex = 0;

                                    ImportProcess pdfreader = new ImportProcess(GlobalUtil.ReadSetting("AzureCVEndpoint"), GlobalUtil.ReadSetting("AzureCVSubscriptionKey"));
                                    ems_app.Utility.AsyncHelper.RunSync(() => pdfreader.Import(streamJST));

                                    foreach (ITPI.JSTranscriptPDFReader.Entities.Veteran veteran in pdfreader.CurrentVeterans)
                                    {
                                        // save records, parse images but collect names of veterans with image JST's
                                        if (!validPdfFormat)
                                        {
                                            images.Add(uploadedFile.GetName());
                                            veteransWithImages.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        else if (!readablePDF)
                                        {
                                            unreadable.Add(uploadedFile.GetName());
                                            veteransWithUnreadablePDF.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        if (pdfreader.TranscriptCount > 1)
                                        {
                                            veteransWithMultipleJSTs.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        if (pdfreader.ErrorMessage.Count > vetIndex)
                                        {
                                            if (string.IsNullOrEmpty(pdfreader.ErrorMessage[vetIndex]))
                                            {
                                                if (pdfreader.SummaryCourseLists.Count > vetIndex)
                                                {
                                                    crs = pdfreader.SummaryCourseLists[vetIndex];
                                                    AddVeteran(veteran, jstLooksGood);
                                                    LoadACECourses(crs);
                                                    LoadCreditRecommendations(crs);

                                                    JstProcessCount += 1;
                                                    veteransSuccessful.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");

                                                    if (!string.IsNullOrEmpty(pdfreader.NoticeMessage[vetIndex]))
                                                    {
                                                        JstNoticeCount += 1;
                                                        veteransWithNotices.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ALERT: " + pdfreader.NoticeMessage[vetIndex]);
                                                    }

                                                    if (jstLooksGood)   // save JST
                                                    {
                                                        using (Stream stream = uploadedFile.InputStream)
                                                        {
                                                            byte[] fileByes;
                                                            Stream outStream;
                                                            // Load the credit recs into a string List<> once for faster lookups
                                                            // and to pass into TelerikPDF without needing a reference to our entities
                                                            List<string> creditRecommendations = new List<string>();

                                                            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse cr in crs)
                                                            {
                                                                foreach (ITPI.JSTranscriptPDFReader.Entities.CourseCreditRecommendation rec in cr.CreditRecommendations)
                                                                {
                                                                    creditRecommendations.Add(rec.Criteria);
                                                                }
                                                            }

                                                            if (pdf.ProcessStreamAndSave(stream, creditRecommendations, veteran.JSTFirstPage, veteran.JSTLastPage))
                                                            {
                                                                outStream = pdf.OutputStream;
                                                                fileByes = new byte[outStream.Length];
                                                            }
                                                            else
                                                            {
                                                                outStream = stream;
                                                                fileByes = new byte[stream.Length];
                                                            }

                                                            string fileName;
                                                            if (pdfreader.TranscriptCount > 1)
                                                            {
                                                                fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}{uploadedFile.GetExtension()}";
                                                            }
                                                            else
                                                            {
                                                                fileName = uploadedFile.FileName.Replace(",", "_").Replace(";", "_");
                                                            }

                                                            outStream.Position = 0;
                                                            outStream.Read(fileByes, 0, fileByes.Length);
                                                            // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                                            //stream.Position = 0;
                                                            //stream.Read(fileByes, 0, fileByes.Length);
                                                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                            {
                                                                SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate)" +
                                                                                        " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate)", conn);
                                                                conn.Open();
                                                                cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                                                //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                                                                cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                cmd.Parameters.AddWithValue("@DocumentTypeID", 1);
                                                                cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);

                                                                try
                                                                {
                                                                    if (conn.State == ConnectionState.Open)
                                                                    {
                                                                        conn.Close();
                                                                    }
                                                                    conn.Open();
                                                                    if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                                                                    {
                                                                        int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                                                                        JstUploadCount += 1;
                                                                    }
                                                                    else
                                                                    {
                                                                        exist = true;
                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                {

                                                                }
                                                                conn.Close();

                                                            }
                                                        }
                                                        //save Education pages
                                                        if(veteran.EducationFirstPage > 0 && veteran.EducationLastPage > 0)
                                                        {
                                                            using (Stream stream = uploadedFile.InputStream)
                                                            {
                                                                byte[] fileByes;
                                                                Stream outStream;

                                                                pdf.ProcessAndSaveNoRedaction(stream, veteran.EducationFirstPage, veteran.EducationLastPage);
                                                                outStream = pdf.OutputStream;
                                                            fileByes = new byte[outStream.Length];

                                                                string fileName;
                                                                fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}_EducationInformation{uploadedFile.GetExtension()}";

                                                                outStream.Position = 0;
                                                                outStream.Read(fileByes, 0, fileByes.Length);
                                                                // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                                                //stream.Position = 0;
                                                                //stream.Read(fileByes, 0, fileByes.Length);
                                                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                                {
                                                                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate, IsBlank)" +
                                                                                            " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate, @IsBlank)", conn);
                                                                    cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                    cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                    cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                    cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                                                    //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                    cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                                                                    cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                    cmd.Parameters.AddWithValue("@DocumentTypeID", 9);
                                                                    cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                                                                    cmd.Parameters.AddWithValue("@IsBlank", veteran.EducationIsBlank.ToString());

                                                                    try
                                                                    {
                                                                        if (conn.State == ConnectionState.Open)
                                                                        {
                                                                            conn.Close();
                                                                        }
                                                                        conn.Open();
                                                                        if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                                                                        {
                                                                            cmd.ExecuteScalar();
                                                                        }

                                                                    }
                                                                    catch (Exception ex)
                                                                    {

                                                                    }
                                                                    conn.Close();

                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                JstErrorCount += 1;
                                                veteransWithErrors.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ERROR MESSAGE: " + pdfreader.ErrorMessage[vetIndex]);
                                            }

                                            vetIndex++;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    JstErrorCount += 1;
                                    //2022-08-24 DISPLAY ERROR MESSAGE IF UPLOAD DID NOT WORK SUCCESSFULLY
                                    //DisplayMessage(false, string.Format("Oops! It looks as though the JST you are attempting to upload has no summary page. Please upload the summary page or manually load the exhibit IDs within the student record!", Jstcount.ToString()));
                                }
                            }
                        }
                    }


                    string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                    rnStudentIntake.Text = "";
                    rgStudents.DataBind();

                    if (JstProcessCount > 0)
                    {
                        rnStudentIntake.Text = $" <strong> {JstProcessCount.ToString()} JST file information was loaded successfully.</strong><br/>" +
                        $"{string.Join(";<br/> ", veteransSuccessful)}";
                    }

                    if (JstNoticeCount > 0)
                    {
                        if (JstNoticeCount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong> {JstNoticeCount.ToString()} JST file had an alert.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithNotices)}";
                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong> {JstNoticeCount.ToString()} JST files had an alert.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithNotices)}";
                        }
                            
                    }

                    if (JstErrorCount > 0)
                    {
                        if (JstErrorCount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST file had an error and was not uploaded and a student profile was not created.</strong><br/> " +
                            $"{string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/>There are two options for this student:";
                            rnStudentIntake.Text += $" <br/> 1.	Upload an another PDF version of the JST (see " + link + " to obtain a JST).";
                            rnStudentIntake.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the student; Click on the pencil icon to edit the student record; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary page.";

                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST files had errors and were not uploaded and student profiles were not created.</strong><br/> " +
                            $"{string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/>There are two options for these students:";
                            rnStudentIntake.Text += $" <br/> 1.	Upload other PDF versions of the JST's (see " + link + " to obtain a JST).";
                            rnStudentIntake.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the students; Click on the pencil icon to edit the student records; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary pages.";
                        }

                    }

                    if (images.Count > 0)
                    {
                        if (images.Count == 1)
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {images.Count.ToString()} JST file was an image file rather than an original PDF.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithImages)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded but the JST was not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            //rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            //rnStudentIntake.Text += $" <li>The file was uploaded and a caution icon " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " was added to Step 1 for the student.</li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {images.Count.ToString()} JST files were image files rather than original PDF's.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithImages)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded but the JST's were not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            //rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            //rnStudentIntake.Text += $" <li>The files were uploaded and caution icons " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " were added to Step 1 for the students.</li>";
                            rnStudentIntake.Text += $" <li>Please review JSTs and Student Information pages and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST's (" + link + ") and reupload the JST's. </strong>";
                        }
                    }
                    if (unreadable.Count > 0)
                    {
                        if (unreadable.Count == 1)
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST file could not be redacted.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded but the JST was not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST file could not be redacted.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded but the JST's were not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                    }

                    if (veteransWithMultipleJSTs.Count > 0)
                    {
                        rnStudentIntake.Text += $" <br/><br/><span style='font-weight:bold; color:red;'>Warning: </span>Multiple JST files were identified in PDF.<br/>" +
                        $"{string.Join(";<br/> ", veteransWithMultipleJSTs)}" + $"<br/>";
                        rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; color:red;'>Important: </span>The JST's were split and saved to each veterans profile.</li></ul>";
                        rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                    }

                    if (JstProcessCount > 0)
                    {
                        rnStudentIntake.Text += $" <br/><br/> Please review all successfully uploaded JST files and manually add missing Ace Exhibits to the Eligible Credits table using the <strong>Manually Add Exhibit</strong> button.";
                    }

                    // 2022-11-28 - I'm not sure why this is here below. Maybe you don't have it in your code.

                    //{
                    //    msg += "It looks like you are attempting to create a duplicate student record.";   
                    //}   
                    rgStudents.Rebind();
                    rnStudentIntake.Show();
                }
                loadingDiv.Style["display"] = "none";
                pnlUploadCPLDoc.Style["display"] = "none";
                RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));
            }
            catch (Exception ex)
            {
                rnStudentIntake.Text = ex.Message;
                rnStudentIntake.Show();
            }
        }


        private void LoadCreditRecommendations(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> cred)
        {
            var credit_recommendation = "";
            var containsMilitaryRanks = false;
            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in cred)
            {
                if (c.CreditRecommendations != null)

                {
                    foreach (var item in c.CreditRecommendations)
                    {

                        // 02/01/23 if credit = 0 need to show credit recommendation text coming from JST
                        //if (item.Credit == 0)
                        //{
                        //    credit_recommendation = "";
                        //}
                        //else 
                        if (item.Credit == 1)
                        {
                            credit_recommendation = string.Format("{0} hour in {1}", item.Credit, item.Subject);
                        }
                        else
                        {
                            credit_recommendation = string.Format("{0} hours in {1}", item.Credit, item.Subject);
                        }

                        //check if credit recommendation exists
                        var veteran_cr_exists = CheckVeteranCreditRecommendationsExists(_VeteranID, c.AceID, credit_recommendation, c.CourseNumber, item.Level);
                        if (veteran_cr_exists == 0)
                        {
                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                SqlCommand cmd = new SqlCommand("spVeteranCreditRecommendations_Insert", conn);

                                cmd.CommandType = CommandType.StoredProcedure;

                                conn.Open();

                                cmd.Parameters.AddWithValue("@VeteranId", _VeteranID);
                                cmd.Parameters.AddWithValue("@AceID", c.AceID.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@TeamRevd", GetTeamRevd(Convert.ToInt32(_VeteranID), c.AceID));
                                cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@MilitaryCourseNumber", c.CourseNumber.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@CourseVersion", c.CourseVersion.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@Level", item.Level.Trim(new Char[] { ' ', '.' }));
                                int count = cmd.ExecuteNonQuery();
                            }
                        }
                        containsMilitaryRanks = Controllers.Criteria.ContainsMilitaryRanks(item.Subject);
                    }
                    if (containsMilitaryRanks)
                    {
                        Controllers.Criteria.UpdateCPLDoc(_VeteranID, false);
                    }
                }
            }
        }

        public static int CheckVeteranCreditRecommendationsExists(int veteranID, string aceID, string creditRecommendation, string courseNumber, string level)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE VeteranId = {veteranID} AND AceID = '{aceID}' AND CreditRecommendation = '{creditRecommendation}'  AND MilitaryCourseNumber = '{courseNumber}'  AND Level = '{level}') THEN 1 ELSE 0 END AS Result;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }


            }
            return result;
        }
        private void AddVeteranDoc(string fileName, string fileDescription, byte[] fileData)
        {
            if (!VeteranDocExists(_VeteranID, fileName))
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO VeteranDocuments" +
                    "([FileName], [FileDescription], [BinaryData], [VeteranID], [user_id], [Field]) " +
                    "VALUES(@FileName, @FileDescription, @BinaryData, @VeteranID, @user_id, 'student_joint_services') ", conn);

                    conn.Open();

                    cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 50).Value = fileName;
                    cmd.Parameters.Add("@FileDescription", SqlDbType.VarChar, 50).Value = fileName;
                    cmd.Parameters.AddWithValue("BinaryData", fileData);
                    cmd.Parameters.Add("@VeteranID", SqlDbType.Int).Value = _VeteranID;
                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Session["UserID"];
                    int count = cmd.ExecuteNonQuery();
                }
            }
        }
        private bool VeteranDocExists(int veteranID, string fileName)
        {
            bool exists = false;
            string queryString = "SELECT count(*) FROM VeteranDocuments" +
              " WHERE VeteranID = @VeteranID " +
              " AND FileName = @FileName";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();

                cmd.Parameters.Add(new SqlParameter("@VeteranID", veteranID));
                cmd.Parameters.Add(new SqlParameter("@FileName", fileName));

                exists = (int)cmd.ExecuteScalar() > 0;
            }

            return exists;
        }
        private void ShowMessage(List<string> errInvalidFormat, List<string> errorNoSummary)
        {
            if (errInvalidFormat.Count != 0)
            {
                rnStudentIntake.Text = $"Not loaded, invalid PDF Format: {String.Join(",", errInvalidFormat.Select(s => "'" + s + "'"))}";
                rnStudentIntake.Show();
            }

            if (errorNoSummary.Count != 0)
            {
                rnStudentIntake.Text = $"Not loaded, PDF has no Summary Section: {String.Join(",", errorNoSummary.Select(s => "'" + s + "'"))}";
                rnStudentIntake.Show();
            }
        }

        private void AddVeteran(ITPI.JSTranscriptPDFReader.Entities.Veteran veteran, bool jstLooksGood)
        {
            int id = 0;
            DateTime dtBirthDate;

            dtBirthDate = new DateTime(2021, 1, 1);   //DEFAULT DATE! 

            if (veteran.BirthDate != null)
            {
                dtBirthDate = (DateTime)veteran.BirthDate;
                id = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));

            }
            else
            {
                id = CheckVeteranExists(veteran.FirstName, veteran.LastName, Convert.ToInt32(Session["CollegeID"]));
            }

            var lookup = new Common.models.GenericLookup();
            var serviceID = lookup.GetServiceID(veteran.Branch);

            if (id > 0)
            {
                _VeteranID = id;
                sqlVeteran2.UpdateParameters["id"].DefaultValue = _VeteranID.ToString();
                sqlVeteran2.UpdateParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                sqlVeteran2.UpdateParameters["IsValidPDFFormat"].DefaultValue = jstLooksGood.ToString();
                sqlVeteran2.UpdateParameters["CPLDoc"].DefaultValue = jstLooksGood ? "1" : "0";
                sqlVeteran2.Update();
            }
            else
            {
                sqlVeteran.InsertParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                sqlVeteran.InsertParameters["FirstName"].DefaultValue = veteran.FirstName;
                sqlVeteran.InsertParameters["LastName"].DefaultValue = veteran.LastName;
                sqlVeteran.InsertParameters["Rank"].DefaultValue = veteran.Rank;
                sqlVeteran.InsertParameters["IsValidPDFFormat"].DefaultValue = jstLooksGood.ToString();
                sqlVeteran.InsertParameters["CPLDoc"].DefaultValue = jstLooksGood ? "1" : "0";

                if (veteran.BirthDate != null)
                {
                    sqlVeteran.InsertParameters["BirthDate"].DefaultValue = ((DateTime)veteran.BirthDate).ToShortDateString();
                }
                else
                {
                    veteran.BirthDate = new DateTime(2021, 01, 01);
                    sqlVeteran.InsertParameters["BirthDate"].DefaultValue = "01/01/2021";
                }
                //sqlVeteran.InsertParameters["BirthDate"].DefaultValue = dtBirthDate.ToShortDateString();
                if (Session["CollegeID"].ToString() != null)
                {
                    sqlVeteran.InsertParameters["CollegeID"].DefaultValue = Session["CollegeID"].ToString();
                }
                else
                {
                    sqlVeteran.InsertParameters["CollegeID"].DefaultValue = "1";
                }

                sqlVeteran.InsertParameters["ServiceID"].DefaultValue = serviceID == null ? "" : serviceID.ToString();

                int result = sqlVeteran.Insert();
                _VeteranID = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));
            }
        }


        private DateTime GetTeamRevd(int VeteranID, string AceID)
        {
            DateTime TeamRevd = System.DateTime.Now;
            string queryString = $"SELECT distinct TeamRevd FROM VeteranACECourse WHERE VeteranID = {@VeteranID} AND AceID = '{@AceID}' ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@VeteranID", VeteranID));
                cmd.Parameters.Add(new SqlParameter("@AceID", AceID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    TeamRevd = (DateTime)i;
            }

            return TeamRevd;
        }

        private int GetVeteranId(string lastName, string FirstName, DateTime birthDate, int collegeID)
        {
            int id = 0;
            string queryString = "SELECT id FROM Veteran " +
              " WHERE LastName = @LastName" +
              " AND FirstName = @FirstName " +
              " AND BirthDate = @BirthDate " +
              " AND CollegeID = @CollegeID ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@LastName", lastName));
                cmd.Parameters.Add(new SqlParameter("@FirstName", FirstName));
                cmd.Parameters.Add(new SqlParameter("@BirthDate", birthDate));
                cmd.Parameters.Add(new SqlParameter("@CollegeID", collegeID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    id = (Int32)i;
            }

            return id;
        }

        private void LoadACECourses(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs)
        {
            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in crs)
            {
                if (c.CourseDate != null || Convert.ToString(c.CourseDate) != "")
                {
                    UpdateAceIDbyCourseDate(c);
                    UpdateVeteranAceCourse(c.AceID, c.CourseDate, c.CourseNumber, c.CourseVersion, _VeteranID, Convert.ToInt32(Session["CollegeID"].ToString()));
                }
            }
        }
        public static void UpdateAceIDbyCourseDate(ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c)
        {
            DataSet ds = new DataSet();
            string sql = $"select * from fn_GetAceIDbyCourseDate('{c.AceID}','{c.CourseDate}','{c.CourseVersion}');";

            using (var adapter = new SqlDataAdapter(sql, ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                adapter.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    c.CourseDate = Convert.ToDateTime(dr["TeamRevd"].ToString());
                    c.CourseVersion = dr["VersionNumber"].ToString();
                }
            }

        }

        //public static string GetAceIDbyCourseDate(string _AceID, string _TeamRevDate, string _CourseVersion)
        //{
        //    string result = "";
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        SqlCommand cmd = connection.CreateCommand();
        //        connection.Open();
        //        try
        //        {
        //            cmd.CommandText = $"select TeamRevd from (select TeamRevd from fn_GetAceIDbyCourseDate('{_AceID}','{_TeamRevDate}','{_CourseVersion}')) A;";
        //            //result = ((string)cmd.ExecuteScalar());
        //            result = cmd.ExecuteScalar().ToString();
        //        }
        //        finally
        //        {
        //            connection.Close();
        //        }
        //    }
        //    return result;
        //}

        private void UpdateVeteranAceCourse(string AceID, DateTime? TeamRevd, string CourseNumber, string CourseVersion, int VeteranID, int CollegeID)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteranACECourse", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AceID", AceID);
                    cmd.Parameters.AddWithValue("@TeamRevd", TeamRevd);
                    cmd.Parameters.AddWithValue("@CourseNumber", CourseNumber);
                    cmd.Parameters.AddWithValue("@CourseVersion", CourseVersion);
                    cmd.Parameters.AddWithValue("@VeteranID", VeteranID);
                    cmd.Parameters.AddWithValue("@CollegeID", CollegeID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rgStudents_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridFilteringItem)
            {
                GridFilteringItem filteringItem = (GridFilteringItem)e.Item;
                DropDownList ddl = filteringItem.FindControl("RadComboBoxCPLType") as DropDownList;

                if (ddl != null)
                {
                    ddl.SelectedValue = hfCPLType.Value;
                }
                DropDownList ddlLM = filteringItem.FindControl("RadComboBoxLearningMode") as DropDownList;
                if (ddlLM != null)
                {
                    ddlLM.SelectedValue = hfLearningMode.Value;
                }
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                // default not make a student selectable (only selectable when student has JST)
                dataItem.SelectableMode = GridItemSelectableMode.None;
                LinkButton lk = (LinkButton)dataItem.FindControl("btnPublicUpload");
                if (dataItem["PotentialStudentStatus"].Text.Equals("True", StringComparison.OrdinalIgnoreCase))
                {
                    lk.Visible = true;
                    lk.Style.Add("color", "#0000FF !important;");
                }
                else
                {
                    if (dataItem["StudentIDUpdated"].Text.Equals("True", StringComparison.OrdinalIgnoreCase))
                    {
                        lk.Visible = true;
                        lk.Style.Add("color", "#c1c1c1 !important;");
                        lk.ToolTip = "A student ID was added to this publically uploaded student. This action confirms they attend your college.";
                    }
                }
                HtmlGenericControl linkIconCPLDoc = (HtmlGenericControl)dataItem.FindControl("linkIconCPLDoc");
                if (((DataRowView)e.Item.DataItem)["CPLDoc"].ToString() == "True")
                {
                    dataItem.SelectableMode = GridItemSelectableMode.ServerAndClientSide;
                    linkIconCPLDoc.Style.Add("color", "green");
                    linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "CPL documents successfully verified");
                }
                else
                {
                    if (((DataRowView)e.Item.DataItem)["NeedsFurtherReview"].ToString() == "True")
                    {
                        dataItem.SelectableMode = GridItemSelectableMode.ServerAndClientSide;
                        linkIconCPLDoc.Style.Add("color", "orange");
                        linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                        linkIconCPLDoc.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                    }
                    else
                    {
                        if (((DataRowView)e.Item.DataItem)["IsValidPDFFormat"].ToString() == "False")
                        {
                            RemoveCssClass(linkIconCPLDoc, "fa-check-circle");
                            linkIconCPLDoc.Style.Add("color", "orange");
                            linkIconCPLDoc.Attributes.Add("class", "fa-solid fa-triangle-exclamation fa-2xl");
                            linkIconCPLDoc.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                        }
                        else
                        {
                            linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                            linkIconCPLDoc.Attributes.Add("title", "CPL documents not verified");
                        }
                    }
                }


                if (((DataRowView)e.Item.DataItem)["EdPlan"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconEdPlan");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Analysis"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconAnalysis");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Counselor"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconCounselor");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Student"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconStudent");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Transcribed"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconTranscribed");
                    myITag?.Style.Add("color", "green");
                }
            }
        }

        protected void rgCreditRecommendations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.CommandName == "RowClick")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["SelectedCreditRecommendation"] = itemDetail["CreditRecommendation"].Text;
                sqlVeteran.DataBind();
                rgStudents.DataBind();
            }
        }
        private void ClearAllFilters()
        {
            Session["SelectedCreditRecommendation"] = string.Empty;
            Session["PotentialStudent"] = 0;
            Session["CPLSearchUpload"] = 0;
            _Uploaded.Value = "";
            _EdPlan.Value = "";
            _Analysis.Value = "";
            _Counselor.Value = "";
            _Student.Value = "";
            _Transcribed.Value = "";
            _TransferDestination.Value = "";
            _ProgramGoals.Value = "";
            _Exhibit.Value = "";
            foreach (GridFilteringItem filterItem in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
            {
                var publicUploadedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsPublicUpload");
                if (publicUploadedToggle != null)
                {
                    publicUploadedToggle.Checked = false;
                    ViewState["rsPublicUpload"] = publicUploadedToggle.Checked;
                }
                var uploadedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsUploaded");
                if (uploadedToggle != null)
                {
                    uploadedToggle.Checked = false;
                    ViewState["rsUploaded"] = uploadedToggle.Checked;
                }
                var edPlanToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsEdPlan");
                if (edPlanToggle != null)
                {
                    edPlanToggle.Checked = false;
                    ViewState["rsEdPlan"] = edPlanToggle.Checked;
                }
                var analysisToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsAnalysis");
                if (analysisToggle != null)
                {
                    analysisToggle.Checked = false;
                    ViewState["rsAnalysis"] = analysisToggle.Checked;
                }
                var counselorToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsCounselor");
                if (counselorToggle != null)
                {
                    counselorToggle.Checked = false;
                    ViewState["rsCounselor"] = counselorToggle.Checked;
                }
                var studentToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsStudent");
                if (studentToggle != null)
                {
                    studentToggle.Checked = false;
                    ViewState["rsStudent"] = studentToggle.Checked;
                }
                var transcribedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsTranscribed");
                if (transcribedToggle != null)
                {
                    transcribedToggle.Checked = false;
                    ViewState["rsTranscribed"] = transcribedToggle.Checked;
                }
            }
            hfCPLType.Value = "";
            hfLearningMode.Value = "";
            rgStudents.MasterTableView.SortExpressions.Clear();
            sqlVeteran.DataBind();
            rgStudents.DataBind();
            rgCreditRecs.SelectedIndexes.Clear();
            rgTransferDestinations.SelectedIndexes.Clear();
            rgProgramGoals.SelectedIndexes.Clear();
            rgExhibits.SelectedIndexes.Clear();
        }

        //BATCH UPLOAD
        public static int CheckVeteranExists(string first_name, string last_name, int college_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) THEN (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@FirstName", first_name);
                    cmd.Parameters.AddWithValue("@LastName", last_name);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static int CheckVeteranAndIDExists(string first_name, string last_name, int college_id, string studentID)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) THEN (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@FirstName", first_name);
                    cmd.Parameters.AddWithValue("@LastName", last_name);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static int CheckVeteranExhibitExists(int exhibit_id, int veteran_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranACECourse WHERE VeteranId = {veteran_id} AND ExhibitID = {exhibit_id}) THEN 1 ELSE 0 END AS Result;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static ExhibitInfo GetExhibitInfo(string map_id, int college_id)
        {
            ExhibitInfo result = null;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    //cmd.CommandText = $"SELECT TOP 1 ID, AceID, TeamRevd, ISNULL(convert(varchar(20),StartDate,120),'') StartDate, ISNULL(convert(varchar(20),EndDate,120),'') EndDate FROM ACEExhibit WHERE AceID = '{map_id}' AND ( CollegeID IS NULL OR CollegeID = {college_id} ) ORDER BY EndDate DESC;";
                    cmd.CommandText = $"SELECT TOP 1 ID, AceID, TeamRevd, ISNULL(convert(varchar(20),StartDate,120),'') StartDate, ISNULL(convert(varchar(20),EndDate,120),'') EndDate FROM ACEExhibit WHERE AceID = '{map_id}' AND Status = 0 ORDER BY StartDate DESC;";
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader.HasRows)
                            {
                                result = new ExhibitInfo
                                {
                                    ExhibitID = reader.GetInt32(0),
                                    AceID = reader.GetString(1),
                                    TeamRevd = reader.GetDateTime(2),
                                    StartDate = reader.GetString(3),
                                    EndDate = reader.GetString(4)
                                };
                            }
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }


        public static int GetExhibitID(string map_id, int college_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT TOP 1 ISNULL(ID,0) FROM ACEExhibit WHERE AceID = '{map_id}' AND ( CollegeID IS NULL OR CollegeID = {college_id} ) ORDER BY EndDate DESC;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
        public static int AddVeteran(string first_name, string middle_name, string last_name, string student_id, string mobile_phone, string email, int? service_id, int origin_id, string cpl_status, string transfer_destination, int college_id, int created_by, string notes)
        {
            int id = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteran", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@FirstName", first_name));
                    cmd.Parameters.Add(new SqlParameter("@MiddleName", middle_name));
                    cmd.Parameters.Add(new SqlParameter("@LastName", last_name));
                    cmd.Parameters.Add(new SqlParameter("@StudentID", student_id));
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", mobile_phone));
                    cmd.Parameters.Add(new SqlParameter("@Email", email));
                    cmd.Parameters.Add(new SqlParameter("@ServiceID", service_id));
                    cmd.Parameters.Add(new SqlParameter("@OriginID", origin_id));
                    cmd.Parameters.Add(new SqlParameter("@CPLStatusID", cpl_status));
                    cmd.Parameters.Add(new SqlParameter("@TransferDestination", transfer_destination));
                    cmd.Parameters.Add(new SqlParameter("@CollegeID", college_id));
                    cmd.Parameters.Add(new SqlParameter("@CreatedBy", created_by));
                    cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                    cmd.Parameters.AddWithValue("@BatchAdded", true);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();
                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }
        public static int AddVeteranExhibit(string map_id, DateTime teamr_revd, DateTime? start_date, DateTime? end_date, int veteran_id, int exhibit_id, int college_id)
        {
            int id = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteranACECourseManually", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@AceID", map_id));
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", teamr_revd));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", start_date));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", end_date));
                    cmd.Parameters.Add(new SqlParameter("@VeteranID", veteran_id));
                    cmd.Parameters.Add(new SqlParameter("@ExhibitID", exhibit_id));
                    cmd.Parameters.Add(new SqlParameter("@CollegeID", college_id));
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();
                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }
        public static void UpdateVeteran(int veteran_id, string mobile_phone, string email, int? service_id, string student_id, string notes, int updatedBy)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateVeteranFromBatch", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@VeteranID", veteran_id));
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", mobile_phone));
                    cmd.Parameters.Add(new SqlParameter("@Email", email));
                    cmd.Parameters.Add(new SqlParameter("@ServiceID", service_id));
                    cmd.Parameters.Add(new SqlParameter("@StudentID", student_id));
                    cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                    cmd.Parameters.Add(new SqlParameter("@UpdatedBy", updatedBy));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        protected void UploadStudents_FileUploaded(object sender, EventArgs e)
        {
            rgStudents.DataBind();
            RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));
        }

        protected void rbUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "block";
            pnlUploadCPLDoc.Style["display"] = "none";
            rbCloseUpload.Visible = true;
            ucUploadStudents.ShowPanel = true;
            //string script = "function f(){$find(\"" + rw_customConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        protected void rbCloseUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "none";
            rbCloseUpload.Visible = false;
        }
        //BATCH UPLOAD

        protected void ddlCreditType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadComboBox ddl = (RadComboBox)sender;
            string selectedValue = ddl.SelectedValue;

            if (selectedValue == "") // If "All" is selected
            {
                hfCPLType.Value = string.Empty;
            }
            else
            {
                hfCPLType.Value = selectedValue;
            }
            sqlVeteran.DataBind();
        }

        protected void ddlLearningMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadComboBox ddl = (RadComboBox)sender;
            string selectedValue = ddl.SelectedValue;

            if (selectedValue == "") // If "All" is selected
            {
                hfLearningMode.Value = string.Empty;
            }
            else
            {
                hfLearningMode.Value = selectedValue;
            }
            sqlVeteran.DataBind();
        }

        protected void rsChange_CheckedChanged(object sender, EventArgs e)
        {
            RadSwitch changedSwitch = (RadSwitch)sender;
            string switchId = changedSwitch.ID;
            Boolean isChecked = (bool)changedSwitch.Checked;
            switch (switchId)
            {
                case "rsUploaded":
                    _Uploaded.Value = isChecked.ToString();
                    ViewState["rsUploaded"] = isChecked;
                    break;
                case "rsEdPlan":
                    _EdPlan.Value = isChecked.ToString();
                    ViewState["rsEdPlan"] = isChecked;
                    break;
                case "rsAnalysis":
                    _Analysis.Value = isChecked.ToString();
                    ViewState["rsAnalysis"] = isChecked;
                    break;
                case "rsCounselor":
                    _Counselor.Value = isChecked.ToString();
                    ViewState["rsCounselor"] = isChecked;
                    break;
                case "rsStudent":
                    _Student.Value = isChecked.ToString();
                    ViewState["rsStudent"] = isChecked;
                    break;
                case "rsTranscribed":
                    _Transcribed.Value = isChecked.ToString();
                    ViewState["rsTranscribed"] = isChecked;
                    break;
                default:
                    break;
            }
            rgStudents.DataBind();
        }

        private void UpdateStudentStatus(string college_id, string user_id, string nroStatus, string swStatus, string veteran_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateStudentStatus", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@collegeid", college_id);
                    cmd.Parameters.AddWithValue("@nroStatus", nroStatus);
                    cmd.Parameters.AddWithValue("@swStatus", swStatus);
                    cmd.Parameters.AddWithValue("@upd_user", user_id);
                    cmd.Parameters.AddWithValue("@ID", veteran_id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rsPublicUpload_OnCheckChanged(object sender, EventArgs e)
        {
            var radSwitch = (Telerik.Web.UI.RadSwitch)sender;
            bool isChecked = (bool)radSwitch.Checked;
            // Save the state of the RadSwitch in ViewState
            ViewState["rsPublicUpload"] = isChecked;
            if (isChecked)
            {
                Session["PotentialStudent"] = 1;
            }
            else
            {
                Session["PotentialStudent"] = 0;
            }
            // Rebind the grid to apply any filtering logic
            rgStudents.Rebind();
            sqlVeteran.DataBind();
        }

        protected void rgStudents_PreRender(object sender, EventArgs e)
        {
            if (rgStudents.IsExporting)
            {
                foreach (GridFilteringItem item in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
                foreach (GridColumn col in rgStudents.MasterTableView.RenderColumns)
                {
                    if (col.UniqueName == "EdPlanExport" || col.UniqueName == "AnalysisExport" || col.UniqueName == "CounselorExport" || col.UniqueName == "StudentExport" || col.UniqueName == "TranscribedExport" || col.UniqueName == "DocUploadExport")
                    {
                        col.HeaderStyle.Width = 50;
                    }
                }
            }
            if (Session["RoleName"].ToString() != "Ambassador")
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = false;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = false;
            }
            else
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = true;
                rgStudents.AllowMultiRowSelection = true;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = true;
            }
            if (Session["RoleName"].ToString() != "Ambassador")
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = false;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = false;
            }
            else
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = true;
                rgStudents.AllowMultiRowSelection = true;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = true;
            }

            foreach (GridFilteringItem filterItem in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
            {
                // Public Upload Toggle
                var publicUploadToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsPublicUpload");
                if (publicUploadToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsPublicUpload"] != null)
                    {
                        publicUploadToggle.Checked = (bool)ViewState["rsPublicUpload"];
                    }
                }
                // Uploaded CPL Doc Toggle
                var uploadedCPLDocToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsUploaded");
                if (uploadedCPLDocToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsUploaded"] != null)
                    {
                        uploadedCPLDocToggle.Checked = (bool)ViewState["rsUploaded"];
                    }
                }
                // Ed Plan Toggle
                var edPlanToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsEdPlan");
                if (edPlanToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsEdPlan"] != null)
                    {
                        edPlanToggle.Checked = (bool)ViewState["rsEdPlan"];
                    }
                }
                // Analysis Toggle
                var analysisToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsAnalysis");
                if (analysisToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsAnalysis"] != null)
                    {
                        analysisToggle.Checked = (bool)ViewState["rsAnalysis"];
                    }
                }
                // Counselor Toggle
                var counselorToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsCounselor");
                if (counselorToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsCounselor"] != null)
                    {
                        counselorToggle.Checked = (bool)ViewState["rsCounselor"];
                    }
                }
                // Student Toggle
                var studentToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsStudent");
                if (studentToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsStudent"] != null)
                    {
                        studentToggle.Checked = (bool)ViewState["rsStudent"];
                    }
                }
                // Transcribed Toggle
                var transcribedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsTranscribed");
                if (transcribedToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsTranscribed"] != null)
                    {
                        transcribedToggle.Checked = (bool)ViewState["rsTranscribed"];
                    }
                }
            }
        }
        protected void sqlVeteran_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            e.Command.CommandTimeout = 60;
        }

        protected void ClearGridFilters()
        {
            rgStudents.MasterTableView.FilterExpression = "";
            foreach (GridColumn column in rgStudents.MasterTableView.Columns)
            {
                column.CurrentFilterFunction = GridKnownFunction.NoFilter;
                column.CurrentFilterValue = string.Empty;
                column.AndCurrentFilterFunction = GridKnownFunction.NoFilter;
                column.AndCurrentFilterValue = string.Empty;
            }
            rgStudents.Rebind();
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", "1", hfStudentID.Value);
            rgStudents.Rebind();
        }
        private void RemoveCssClass(HtmlGenericControl control, string classToRemove)
        {
            string currentClasses = control.Attributes["class"];

            if (!String.IsNullOrEmpty(currentClasses))
            {
                List<string> classList = currentClasses.Split(' ').ToList();
                classList.Remove(classToRemove);
                control.Attributes["class"] = String.Join(" ", classList);
            }
        }

        protected void Filter_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.CommandName == "FilterArticulations")
            {
                var item = e.Item as GridDataItem;
                if (item != null)
                {
                    selectedFilters.Clear();
                    item.Selected = true;
                    switch (e.CommandArgument.ToString())
                    {
                        case "TransferDestination":
                            racbSelectedTransferDestination.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["TransferDestination"].Text);
                                UpdateAutoCompleteBox(selectedItem["TransferDestination"].Text, racbSelectedTransferDestination);
                            }
                            _TransferDestination.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "ProgramGoal":
                            racbProgramGoal.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["GoalDescription"].Text);
                                UpdateAutoCompleteBox(selectedItem["GoalDescription"].Text, racbProgramGoal);
                            }
                            _ProgramGoals.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "CreditRecommendation":
                            racbSelectedCred.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["CreditRecommendation"].Text);
                                UpdateAutoCompleteBox(selectedItem["CreditRecommendation"].Text, racbSelectedCred);
                            }
                            Session["SelectedCreditRecommendation"] = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "Exhibit":
                            racbSelectedExhibit.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["Title"].Text);
                                UpdateAutoCompleteBox(selectedItem["Title"].Text, racbSelectedExhibit);
                            }
                            _Exhibit.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        default:
                            break;
                    }
                    sqlVeteran.DataBind();
                }
            }
        }

        private void AddEntryAndSelectItem(string value, RadAutoCompleteBox racb)
        {
            racb.Entries.Clear();
            AutoCompleteBoxEntry newEntry = new AutoCompleteBoxEntry();
            newEntry.Text = value;
            newEntry.Value = value;
            racb.Entries.Add(newEntry);
        }


        protected void rbRefresh_Click(object sender, EventArgs e)
        {
            RadButton button = sender as RadButton;
            string commandArgument = button.CommandArgument;
            ResetFilters();
        }

        public void ResetFilters()
        {

            _TransferDestination.Value = string.Empty;
            rgTransferDestinations.SelectedIndexes.Clear();
            _ProgramGoals.Value = string.Empty;
            _Exhibit.Value = string.Empty;
            rgTransferDestinations.SelectedIndexes.Clear();
            rgProgramGoals.SelectedIndexes.Clear();
            rgCreditRecs.SelectedIndexes.Clear();
            rgExhibits.SelectedIndexes.Clear();
            Session["SelectedCreditRecommendation"] = string.Empty;
            rgTransferDestinations.DataBind();
            rgProgramGoals.DataBind();
            rgCreditRecs.DataBind();
            rgExhibits.DataBind();
            racbProgramGoal.Entries.Clear();
            racbSelectedTransferDestination.Entries.Clear();
            racbSelectedCred.Entries.Clear();
            racbSelectedExhibit.Entries.Clear();
        }

        protected void racbSelectedCred_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedCred.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedCred);
                Session["SelectedCreditRecommendation"] = GetSelectedFilters(racbSelectedCred);
            }
            else
            {
                rgCreditRecs.SelectedIndexes.Clear();
                Session["SelectedCreditRecommendation"] = string.Empty;
            }
        }

        protected void racbProgramGoal_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbProgramGoal.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgProgramGoals);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbProgramGoal);
                _ProgramGoals.Value = GetSelectedFilters(racbProgramGoal);
            }
            else
            {
                _ProgramGoals.Value = string.Empty;
                rgProgramGoals.SelectedIndexes.Clear();
            }
        }

        protected void racbSelectedTransferDestination_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedTransferDestination.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgTransferDestinations);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedTransferDestination);
                _TransferDestination.Value = GetSelectedFilters(racbSelectedTransferDestination);
            }
            else
            {
                _TransferDestination.Value += string.Empty;
                rgTransferDestinations.SelectedIndexes.Clear();
            }
        }

        protected void racbSelectedExhibit_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedExhibit.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgExhibits);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedExhibit);
                _Exhibit.Value = GetSelectedFilters(racbSelectedExhibit);
            }
            else
            {
                _Exhibit.Value = string.Empty;
                rgExhibits.SelectedIndexes.Clear();
            }
        }

        protected void rbCloseUploadCPLDoc_Click(object sender, EventArgs e)
        {
            pnlUploadCPLDoc.Style["display"] = "none";
        }

        protected void rbUploadCPLDoc_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "none";
            pnlUploadCPLDoc.Style["display"] = "block";
        }

        protected void RemoveEntryFromAutoComplete(string valueToRemove, RadAutoCompleteBox racb)
        {
            AutoCompleteBoxEntry entryToRemove = null;
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                if (entry.Value == valueToRemove)
                {
                    entryToRemove = entry;
                    break;
                }
            }
            if (entryToRemove != null)
            {
                racb.Entries.Remove(entryToRemove);
            }
        }

        private void UpdateSelectedItems(string text, RadGrid grid)
        {
            foreach (GridDataItem item in grid.SelectedItems)
            {
                if (grid.ClientID == "rgCreditRecs")
                {
                    if (item["CreditRecommendation"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgPorgramGoals")
                {
                    if (item["GoalDescription"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgTransferDestinations")
                {
                    if (item["TransferDestination"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgExhibits")
                {
                    if (item["Title"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
            }
        }

        private void UpdateAutoCompleteBox(string value, RadAutoCompleteBox racb)
        {
            bool alreadyExists = false;
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                if (entry.Text == value)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
            {
                AutoCompleteBoxEntry newEntry = new AutoCompleteBoxEntry();
                newEntry.Text = value;
                newEntry.Value = value;
                racb.Entries.Add(newEntry);
            }
        }

        private string GetSelectedFilters(RadAutoCompleteBox racb)
        {
            List<string> filters = new List<string>();
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                filters.Add(entry.Value);
            }
            return string.Join("|", filters.Distinct().ToList());
        }

        public static bool CollegeHaveVeterans(int college_id)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM veteran WHERE collegeid = @CollegeId) THEN 1 ELSE 0 END", connection);
                cmd.Parameters.AddWithValue("@CollegeId", college_id);
                connection.Open();
                try
                {
                    int result = (int)cmd.ExecuteScalar();
                    return result == 1;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

    }
}
using ems_app.Controllers;
using System.Diagnostics;
using Telerik.Web.UI.Widgets;


namespace ems_app.modules.military
{
    public partial class StudentList : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        int _VeteranID = 0;
        static int _MenuID = 64;
        public class ExhibitInfo
        {
            public int ExhibitID { get; set; }
            public string AceID { get; set; }
            public DateTime TeamRevd { get; set; }
            public String StartDate { get; set; }
            public String EndDate { get; set; }
        }

        private int totalItemCount;

        List<string> selectedFilters = new List<string>();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Session["CPLSearchUpload"] = 0;
                    ucUploadStudents.SampleFilePath = "~/Common/sampleFiles/Students.csv?v=0";
                    ucUploadStudents.DeleteAndReplaceWarning = false;
                    pnlUpload.Style["display"] = "none";
                    pnlUploadCPLDoc.Style["display"] = "none";
                    rbCloseUpload.Visible = false;
                    if (Session["PotentialStudent"] != null && Session["PotentialStudent"].ToString() == "1")
                    {
                    }
                    else
                    {
                        Session["PotentialStudent"] = 0;
                    }
                    RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));
                    RadButton1.NavigateUrl = "../military/Student.aspx?VeteranID=" + EncryptVetID_SI("0");
                }
    
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "StudentList Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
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

        protected void rgStudents_OnItemEvent(object sender, GridItemEventArgs e)
        {
            if (e.EventInfo is GridInitializePagerItem)
            {
                totalItemCount = (e.EventInfo as GridInitializePagerItem).PagingManager.DataSourceCount;
            }
        }

        protected void rgStudents_OnItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridPagerItem)
            {
                GridPagerItem pagerItem = (GridPagerItem)e.Item;
                RadComboBox PageSizeCombo = (RadComboBox)pagerItem.FindControl("PageSizeComboBox");
                RadComboBoxItem item1 = new RadComboBoxItem();
                item1 = new RadComboBoxItem("Show All", totalItemCount.ToString());
                item1.Attributes.Add("ownerTableViewId", e.Item.OwnerTableView.ClientID);
                PageSizeCombo.Items.Add(item1);

            }
        }

        protected void rgStudents_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.CommandName == "ExportToExcel")
            {
                grid.MasterTableView.ExportToExcel();
            }
            if (e.CommandName == "Clear")
            {
                ClearAllFilters();
                ClearGridFilters();
                ResetFilters();
            }
            if (e.CommandName == "Refresh")
            {
                rgStudents.Rebind();
            }
            if (e.CommandName == "btnEditStudent")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                Session["EditStudent"] = "True";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", string.Format("window.open('../military/Student.aspx?VeteranID={0}')", EncryptVetID_SI(itemDetail["id"].Text)), true);
            }
            if (e.CommandName == "ViewMilitarCredits")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/CPLSummaryReport.aspx')", true);
            }
            /* if (e.CommandName == "NewStudent")
            {
                Session["EditStudent"] = "False";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/Student.aspx')", true);
            }
            */
            if (e.CommandName == "UpdateStatus")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                switch (e.CommandArgument)
                {
                    case "CPLDoc":
                        if (itemDetail["CPLDoc"].Text == "True")
                        {
                            UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", itemDetail["CPLDoc"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        }
                        else
                        {
                            if (itemDetail["NeedsFurtherReview"].Text == "True" || itemDetail["IsValidPDFFormat"].Text == "False")
                            {
                                hfStudentID.Value = itemDetail["id"].Text;
                                var script = "function f(){$find(\"" + modalConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            }
                            else
                            {
                                UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", itemDetail["CPLDoc"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                            }
                        }
                        break;
                    case "EdPlan":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "2", itemDetail["EdPlan"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Analysis":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "4", itemDetail["Analysis"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Counselor":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "6", itemDetail["Counselor"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Student":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "7", itemDetail["Student"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Transcribed":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "8", itemDetail["Transcribed"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "GlobalCR":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "3", itemDetail["GlobalCR"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    case "Applied":
                        UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "5", itemDetail["Applied"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
                        break;
                    default:
                        break;
                }
                rgStudents.Rebind();

            }
        }
        
        protected void btnDownloadJst_OnClick(object sender, EventArgs e)
        {
            // Get the selected items from the grid
            var students = rgStudents.SelectedItems;
            if (students.Count <= 0)
            {
                selectNoJstWindowManager.RadAlert("No rows selected.", 300, 150, "Alert", null);
                return;
            }
            Session["batchJSTDownload"] = new List<int>();
            List<int> batchJSTDownloadArray = Session["batchJSTDownload"] as List<int>;
            // Iterate through the selected items (NOTE: the selected items are guaranteed to have JST's)
            foreach (GridDataItem student in students)
            {
                // with user's ID, get the ID of each user's JST file
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string selectQuery = $"SELECT id, Filename, BinaryData, FileDescription FROM VeteranDocuments WHERE VeteranID={student["id"].Text} AND DocumentTypeID=1;";
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(selectQuery, conn))
                    {
                        // Execute the command and obtain a reader
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Iterate through the results
                            while (reader.Read())
                            {
                                // Access the column values by column name or index
                                // store ID of user's JST file
                                int jstId = reader.GetInt32(0);
                                // store in session batch jst array to be sent to download handler
                                batchJSTDownloadArray.Add(jstId);
                            }
                        }
                    }
                }
            }
            // save all jst file ids for download handler
            Session["batchJSTDownload"] = batchJSTDownloadArray;
            // send to download handler
            string url = "../popups/BatchJstDownload.aspx"; // Replace with your target URL
            string script = $"window.open('{url}', '_blank');";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenNewTab", script, true);
        }

        protected void rgStudents_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            GridTableView tableView = e.Item.OwnerTableView;
            if (e.SortExpression == "EligibleCredits" || e.SortExpression == "CreditsInReview" || e.SortExpression == "AppliedCredits" || e.SortExpression == "TranscribedCredits")
            {
                e.Canceled = true;
                GridSortExpression expression = new GridSortExpression();
                expression.FieldName = e.SortExpression;

                GridSortExpression sortExpressionFound;
                bool trySortExpression = tableView.SortExpressions.TryGetExpression(e.SortExpression, out sortExpressionFound);

                if (tableView.SortExpressions.Count == 0 || trySortExpression == false)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.None)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Descending)
                {
                    expression.SortOrder = GridSortOrder.Ascending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Ascending)
                {
                    expression.SortOrder = GridSortOrder.None;
                }

                tableView.SortExpressions.AddSortExpression(expression);
                tableView.Rebind();
            }
        }

        protected void rbScanJST_Click(object sender, EventArgs e)

        //DO NOT MODIFY - USED FOR BATCH SCANNING JSTs IN THE DATABASE
        {

            //for each veteranID
            var dt = GlobalUtil.GetDataTable("SELECT Veteran.id FROM Veteran inner join VeteranDocuments vd on vd.VeteranID = Veteran.id order by Veteran.id");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)

                {
                    var VeteranID = dt.Rows[i].ItemArray[0].ToString();
                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@VeteranID", VeteranID)
                    };

                    var dt2 = GlobalUtil.GetDataTableWithParameters("SELECT * FROM [dbo].[VeteranDocuments] WHERE [VeteranID] = @VeteranID AND [Field] = 'student_joint_services' AND FileName not like '%EducationInformation.pdf' ORDER BY [id] DESC", CommandType.Text, parameters);


                    if (dt2.Rows.Count > 0)
                    {
                        byte[] fileBytes = (byte[])dt2.Rows[0]["BinaryData"];
                        var VeteranDocumentID = (int)dt2.Rows[0]["id"];
                        Stream outStream = new MemoryStream(fileBytes);
                        TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();

                        var valid = pdf.IsValidPDFFormatForScan(outStream);
                        switch (valid)
                        {
                            //case 0:
                            //    //image file, update valid PDF flag in veteran document table = false
                            //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //    {
                            //        SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                            //        conn.Open();

                            //        cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                            //        cmd.ExecuteNonQuery();
                            //    }
                            //    break;
                            //case 1:
                            //    //unreadable, update valid PDF flag in veteran document table = false
                            //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //    {
                            //        SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                            //        conn.Open();

                            //        cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                            //        cmd.ExecuteNonQuery();
                            //    }
                            //    break;
                            case 2:
                                //found SSN, update valid PDF flag in veteran document table = false
                                //or multiple JST's in PDF(depending on scan)
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 0 WHERE id = @VeteranDocumentID", conn);
                                    conn.Open();

                                    cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                                    cmd.ExecuteNonQuery();
                                }
                                break;
                            case 0:
                            case 1:
                                //OK update valid PDF flag in veteran document table = true
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET IsValidPdfFormat = 1 WHERE id = @VeteranDocumentID", conn);
                                    conn.Open();

                                    cmd.Parameters.Add("@VeteranDocumentID", SqlDbType.Int).Value = VeteranDocumentID;
                                    cmd.ExecuteNonQuery();
                                }
                                break;


                        }

                    }
                }


            }
        }


        protected void btnCompleteUpload_Click(object sender, EventArgs e)
        {
            //COMMENTED STUDENT INTAKE
            int JstUploadCount = 0;
            int JstProcessCount = 0;
            int JstErrorCount = 0;
            int JstNoticeCount = 0;

            bool exist = false;
            string msg = "";
            List<string> images = new List<string>(); // 2022-11-28
            List<string> errors = new List<string>(); // 2022-11-28
            List<string> veteransWithImages = new List<string>();
            List<string> veteransWithMultipleJSTs = new List<string>();
            List<string> veteransWithErrors = new List<string>();
            List<string> veteransWithNotices = new List<string>();
            List<string> veteransSuccessful = new List<string>();
            List<string> unreadable = new List<string>();
            List<string> veteransWithUnreadablePDF = new List<string>();

            TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();
            List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = new List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse>();
            try
            {
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {
                    bool validPdfFormat = false;
                    bool readablePDF = false;
                    bool redactedSSN = false;
                    bool jstLooksGood = false;

                    foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                    {
                        using (Stream streamJST = uploadedFile.InputStream)
                        {
                            // First check for an image. If it's an image, we can't redact it so we need to ask what the user wants to do.
                            // The challenge is that the user may upload a mix of images and pdfs, so we need to decide how to handle these.
                            var valid = pdf.IsValidPDFFormatForScan(streamJST);
                            switch (valid)
                            {
                                case 0:
                                    jstLooksGood = false;
                                    validPdfFormat = false;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 1:
                                    jstLooksGood = false;
                                    validPdfFormat = true;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 2:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = false;
                                    break;
                                case 3:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = true;
                                    break;
                            }

                            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                try
                                {
                                    int vetIndex = 0;

                                    ImportProcess pdfreader = new ImportProcess(GlobalUtil.ReadSetting("AzureCVEndpoint"), GlobalUtil.ReadSetting("AzureCVSubscriptionKey"));
                                    ems_app.Utility.AsyncHelper.RunSync(() => pdfreader.Import(streamJST));

                                    foreach (ITPI.JSTranscriptPDFReader.Entities.Veteran veteran in pdfreader.CurrentVeterans)
                                    {
                                        // save records, parse images but collect names of veterans with image JST's
                                        if (!validPdfFormat)
                                        {
                                            images.Add(uploadedFile.GetName());
                                            veteransWithImages.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        else if (!readablePDF)
                                        {
                                            unreadable.Add(uploadedFile.GetName());
                                            veteransWithUnreadablePDF.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        if (pdfreader.TranscriptCount > 1)
                                        {
                                            veteransWithMultipleJSTs.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                        }
                                        if (pdfreader.ErrorMessage.Count > vetIndex)
                                        {
                                            if (string.IsNullOrEmpty(pdfreader.ErrorMessage[vetIndex]))
                                            {
                                                if (pdfreader.SummaryCourseLists.Count > vetIndex)
                                                {
                                                    crs = pdfreader.SummaryCourseLists[vetIndex];
                                                    AddVeteran(veteran, jstLooksGood);
                                                    LoadACECourses(crs);
                                                    LoadCreditRecommendations(crs);

                                                    JstProcessCount += 1;
                                                    veteransSuccessful.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");

                                                    if (!string.IsNullOrEmpty(pdfreader.NoticeMessage[vetIndex]))
                                                    {
                                                        JstNoticeCount += 1;
                                                        veteransWithNotices.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ALERT: " + pdfreader.NoticeMessage[vetIndex]);
                                                    }

                                                    if (jstLooksGood)   // save JST
                                                    {
                                                        using (Stream stream = uploadedFile.InputStream)
                                                        {
                                                            byte[] fileByes;
                                                            Stream outStream;
                                                            // Load the credit recs into a string List<> once for faster lookups
                                                            // and to pass into TelerikPDF without needing a reference to our entities
                                                            List<string> creditRecommendations = new List<string>();

                                                            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse cr in crs)
                                                            {
                                                                foreach (ITPI.JSTranscriptPDFReader.Entities.CourseCreditRecommendation rec in cr.CreditRecommendations)
                                                                {
                                                                    creditRecommendations.Add(rec.Criteria);
                                                                }
                                                            }

                                                            if (pdf.ProcessStreamAndSave(stream, creditRecommendations, veteran.JSTFirstPage, veteran.JSTLastPage))
                                                            {
                                                                outStream = pdf.OutputStream;
                                                                fileByes = new byte[outStream.Length];
                                                            }
                                                            else
                                                            {
                                                                outStream = stream;
                                                                fileByes = new byte[stream.Length];
                                                            }

                                                            string fileName;
                                                            if (pdfreader.TranscriptCount > 1)
                                                            {
                                                                fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}{uploadedFile.GetExtension()}";
                                                            }
                                                            else
                                                            {
                                                                fileName = uploadedFile.FileName.Replace(",", "_").Replace(";", "_");
                                                            }

                                                            outStream.Position = 0;
                                                            outStream.Read(fileByes, 0, fileByes.Length);
                                                            // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                                            //stream.Position = 0;
                                                            //stream.Read(fileByes, 0, fileByes.Length);
                                                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                            {
                                                                SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate)" +
                                                                                        " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate)", conn);
                                                                conn.Open();
                                                                cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                                                //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                                                                cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                cmd.Parameters.AddWithValue("@DocumentTypeID", 1);
                                                                cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);

                                                                try
                                                                {
                                                                    if (conn.State == ConnectionState.Open)
                                                                    {
                                                                        conn.Close();
                                                                    }
                                                                    conn.Open();
                                                                    if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                                                                    {
                                                                        int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                                                                        JstUploadCount += 1;
                                                                    }
                                                                    else
                                                                    {
                                                                        exist = true;
                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                {

                                                                }
                                                                conn.Close();

                                                            }
                                                        }
                                                        //save Education pages
                                                        if(veteran.EducationFirstPage > 0 && veteran.EducationLastPage > 0)
                                                        {
                                                            using (Stream stream = uploadedFile.InputStream)
                                                            {
                                                                byte[] fileByes;
                                                                Stream outStream;

                                                                pdf.ProcessAndSaveNoRedaction(stream, veteran.EducationFirstPage, veteran.EducationLastPage);
                                                                outStream = pdf.OutputStream;
                                                            fileByes = new byte[outStream.Length];

                                                                string fileName;
                                                                fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}_EducationInformation{uploadedFile.GetExtension()}";

                                                                outStream.Position = 0;
                                                                outStream.Read(fileByes, 0, fileByes.Length);
                                                                // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                                                //stream.Position = 0;
                                                                //stream.Read(fileByes, 0, fileByes.Length);
                                                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                                {
                                                                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate, IsBlank)" +
                                                                                            " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate, @IsBlank)", conn);
                                                                    cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                    cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                    cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                    cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                                                    //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                    cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                                                                    cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                    cmd.Parameters.AddWithValue("@DocumentTypeID", 9);
                                                                    cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                                                                    cmd.Parameters.AddWithValue("@IsBlank", veteran.EducationIsBlank.ToString());

                                                                    try
                                                                    {
                                                                        if (conn.State == ConnectionState.Open)
                                                                        {
                                                                            conn.Close();
                                                                        }
                                                                        conn.Open();
                                                                        if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                                                                        {
                                                                            cmd.ExecuteScalar();
                                                                        }

                                                                    }
                                                                    catch (Exception ex)
                                                                    {

                                                                    }
                                                                    conn.Close();

                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                JstErrorCount += 1;
                                                veteransWithErrors.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ERROR MESSAGE: " + pdfreader.ErrorMessage[vetIndex]);
                                            }

                                            vetIndex++;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    JstErrorCount += 1;
                                    //2022-08-24 DISPLAY ERROR MESSAGE IF UPLOAD DID NOT WORK SUCCESSFULLY
                                    //DisplayMessage(false, string.Format("Oops! It looks as though the JST you are attempting to upload has no summary page. Please upload the summary page or manually load the exhibit IDs within the student record!", Jstcount.ToString()));
                                }
                            }
                        }
                    }


                    string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                    rnStudentIntake.Text = "";
                    rgStudents.DataBind();

                    if (JstProcessCount > 0)
                    {
                        rnStudentIntake.Text = $" <strong> {JstProcessCount.ToString()} JST file information was loaded successfully.</strong><br/>" +
                        $"{string.Join(";<br/> ", veteransSuccessful)}";
                    }

                    if (JstNoticeCount > 0)
                    {
                        if (JstNoticeCount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong> {JstNoticeCount.ToString()} JST file had an alert.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithNotices)}";
                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong> {JstNoticeCount.ToString()} JST files had an alert.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithNotices)}";
                        }
                            
                    }

                    if (JstErrorCount > 0)
                    {
                        if (JstErrorCount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST file had an error and was not uploaded and a student profile was not created.</strong><br/> " +
                            $"{string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/>There are two options for this student:";
                            rnStudentIntake.Text += $" <br/> 1.	Upload an another PDF version of the JST (see " + link + " to obtain a JST).";
                            rnStudentIntake.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the student; Click on the pencil icon to edit the student record; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary page.";

                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST files had errors and were not uploaded and student profiles were not created.</strong><br/> " +
                            $"{string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/>There are two options for these students:";
                            rnStudentIntake.Text += $" <br/> 1.	Upload other PDF versions of the JST's (see " + link + " to obtain a JST).";
                            rnStudentIntake.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the students; Click on the pencil icon to edit the student records; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary pages.";
                        }

                    }

                    if (images.Count > 0)
                    {
                        if (images.Count == 1)
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {images.Count.ToString()} JST file was an image file rather than an original PDF.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithImages)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded but the JST was not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            //rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            //rnStudentIntake.Text += $" <li>The file was uploaded and a caution icon " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " was added to Step 1 for the student.</li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {images.Count.ToString()} JST files were image files rather than original PDF's.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithImages)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded but the JST's were not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            //rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            //rnStudentIntake.Text += $" <li>The files were uploaded and caution icons " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " were added to Step 1 for the students.</li>";
                            rnStudentIntake.Text += $" <li>Please review JSTs and Student Information pages and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST's (" + link + ") and reupload the JST's. </strong>";
                        }
                    }
                    if (unreadable.Count > 0)
                    {
                        if (unreadable.Count == 1)
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST file could not be redacted.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded but the JST was not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST file could not be redacted.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded but the JST's were not uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                    }

                    if (veteransWithMultipleJSTs.Count > 0)
                    {
                        rnStudentIntake.Text += $" <br/><br/><span style='font-weight:bold; color:red;'>Warning: </span>Multiple JST files were identified in PDF.<br/>" +
                        $"{string.Join(";<br/> ", veteransWithMultipleJSTs)}" + $"<br/>";
                        rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; color:red;'>Important: </span>The JST's were split and saved to each veterans profile.</li></ul>";
                        rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                    }

                    if (JstProcessCount > 0)
                    {
                        rnStudentIntake.Text += $" <br/><br/> Please review all successfully uploaded JST files and manually add missing Ace Exhibits to the Eligible Credits table using the <strong>Manually Add Exhibit</strong> button.";
                    }

                    // 2022-11-28 - I'm not sure why this is here below. Maybe you don't have it in your code.

                    //{
                    //    msg += "It looks like you are attempting to create a duplicate student record.";   
                    //}   
                    rgStudents.Rebind();
                    rnStudentIntake.Show();
                }
                loadingDiv.Style["display"] = "none";
                pnlUploadCPLDoc.Style["display"] = "none";
                RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));
            }
            catch (Exception ex)
            {
                rnStudentIntake.Text = ex.Message;
                rnStudentIntake.Show();
            }
        }


        private void LoadCreditRecommendations(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> cred)
        {
            var credit_recommendation = "";
            var containsMilitaryRanks = false;
            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in cred)
            {
                if (c.CreditRecommendations != null)

                {
                    foreach (var item in c.CreditRecommendations)
                    {

                        // 02/01/23 if credit = 0 need to show credit recommendation text coming from JST
                        //if (item.Credit == 0)
                        //{
                        //    credit_recommendation = "";
                        //}
                        //else 
                        if (item.Credit == 1)
                        {
                            credit_recommendation = string.Format("{0} hour in {1}", item.Credit, item.Subject);
                        }
                        else
                        {
                            credit_recommendation = string.Format("{0} hours in {1}", item.Credit, item.Subject);
                        }

                        //check if credit recommendation exists
                        var veteran_cr_exists = CheckVeteranCreditRecommendationsExists(_VeteranID, c.AceID, credit_recommendation, c.CourseNumber, item.Level);
                        if (veteran_cr_exists == 0)
                        {
                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                SqlCommand cmd = new SqlCommand("spVeteranCreditRecommendations_Insert", conn);

                                cmd.CommandType = CommandType.StoredProcedure;

                                conn.Open();

                                cmd.Parameters.AddWithValue("@VeteranId", _VeteranID);
                                cmd.Parameters.AddWithValue("@AceID", c.AceID.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@TeamRevd", GetTeamRevd(Convert.ToInt32(_VeteranID), c.AceID));
                                cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@MilitaryCourseNumber", c.CourseNumber.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@CourseVersion", c.CourseVersion.Trim(new Char[] { ' ', '.' }));
                                cmd.Parameters.AddWithValue("@Level", item.Level.Trim(new Char[] { ' ', '.' }));
                                int count = cmd.ExecuteNonQuery();
                            }
                        }
                        containsMilitaryRanks = Controllers.Criteria.ContainsMilitaryRanks(item.Subject);
                    }
                    if (containsMilitaryRanks)
                    {
                        Controllers.Criteria.UpdateCPLDoc(_VeteranID, false);
                    }
                }
            }
        }

        public static int CheckVeteranCreditRecommendationsExists(int veteranID, string aceID, string creditRecommendation, string courseNumber, string level)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE VeteranId = {veteranID} AND AceID = '{aceID}' AND CreditRecommendation = '{creditRecommendation}'  AND MilitaryCourseNumber = '{courseNumber}'  AND Level = '{level}') THEN 1 ELSE 0 END AS Result;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }


            }
            return result;
        }
        private void AddVeteranDoc(string fileName, string fileDescription, byte[] fileData)
        {
            if (!VeteranDocExists(_VeteranID, fileName))
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO VeteranDocuments" +
                    "([FileName], [FileDescription], [BinaryData], [VeteranID], [user_id], [Field]) " +
                    "VALUES(@FileName, @FileDescription, @BinaryData, @VeteranID, @user_id, 'student_joint_services') ", conn);

                    conn.Open();

                    cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 50).Value = fileName;
                    cmd.Parameters.Add("@FileDescription", SqlDbType.VarChar, 50).Value = fileName;
                    cmd.Parameters.AddWithValue("BinaryData", fileData);
                    cmd.Parameters.Add("@VeteranID", SqlDbType.Int).Value = _VeteranID;
                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Session["UserID"];
                    int count = cmd.ExecuteNonQuery();
                }
            }
        }
        private bool VeteranDocExists(int veteranID, string fileName)
        {
            bool exists = false;
            string queryString = "SELECT count(*) FROM VeteranDocuments" +
              " WHERE VeteranID = @VeteranID " +
              " AND FileName = @FileName";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();

                cmd.Parameters.Add(new SqlParameter("@VeteranID", veteranID));
                cmd.Parameters.Add(new SqlParameter("@FileName", fileName));

                exists = (int)cmd.ExecuteScalar() > 0;
            }

            return exists;
        }
        private void ShowMessage(List<string> errInvalidFormat, List<string> errorNoSummary)
        {
            if (errInvalidFormat.Count != 0)
            {
                rnStudentIntake.Text = $"Not loaded, invalid PDF Format: {String.Join(",", errInvalidFormat.Select(s => "'" + s + "'"))}";
                rnStudentIntake.Show();
            }

            if (errorNoSummary.Count != 0)
            {
                rnStudentIntake.Text = $"Not loaded, PDF has no Summary Section: {String.Join(",", errorNoSummary.Select(s => "'" + s + "'"))}";
                rnStudentIntake.Show();
            }
        }

        private void AddVeteran(ITPI.JSTranscriptPDFReader.Entities.Veteran veteran, bool jstLooksGood)
        {
            int id = 0;
            DateTime dtBirthDate;

            dtBirthDate = new DateTime(2021, 1, 1);   //DEFAULT DATE! 

            if (veteran.BirthDate != null)
            {
                dtBirthDate = (DateTime)veteran.BirthDate;
                id = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));

            }
            else
            {
                id = CheckVeteranExists(veteran.FirstName, veteran.LastName, Convert.ToInt32(Session["CollegeID"]));
            }

            var lookup = new Common.models.GenericLookup();
            var serviceID = lookup.GetServiceID(veteran.Branch);

            if (id > 0)
            {
                _VeteranID = id;
                sqlVeteran2.UpdateParameters["id"].DefaultValue = _VeteranID.ToString();
                sqlVeteran2.UpdateParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                sqlVeteran2.UpdateParameters["IsValidPDFFormat"].DefaultValue = jstLooksGood.ToString();
                sqlVeteran2.UpdateParameters["CPLDoc"].DefaultValue = jstLooksGood ? "1" : "0";
                sqlVeteran2.Update();
            }
            else
            {
                sqlVeteran.InsertParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                sqlVeteran.InsertParameters["FirstName"].DefaultValue = veteran.FirstName;
                sqlVeteran.InsertParameters["LastName"].DefaultValue = veteran.LastName;
                sqlVeteran.InsertParameters["Rank"].DefaultValue = veteran.Rank;
                sqlVeteran.InsertParameters["IsValidPDFFormat"].DefaultValue = jstLooksGood.ToString();
                sqlVeteran.InsertParameters["CPLDoc"].DefaultValue = jstLooksGood ? "1" : "0";

                if (veteran.BirthDate != null)
                {
                    sqlVeteran.InsertParameters["BirthDate"].DefaultValue = ((DateTime)veteran.BirthDate).ToShortDateString();
                }
                else
                {
                    veteran.BirthDate = new DateTime(2021, 01, 01);
                    sqlVeteran.InsertParameters["BirthDate"].DefaultValue = "01/01/2021";
                }
                //sqlVeteran.InsertParameters["BirthDate"].DefaultValue = dtBirthDate.ToShortDateString();
                if (Session["CollegeID"].ToString() != null)
                {
                    sqlVeteran.InsertParameters["CollegeID"].DefaultValue = Session["CollegeID"].ToString();
                }
                else
                {
                    sqlVeteran.InsertParameters["CollegeID"].DefaultValue = "1";
                }

                sqlVeteran.InsertParameters["ServiceID"].DefaultValue = serviceID == null ? "" : serviceID.ToString();

                int result = sqlVeteran.Insert();
                _VeteranID = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));
            }
        }


        private DateTime GetTeamRevd(int VeteranID, string AceID)
        {
            DateTime TeamRevd = System.DateTime.Now;
            string queryString = $"SELECT distinct TeamRevd FROM VeteranACECourse WHERE VeteranID = {@VeteranID} AND AceID = '{@AceID}' ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@VeteranID", VeteranID));
                cmd.Parameters.Add(new SqlParameter("@AceID", AceID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    TeamRevd = (DateTime)i;
            }

            return TeamRevd;
        }

        private int GetVeteranId(string lastName, string FirstName, DateTime birthDate, int collegeID)
        {
            int id = 0;
            string queryString = "SELECT id FROM Veteran " +
              " WHERE LastName = @LastName" +
              " AND FirstName = @FirstName " +
              " AND BirthDate = @BirthDate " +
              " AND CollegeID = @CollegeID ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@LastName", lastName));
                cmd.Parameters.Add(new SqlParameter("@FirstName", FirstName));
                cmd.Parameters.Add(new SqlParameter("@BirthDate", birthDate));
                cmd.Parameters.Add(new SqlParameter("@CollegeID", collegeID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    id = (Int32)i;
            }

            return id;
        }

        private void LoadACECourses(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs)
        {
            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in crs)
            {
                if (c.CourseDate != null || Convert.ToString(c.CourseDate) != "")
                {
                    UpdateAceIDbyCourseDate(c);
                    UpdateVeteranAceCourse(c.AceID, c.CourseDate, c.CourseNumber, c.CourseVersion, _VeteranID, Convert.ToInt32(Session["CollegeID"].ToString()));
                }
            }
        }
        public static void UpdateAceIDbyCourseDate(ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c)
        {
            DataSet ds = new DataSet();
            string sql = $"select * from fn_GetAceIDbyCourseDate('{c.AceID}','{c.CourseDate}','{c.CourseVersion}');";

            using (var adapter = new SqlDataAdapter(sql, ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                adapter.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    c.CourseDate = Convert.ToDateTime(dr["TeamRevd"].ToString());
                    c.CourseVersion = dr["VersionNumber"].ToString();
                }
            }

        }

        //public static string GetAceIDbyCourseDate(string _AceID, string _TeamRevDate, string _CourseVersion)
        //{
        //    string result = "";
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        SqlCommand cmd = connection.CreateCommand();
        //        connection.Open();
        //        try
        //        {
        //            cmd.CommandText = $"select TeamRevd from (select TeamRevd from fn_GetAceIDbyCourseDate('{_AceID}','{_TeamRevDate}','{_CourseVersion}')) A;";
        //            //result = ((string)cmd.ExecuteScalar());
        //            result = cmd.ExecuteScalar().ToString();
        //        }
        //        finally
        //        {
        //            connection.Close();
        //        }
        //    }
        //    return result;
        //}

        private void UpdateVeteranAceCourse(string AceID, DateTime? TeamRevd, string CourseNumber, string CourseVersion, int VeteranID, int CollegeID)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteranACECourse", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AceID", AceID);
                    cmd.Parameters.AddWithValue("@TeamRevd", TeamRevd);
                    cmd.Parameters.AddWithValue("@CourseNumber", CourseNumber);
                    cmd.Parameters.AddWithValue("@CourseVersion", CourseVersion);
                    cmd.Parameters.AddWithValue("@VeteranID", VeteranID);
                    cmd.Parameters.AddWithValue("@CollegeID", CollegeID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rgStudents_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridFilteringItem)
            {
                GridFilteringItem filteringItem = (GridFilteringItem)e.Item;
                DropDownList ddl = filteringItem.FindControl("RadComboBoxCPLType") as DropDownList;

                if (ddl != null)
                {
                    ddl.SelectedValue = hfCPLType.Value;
                }
                DropDownList ddlLM = filteringItem.FindControl("RadComboBoxLearningMode") as DropDownList;
                if (ddlLM != null)
                {
                    ddlLM.SelectedValue = hfLearningMode.Value;
                }
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                // default not make a student selectable (only selectable when student has JST)
                dataItem.SelectableMode = GridItemSelectableMode.None;
                LinkButton lk = (LinkButton)dataItem.FindControl("btnPublicUpload");
                if (dataItem["PotentialStudentStatus"].Text.Equals("True", StringComparison.OrdinalIgnoreCase))
                {
                    lk.Visible = true;
                    lk.Style.Add("color", "#0000FF !important;");
                }
                else
                {
                    if (dataItem["StudentIDUpdated"].Text.Equals("True", StringComparison.OrdinalIgnoreCase))
                    {
                        lk.Visible = true;
                        lk.Style.Add("color", "#c1c1c1 !important;");
                        lk.ToolTip = "A student ID was added to this publically uploaded student. This action confirms they attend your college.";
                    }
                }
                HtmlGenericControl linkIconCPLDoc = (HtmlGenericControl)dataItem.FindControl("linkIconCPLDoc");
                if (((DataRowView)e.Item.DataItem)["CPLDoc"].ToString() == "True")
                {
                    dataItem.SelectableMode = GridItemSelectableMode.ServerAndClientSide;
                    linkIconCPLDoc.Style.Add("color", "green");
                    linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "CPL documents successfully verified");
                }
                else
                {
                    if (((DataRowView)e.Item.DataItem)["NeedsFurtherReview"].ToString() == "True")
                    {
                        dataItem.SelectableMode = GridItemSelectableMode.ServerAndClientSide;
                        linkIconCPLDoc.Style.Add("color", "orange");
                        linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                        linkIconCPLDoc.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                    }
                    else
                    {
                        if (((DataRowView)e.Item.DataItem)["IsValidPDFFormat"].ToString() == "False")
                        {
                            RemoveCssClass(linkIconCPLDoc, "fa-check-circle");
                            linkIconCPLDoc.Style.Add("color", "orange");
                            linkIconCPLDoc.Attributes.Add("class", "fa-solid fa-triangle-exclamation fa-2xl");
                            linkIconCPLDoc.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                        }
                        else
                        {
                            linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                            linkIconCPLDoc.Attributes.Add("title", "CPL documents not verified");
                        }
                    }
                }


                if (((DataRowView)e.Item.DataItem)["EdPlan"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconEdPlan");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Analysis"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconAnalysis");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Counselor"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconCounselor");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Student"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconStudent");
                    myITag?.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Transcribed"].ToString() == "True")
                {
                    HtmlGenericControl myITag = (HtmlGenericControl)dataItem.FindControl("linkIconTranscribed");
                    myITag?.Style.Add("color", "green");
                }
            }
        }

        protected void rgCreditRecommendations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.CommandName == "RowClick")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["SelectedCreditRecommendation"] = itemDetail["CreditRecommendation"].Text;
                sqlVeteran.DataBind();
                rgStudents.DataBind();
            }
        }
        private void ClearAllFilters()
        {
            Session["SelectedCreditRecommendation"] = string.Empty;
            Session["PotentialStudent"] = 0;
            Session["CPLSearchUpload"] = 0;
            _Uploaded.Value = "";
            _EdPlan.Value = "";
            _Analysis.Value = "";
            _Counselor.Value = "";
            _Student.Value = "";
            _Transcribed.Value = "";
            _TransferDestination.Value = "";
            _ProgramGoals.Value = "";
            _Exhibit.Value = "";
            foreach (GridFilteringItem filterItem in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
            {
                var publicUploadedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsPublicUpload");
                if (publicUploadedToggle != null)
                {
                    publicUploadedToggle.Checked = false;
                    ViewState["rsPublicUpload"] = publicUploadedToggle.Checked;
                }
                var uploadedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsUploaded");
                if (uploadedToggle != null)
                {
                    uploadedToggle.Checked = false;
                    ViewState["rsUploaded"] = uploadedToggle.Checked;
                }
                var edPlanToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsEdPlan");
                if (edPlanToggle != null)
                {
                    edPlanToggle.Checked = false;
                    ViewState["rsEdPlan"] = edPlanToggle.Checked;
                }
                var analysisToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsAnalysis");
                if (analysisToggle != null)
                {
                    analysisToggle.Checked = false;
                    ViewState["rsAnalysis"] = analysisToggle.Checked;
                }
                var counselorToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsCounselor");
                if (counselorToggle != null)
                {
                    counselorToggle.Checked = false;
                    ViewState["rsCounselor"] = counselorToggle.Checked;
                }
                var studentToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsStudent");
                if (studentToggle != null)
                {
                    studentToggle.Checked = false;
                    ViewState["rsStudent"] = studentToggle.Checked;
                }
                var transcribedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsTranscribed");
                if (transcribedToggle != null)
                {
                    transcribedToggle.Checked = false;
                    ViewState["rsTranscribed"] = transcribedToggle.Checked;
                }
            }
            hfCPLType.Value = "";
            hfLearningMode.Value = "";
            rgStudents.MasterTableView.SortExpressions.Clear();
            sqlVeteran.DataBind();
            rgStudents.DataBind();
            rgCreditRecs.SelectedIndexes.Clear();
            rgTransferDestinations.SelectedIndexes.Clear();
            rgProgramGoals.SelectedIndexes.Clear();
            rgExhibits.SelectedIndexes.Clear();
        }

        //BATCH UPLOAD
        public static int CheckVeteranExists(string first_name, string last_name, int college_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) THEN (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@FirstName", first_name);
                    cmd.Parameters.AddWithValue("@LastName", last_name);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static int CheckVeteranAndIDExists(string first_name, string last_name, int college_id, string studentID)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) THEN (SELECT id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@FirstName", first_name);
                    cmd.Parameters.AddWithValue("@LastName", last_name);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static int CheckVeteranExhibitExists(int exhibit_id, int veteran_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranACECourse WHERE VeteranId = {veteran_id} AND ExhibitID = {exhibit_id}) THEN 1 ELSE 0 END AS Result;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public static ExhibitInfo GetExhibitInfo(string map_id, int college_id)
        {
            ExhibitInfo result = null;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    //cmd.CommandText = $"SELECT TOP 1 ID, AceID, TeamRevd, ISNULL(convert(varchar(20),StartDate,120),'') StartDate, ISNULL(convert(varchar(20),EndDate,120),'') EndDate FROM ACEExhibit WHERE AceID = '{map_id}' AND ( CollegeID IS NULL OR CollegeID = {college_id} ) ORDER BY EndDate DESC;";
                    cmd.CommandText = $"SELECT TOP 1 ID, AceID, TeamRevd, ISNULL(convert(varchar(20),StartDate,120),'') StartDate, ISNULL(convert(varchar(20),EndDate,120),'') EndDate FROM ACEExhibit WHERE AceID = '{map_id}' AND Status = 0 ORDER BY StartDate DESC;";
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader.HasRows)
                            {
                                result = new ExhibitInfo
                                {
                                    ExhibitID = reader.GetInt32(0),
                                    AceID = reader.GetString(1),
                                    TeamRevd = reader.GetDateTime(2),
                                    StartDate = reader.GetString(3),
                                    EndDate = reader.GetString(4)
                                };
                            }
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }


        public static int GetExhibitID(string map_id, int college_id)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT TOP 1 ISNULL(ID,0) FROM ACEExhibit WHERE AceID = '{map_id}' AND ( CollegeID IS NULL OR CollegeID = {college_id} ) ORDER BY EndDate DESC;";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
        public static int AddVeteran(string first_name, string middle_name, string last_name, string student_id, string mobile_phone, string email, int? service_id, int origin_id, string cpl_status, string transfer_destination, int college_id, int created_by, string notes)
        {
            int id = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteran", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@FirstName", first_name));
                    cmd.Parameters.Add(new SqlParameter("@MiddleName", middle_name));
                    cmd.Parameters.Add(new SqlParameter("@LastName", last_name));
                    cmd.Parameters.Add(new SqlParameter("@StudentID", student_id));
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", mobile_phone));
                    cmd.Parameters.Add(new SqlParameter("@Email", email));
                    cmd.Parameters.Add(new SqlParameter("@ServiceID", service_id));
                    cmd.Parameters.Add(new SqlParameter("@OriginID", origin_id));
                    cmd.Parameters.Add(new SqlParameter("@CPLStatusID", cpl_status));
                    cmd.Parameters.Add(new SqlParameter("@TransferDestination", transfer_destination));
                    cmd.Parameters.Add(new SqlParameter("@CollegeID", college_id));
                    cmd.Parameters.Add(new SqlParameter("@CreatedBy", created_by));
                    cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                    cmd.Parameters.AddWithValue("@BatchAdded", true);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();
                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }
        public static int AddVeteranExhibit(string map_id, DateTime teamr_revd, DateTime? start_date, DateTime? end_date, int veteran_id, int exhibit_id, int college_id)
        {
            int id = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("AddVeteranACECourseManually", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@AceID", map_id));
                    cmd.Parameters.Add(new SqlParameter("@TeamRevd", teamr_revd));
                    cmd.Parameters.Add(new SqlParameter("@StartDate", start_date));
                    cmd.Parameters.Add(new SqlParameter("@EndDate", end_date));
                    cmd.Parameters.Add(new SqlParameter("@VeteranID", veteran_id));
                    cmd.Parameters.Add(new SqlParameter("@ExhibitID", exhibit_id));
                    cmd.Parameters.Add(new SqlParameter("@CollegeID", college_id));
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();
                    id = Convert.ToInt32(outParm.Value);
                }
                return id;
            }
        }
        public static void UpdateVeteran(int veteran_id, string mobile_phone, string email, int? service_id, string student_id, string notes, int updatedBy)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateVeteranFromBatch", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@VeteranID", veteran_id));
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", mobile_phone));
                    cmd.Parameters.Add(new SqlParameter("@Email", email));
                    cmd.Parameters.Add(new SqlParameter("@ServiceID", service_id));
                    cmd.Parameters.Add(new SqlParameter("@StudentID", student_id));
                    cmd.Parameters.Add(new SqlParameter("@Notes", notes));
                    cmd.Parameters.Add(new SqlParameter("@UpdatedBy", updatedBy));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        protected void UploadStudents_FileUploaded(object sender, EventArgs e)
        {
            rgStudents.DataBind();
            RadPanelBar1.Visible = CollegeHaveVeterans(Convert.ToInt32(Session["CollegeID"]));

        }

        protected void rbUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "block";
            pnlUploadCPLDoc.Style["display"] = "none";
            rbCloseUpload.Visible = true;
            ucUploadStudents.ShowPanel = true;
            //string script = "function f(){$find(\"" + rw_customConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        protected void rbCloseUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "none";
            rbCloseUpload.Visible = false;
        }
        //BATCH UPLOAD

        protected void ddlCreditType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadComboBox ddl = (RadComboBox)sender;
            string selectedValue = ddl.SelectedValue;

            if (selectedValue == "") // If "All" is selected
            {
                hfCPLType.Value = string.Empty;
            }
            else
            {
                hfCPLType.Value = selectedValue;
            }
            sqlVeteran.DataBind();
        }

        protected void ddlLearningMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadComboBox ddl = (RadComboBox)sender;
            string selectedValue = ddl.SelectedValue;

            if (selectedValue == "") // If "All" is selected
            {
                hfLearningMode.Value = string.Empty;
            }
            else
            {
                hfLearningMode.Value = selectedValue;
            }
            sqlVeteran.DataBind();
        }

        protected void rsChange_CheckedChanged(object sender, EventArgs e)
        {
            RadSwitch changedSwitch = (RadSwitch)sender;
            string switchId = changedSwitch.ID;
            Boolean isChecked = (bool)changedSwitch.Checked;
            switch (switchId)
            {
                case "rsUploaded":
                    _Uploaded.Value = isChecked.ToString();
                    ViewState["rsUploaded"] = isChecked;
                    break;
                case "rsEdPlan":
                    _EdPlan.Value = isChecked.ToString();
                    ViewState["rsEdPlan"] = isChecked;
                    break;
                case "rsAnalysis":
                    _Analysis.Value = isChecked.ToString();
                    ViewState["rsAnalysis"] = isChecked;
                    break;
                case "rsCounselor":
                    _Counselor.Value = isChecked.ToString();
                    ViewState["rsCounselor"] = isChecked;
                    break;
                case "rsStudent":
                    _Student.Value = isChecked.ToString();
                    ViewState["rsStudent"] = isChecked;
                    break;
                case "rsTranscribed":
                    _Transcribed.Value = isChecked.ToString();
                    ViewState["rsTranscribed"] = isChecked;
                    break;
                default:
                    break;
            }
            rgStudents.DataBind();
        }

        private void UpdateStudentStatus(string college_id, string user_id, string nroStatus, string swStatus, string veteran_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateStudentStatus", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@collegeid", college_id);
                    cmd.Parameters.AddWithValue("@nroStatus", nroStatus);
                    cmd.Parameters.AddWithValue("@swStatus", swStatus);
                    cmd.Parameters.AddWithValue("@upd_user", user_id);
                    cmd.Parameters.AddWithValue("@ID", veteran_id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void rsPublicUpload_OnCheckChanged(object sender, EventArgs e)
        {
            var radSwitch = (Telerik.Web.UI.RadSwitch)sender;
            bool isChecked = (bool)radSwitch.Checked;
            // Save the state of the RadSwitch in ViewState
            ViewState["rsPublicUpload"] = isChecked;
            if (isChecked)
            {
                Session["PotentialStudent"] = 1;
            }
            else
            {
                Session["PotentialStudent"] = 0;
            }
            // Rebind the grid to apply any filtering logic
            rgStudents.Rebind();
            sqlVeteran.DataBind();
        }

        protected void rgStudents_PreRender(object sender, EventArgs e)
        {
            if (rgStudents.IsExporting)
            {
                foreach (GridFilteringItem item in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
                foreach (GridColumn col in rgStudents.MasterTableView.RenderColumns)
                {
                    if (col.UniqueName == "EdPlanExport" || col.UniqueName == "AnalysisExport" || col.UniqueName == "CounselorExport" || col.UniqueName == "StudentExport" || col.UniqueName == "TranscribedExport" || col.UniqueName == "DocUploadExport")
                    {
                        col.HeaderStyle.Width = 50;
                    }
                }
            }
            if (Session["RoleName"].ToString() != "Ambassador")
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = false;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = false;
            }
            else
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = true;
                rgStudents.AllowMultiRowSelection = true;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = true;
            }
            if (Session["RoleName"].ToString() != "Ambassador")
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = false;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = false;
            }
            else
            {
                GridItem item = rgStudents.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                RadButton downloadJstButton = item.FindControl("btnDownloadJst") as RadButton;
                downloadJstButton.Visible = true;
                rgStudents.AllowMultiRowSelection = true;
                rgStudents.MasterTableView.GetColumn("selectSingleJst").Display = true;
            }

            foreach (GridFilteringItem filterItem in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
            {
                // Public Upload Toggle
                var publicUploadToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsPublicUpload");
                if (publicUploadToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsPublicUpload"] != null)
                    {
                        publicUploadToggle.Checked = (bool)ViewState["rsPublicUpload"];
                    }
                }
                // Uploaded CPL Doc Toggle
                var uploadedCPLDocToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsUploaded");
                if (uploadedCPLDocToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsUploaded"] != null)
                    {
                        uploadedCPLDocToggle.Checked = (bool)ViewState["rsUploaded"];
                    }
                }
                // Ed Plan Toggle
                var edPlanToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsEdPlan");
                if (edPlanToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsEdPlan"] != null)
                    {
                        edPlanToggle.Checked = (bool)ViewState["rsEdPlan"];
                    }
                }
                // Analysis Toggle
                var analysisToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsAnalysis");
                if (analysisToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsAnalysis"] != null)
                    {
                        analysisToggle.Checked = (bool)ViewState["rsAnalysis"];
                    }
                }
                // Counselor Toggle
                var counselorToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsCounselor");
                if (counselorToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsCounselor"] != null)
                    {
                        counselorToggle.Checked = (bool)ViewState["rsCounselor"];
                    }
                }
                // Student Toggle
                var studentToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsStudent");
                if (studentToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsStudent"] != null)
                    {
                        studentToggle.Checked = (bool)ViewState["rsStudent"];
                    }
                }
                // Transcribed Toggle
                var transcribedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsTranscribed");
                if (transcribedToggle != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsTranscribed"] != null)
                    {
                        transcribedToggle.Checked = (bool)ViewState["rsTranscribed"];
                    }
                }
            }
        }
        protected void sqlVeteran_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            e.Command.CommandTimeout = 60;
        }

        protected void ClearGridFilters()
        {
            rgStudents.MasterTableView.FilterExpression = "";
            foreach (GridColumn column in rgStudents.MasterTableView.Columns)
            {
                column.CurrentFilterFunction = GridKnownFunction.NoFilter;
                column.CurrentFilterValue = string.Empty;
                column.AndCurrentFilterFunction = GridKnownFunction.NoFilter;
                column.AndCurrentFilterValue = string.Empty;
            }
            rgStudents.Rebind();
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", "1", hfStudentID.Value);
            rgStudents.Rebind();
        }
        private void RemoveCssClass(HtmlGenericControl control, string classToRemove)
        {
            string currentClasses = control.Attributes["class"];

            if (!String.IsNullOrEmpty(currentClasses))
            {
                List<string> classList = currentClasses.Split(' ').ToList();
                classList.Remove(classToRemove);
                control.Attributes["class"] = String.Join(" ", classList);
            }
        }

        protected void Filter_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.CommandName == "FilterArticulations")
            {
                var item = e.Item as GridDataItem;
                if (item != null)
                {
                    selectedFilters.Clear();
                    item.Selected = true;
                    switch (e.CommandArgument.ToString())
                    {
                        case "TransferDestination":
                            racbSelectedTransferDestination.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["TransferDestination"].Text);
                                UpdateAutoCompleteBox(selectedItem["TransferDestination"].Text, racbSelectedTransferDestination);
                            }
                            _TransferDestination.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "ProgramGoal":
                            racbProgramGoal.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["GoalDescription"].Text);
                                UpdateAutoCompleteBox(selectedItem["GoalDescription"].Text, racbProgramGoal);
                            }
                            _ProgramGoals.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "CreditRecommendation":
                            racbSelectedCred.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["CreditRecommendation"].Text);
                                UpdateAutoCompleteBox(selectedItem["CreditRecommendation"].Text, racbSelectedCred);
                            }
                            Session["SelectedCreditRecommendation"] = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        case "Exhibit":
                            racbSelectedExhibit.Entries.Clear();
                            foreach (GridDataItem selectedItem in grid.SelectedItems)
                            {
                                selectedFilters.Add(selectedItem["Title"].Text);
                                UpdateAutoCompleteBox(selectedItem["Title"].Text, racbSelectedExhibit);
                            }
                            _Exhibit.Value = string.Join("|", selectedFilters.Distinct().ToList());
                            break;
                        default:
                            break;
                    }
                    sqlVeteran.DataBind();
                }
            }
        }

        private void AddEntryAndSelectItem(string value, RadAutoCompleteBox racb)
        {
            racb.Entries.Clear();
            AutoCompleteBoxEntry newEntry = new AutoCompleteBoxEntry();
            newEntry.Text = value;
            newEntry.Value = value;
            racb.Entries.Add(newEntry);
        }


        protected void rbRefresh_Click(object sender, EventArgs e)
        {
            RadButton button = sender as RadButton;
            string commandArgument = button.CommandArgument;
            ResetFilters();
        }

        public void ResetFilters()
        {
            _TransferDestination.Value = string.Empty;
            rgTransferDestinations.SelectedIndexes.Clear();
            _ProgramGoals.Value = string.Empty;
            _Exhibit.Value = string.Empty;
            rgTransferDestinations.SelectedIndexes.Clear();
            rgProgramGoals.SelectedIndexes.Clear();
            rgCreditRecs.SelectedIndexes.Clear();
            rgExhibits.SelectedIndexes.Clear();
            Session["SelectedCreditRecommendation"] = string.Empty;
            rgTransferDestinations.DataBind();
            rgProgramGoals.DataBind();
            rgCreditRecs.DataBind();
            rgExhibits.DataBind();
            racbProgramGoal.Entries.Clear();
            racbSelectedTransferDestination.Entries.Clear();
            racbSelectedCred.Entries.Clear();
            racbSelectedExhibit.Entries.Clear();
        }

        protected void racbSelectedCred_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedCred.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgCreditRecs);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedCred);
                Session["SelectedCreditRecommendation"] = GetSelectedFilters(racbSelectedCred);
            }
            else
            {
                rgCreditRecs.SelectedIndexes.Clear();
                Session["SelectedCreditRecommendation"] = string.Empty;
            }
        }

        protected void racbProgramGoal_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbProgramGoal.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgProgramGoals);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbProgramGoal);
                _ProgramGoals.Value = GetSelectedFilters(racbProgramGoal);
            }
            else
            {
                _ProgramGoals.Value = string.Empty;
                rgProgramGoals.SelectedIndexes.Clear();
            }
        }

        protected void racbSelectedTransferDestination_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedTransferDestination.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgTransferDestinations);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedTransferDestination);
                _TransferDestination.Value = GetSelectedFilters(racbSelectedTransferDestination);
            }
            else
            {
                _TransferDestination.Value += string.Empty;
                rgTransferDestinations.SelectedIndexes.Clear();
            }
        }

        protected void racbSelectedExhibit_EntryRemoved(object sender, AutoCompleteEntryEventArgs e)
        {
            if (racbSelectedExhibit.Entries.Count > 0)
            {
                UpdateSelectedItems(e.Entry.Text, rgExhibits);
                RemoveEntryFromAutoComplete(e.Entry.Text, racbSelectedExhibit);
                _Exhibit.Value = GetSelectedFilters(racbSelectedExhibit);
            }
            else
            {
                _Exhibit.Value = string.Empty;
                rgExhibits.SelectedIndexes.Clear();
            }
        }

        protected void rbCloseUploadCPLDoc_Click(object sender, EventArgs e)
        {
            pnlUploadCPLDoc.Style["display"] = "none";
        }

        protected void rbUploadCPLDoc_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "none";
            pnlUploadCPLDoc.Style["display"] = "block";
        }

        protected void RemoveEntryFromAutoComplete(string valueToRemove, RadAutoCompleteBox racb)
        {
            AutoCompleteBoxEntry entryToRemove = null;
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                if (entry.Value == valueToRemove)
                {
                    entryToRemove = entry;
                    break;
                }
            }
            if (entryToRemove != null)
            {
                racb.Entries.Remove(entryToRemove);
            }
        }

        private void UpdateSelectedItems(string text, RadGrid grid)
        {
            foreach (GridDataItem item in grid.SelectedItems)
            {
                if (grid.ClientID == "rgCreditRecs")
                {
                    if (item["CreditRecommendation"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgPorgramGoals")
                {
                    if (item["GoalDescription"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgTransferDestinations")
                {
                    if (item["TransferDestination"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
                if (grid.ClientID == "rgExhibits")
                {
                    if (item["Title"].Text == text)
                    {
                        item.Selected = false;
                    }
                }
            }
        }

        private void UpdateAutoCompleteBox(string value, RadAutoCompleteBox racb)
        {
            bool alreadyExists = false;
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                if (entry.Text == value)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
            {
                AutoCompleteBoxEntry newEntry = new AutoCompleteBoxEntry();
                newEntry.Text = value;
                newEntry.Value = value;
                racb.Entries.Add(newEntry);
            }
        }

        private string GetSelectedFilters(RadAutoCompleteBox racb)
        {
            List<string> filters = new List<string>();
            foreach (AutoCompleteBoxEntry entry in racb.Entries)
            {
                filters.Add(entry.Value);
            }
            return string.Join("|", filters.Distinct().ToList());
        }

        public static bool CollegeHaveVeterans(int college_id)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM veteran WHERE collegeid = @CollegeId) THEN 1 ELSE 0 END", connection);
                cmd.Parameters.AddWithValue("@CollegeId", college_id);
                connection.Open();
                try
                {
                    int result = (int)cmd.ExecuteScalar();
                    return result == 1;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

    }
}