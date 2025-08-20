using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ITPI.JSTranscriptPDFReader.AzureComputerVision;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using GridColumn = Telerik.Web.UI.GridColumn;
using ems_app.Common.infrastructure;
using System.Collections;
using Newtonsoft.Json;
using System.Web;
using System.Diagnostics;
using DocumentFormat.OpenXml.Math;
using System.Threading.Tasks;
using System.Web.Services;
using static ems_app.Common.infrastructure.MapApiJstResult;
using System.Runtime.InteropServices.ComTypes;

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

        // #1757 - class used to return the student list totals to the client (javascript)
        public class StudentListTotals
        {
            public string EligibleCredits { get; set; }
            public string CreditsInReview { get; set; }
            public string AppliedCredits { get; set; }
            public string TranscribedCredits { get; set; }
        }

        // #1757 - class used to store the sql parameters and other related data; for getting the totals, this is serialized to JSON and stored in a hidden field for later use.
        private class StudentListQueryInfo
        {
            public SqlParameter[] Parameters { get; set; }
            public bool CancelCustomPaging { get; set; } = false;
            public bool DeleteRadGridSort { get; set; } = false;
            public SerializableParameter[] SerializableParameters { get; set; }
        }

        // #1757 - class use to serialize sql parameters. The SqlParameter class was not outputting most of the fields when it was serialized to JSON.
        private class SerializableParameter
        {
            public string ParameterName { get; set; }
            public object Value { get; set; }
        }

        // #1757 - enum used when getting the student list query info to determine which type of resultset to return.
        private enum StudentListResultsetType
        {
            Details,
            Totals
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            try
            {
                // Check if user should have read-only access to Student Log
                bool isReadOnly = Session["RoleName"] != null &&
                                 (Session["RoleName"].ToString() == "Faculty" ||
                                  Session["RoleName"].ToString() == "Articulation Officer") &&
                                 !(Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]));
                
                if (isReadOnly)
                {
                    Response.Redirect("~/AccessDenied.aspx");
                    return;
                }
                
                if (!IsPostBack)
                {
                    Session["CPLSearchUpload"] = 0;
                    ucUploadStudents.SampleFilePath = "~/Common/sampleFiles/Students.csv?v=0";
                    ucUploadStudents.DeleteAndReplaceWarning = false;
                    pnlUpload.Style["display"] = "none";
                    pnlUploadCPLDoc.Style["display"] = "none";
                    //rbCloseUpload.Visible = false;
                    // populate filters to reflect session variables, which could be passed from other pages
                    if (Session["PotentialStudent"] != null && Session["PotentialStudent"].ToString() == "1")
                    {
                        ViewState["rsPublicUpload"] = true;
                    }
                    else
                    {
                        Session["PotentialStudent"] = 0;
                    }
                    RadButton1.NavigateUrl = "../military/Student.aspx?VeteranID=" + EncryptVetID_SI("0");

                    var excludedColumns = new string[] { "EligibleCredits", "CreditsInReview", "AppliedCredits", "TranscribedCredits", "CollegeCount", "HighestPotentialCredits" };
                    ViewState["FilterAndSortBuilder"] = new RadGridFilterAndSortSqlBuilder(excludedColumns);

                    Logger.LogException(null,
                             "Access detected",
                             "",
                             4,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             null);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading Student List Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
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

                string url = string.Format("window.open('../military/Student.aspx?VeteranID={0}')", EncryptVetID_SI(itemDetail["id"].Text));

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

                if (e.CommandArgument.ToString() == "Transcribed")
                {
                    UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "8", itemDetail["Transcribed"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
              
                    string toastStatus = "";
                    if (itemDetail["Transcribed"].Text == "True")
                    {
                        toastStatus = "showCancelToast_Process()";
                    }
                    else
                    {
                        toastStatus = "showSuccessToast_Process()";
                    }
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "OpenToast", toastStatus, true);

                    rgStudents.Rebind();
                    return;
                }

               
                if (itemDetail[e.CommandArgument.ToString()].Text == "True")
                {
                    switch (e.CommandArgument)
                    {
                        case "CPLDoc":
                            UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", itemDetail["CPLDoc"].Text == "True" ? "0" : "1", itemDetail["id"].Text);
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

            if (e.CommandName == "Delete")
            {
                var itemDetail = (GridDataItem)e.Item;
                var veteranId = itemDetail["id"].Text;
                sqlVeteran.DeleteParameters["id"].DefaultValue = veteranId;
                sqlVeteran.Delete();

                Logger.LogException(null,
                 "Student Deleted",
                           "Veteran ID= " + veteranId,
                           6,
                           _MenuID,
                           Int32.Parse(Session["UserID"].ToString()),
                           null);
            }

            if (e.CommandName == "Filter")
            {
                var filterPair = (Pair)e.CommandArgument;
                var filterValue = grid.MasterTableView.GetColumn(filterPair.Second.ToString()).CurrentFilterValue.ToString();
                var filterAndSortBuilder = (RadGridFilterAndSortSqlBuilder)ViewState["FilterAndSortBuilder"];
                var filter = new RadGridFilterAndSortSqlBuilder.RadGridFilter()
                {
                    FilterFunction = filterPair.First.ToString(),
                    ColumnName = filterPair.Second.ToString(),
                    Value = filterValue
                };
                filter.ColumnPrefix = GetFilterSortColumnPrefix(filter.ColumnName);
                if (filter.ColumnName.Contains("Email"))
                {
                    filter.ParameterLength = 300;
                }
                else
                {
                    filter.ParameterLength = 50;
                }
                filterAndSortBuilder.AddFilter(filter);
            }
        }

        protected void btnDownloadJst_OnClick(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "uploading JST", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rgStudents_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            GridTableView tableView = e.Item.OwnerTableView;
            if (e.SortExpression == "EligibleCredits" || e.SortExpression == "CreditsInReview" || e.SortExpression == "AppliedCredits" || e.SortExpression == "TranscribedCredits" || e.SortExpression == "DocUpload" || e.SortExpression == "EdPlan" || e.SortExpression == "Analysis" || e.SortExpression == "Counselor" || e.SortExpression == "Student" || e.SortExpression == "Transcribed" || e.SortExpression == "CreatedOn")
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
            try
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
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Scanning JST File", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        protected void btnCompleteUpload_Click(object sender, EventArgs e)
        {
            int JstProcessCount = 0;
            int JstErrorCount = 0;
            int JstNoticeCount = 0;
            int JstSetToNACount = 0;

            List<string> images = new List<string>();
            List<string> errors = new List<string>();
            List<string> veteransWithImages = new List<string>();
            List<string> veteransWithMultipleJSTs = new List<string>();
            List<string> veteransWithErrors = new List<string>();
            List<string> veteransWithNotices = new List<string>();
            List<string> veteransSuccessful = new List<string>();
            List<string> unreadable = new List<string>();
            List<string> veteransWithUnreadablePDF = new List<string>();
            List<string> veteransWithSetToNA = new List<string>();

            TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();
            List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = new List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse>();
            //try
            //{
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {
                    foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                    {
                        using (Stream streamJST = uploadedFile.InputStream)
                        {
                            try
                            {
                                // call MapApi to parse JST
                                var processJstMultipleResult = MapApi.PostStream($"api/documents/Documents/ProcessJstMultiple?fileName={uploadedFile.FileName}&collegeId={Session["CollegeID"]}&userId={Session["UserID"]}", streamJST);
                                // deserialize the response
                                JstMultipleResult response = JsonConvert.DeserializeObject<JstMultipleResult>(processJstMultipleResult);

                                var fileUploaded = uploadedFile.FileName.Replace(",", "_").Replace(";", "_");
                                if (response == null)
                                {
                                    // response is null, log an error and update the user notification
                                    JstErrorCount += 1;
                                    veteransWithErrors.Add("Filename: " + fileUploaded);
                                    Logger.LogException(null,
                                                            $"The file: {fileUploaded} caused the following error: JSON response from MapApi is NULL.",
                                                            null,
                                                            3,
                                                            _MenuID,
                                                            Int32.Parse(Session["UserID"].ToString()),
                                                            "Upload into document section of student profile",
                                                            null);
                                }
                                else if (!string.IsNullOrEmpty(response.ErrorMessage))
                                {
                                    // error parsing the JST, log it and update the user notification
                                    JstErrorCount += 1;
                                    veteransWithErrors.Add("Filename: " + fileUploaded);
                                    Logger.LogException(null,
                                                        $"The file: {fileUploaded} caused the following error parsing the JST and was not saved: {string.IsNullOrEmpty(response.ErrorMessage)}.",
                                                        null,
                                                        3,
                                                        _MenuID,
                                                        Int32.Parse(Session["UserID"].ToString()),
                                                        "Upload CPL Docs Button",
                                                        null);

                                }
                                else
                                {
                                    // process the response
                                    foreach (VeteranJstResult veteranResult in response.VeteranJstResult)
                                    {
                                        if (!string.IsNullOrEmpty(veteranResult.ErrorMessage))
                                        {
                                            // error parsing the veteran(s) on the JST, log it and update the user notification
                                            JstErrorCount += 1;
                                            veteransWithErrors.Add(veteranResult.LastName + ", " + veteranResult.FirstName + " (Filename: " + uploadedFile.FileName + $") - ERROR MESSAGE: " + veteranResult.ErrorMessage);
                                            Logger.LogException(null,
                                                                $"The file: {fileUploaded} caused the following error parsing the JST veterans and was not saved: {string.IsNullOrEmpty(veteranResult.ErrorMessage)}.",
                                                                null,
                                                                3,
                                                                _MenuID,
                                                                Int32.Parse(Session["UserID"].ToString()),
                                                                "Upload CPL Docs Button",
                                                                null);

                                        }
                                        else
                                        {
                                            // no errors parsing JST
                                            // create successful JST upload log entry
                                            var collegeIDfromJST = Controllers.College.GetCollegeIDByName(veteranResult.CollegeNameOnJst).ToString();
                                            Logger.LogException(null,
                                                                $"The file {fileUploaded} has been uploaded into the System successfully with TranscriptCollegeName: {veteranResult.CollegeNameOnJst}.",
                                                                collegeIDfromJST,
                                                                3,
                                                                _MenuID,
                                                                Int32.Parse(Session["UserID"].ToString()),
                                                                "Upload CPL Docs Button", null);


                                            // update user notification for veteran
                                            JstProcessCount += 1;
                                            veteransSuccessful.Add(veteranResult.LastName + ", " + veteranResult.FirstName + " (Filename: " + uploadedFile.FileName + ")");

                                            if (!string.IsNullOrEmpty(veteranResult.NoticeMessage))
                                            {
                                                JstNoticeCount += 1;
                                                veteransWithNotices.Add(veteranResult.LastName + ", " + veteranResult.FirstName + " (Filename: " + uploadedFile.FileName + $") - ALERT: " + veteranResult.NoticeMessage);
                                            }

                                            if (veteranResult.CrSetToNa)
                                            {
                                                JstSetToNACount += 1;
                                                veteransWithSetToNA.Add(veteranResult.LastName + ", " + veteranResult.FirstName + " (Filename: " + uploadedFile.FileName + $")");
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                JstErrorCount += 1;
                                veteransWithErrors.Add("Filename: " + uploadedFile.GetName());
                                                Logger.LogException(ex,
                                                $"JST uploaded had errors being processed and was not saved.",
                                                "",
                                                3,
                                                _MenuID,
                                                Int32.Parse(Session["UserID"].ToString()),
                                                "Upload CPL Docs Button", null);
                            }

                            // end MapApi call


                            //// First check for an image. If it's an image, we can't redact it so we need to ask what the user wants to do.
                            //// The challenge is that the user may upload a mix of images and pdfs, so we need to decide how to handle these.
                            //var valid = pdf.IsValidPDFFormatForScan(streamJST);
                            //switch (valid)
                            //{
                            //    case -1:
                            //    case 0:
                            //        jstLooksGood = false;
                            //        validPdfFormat = false;
                            //        readablePDF = false;
                            //        redactedSSN = false;
                            //        break;
                            //    case 1:
                            //        jstLooksGood = false;
                            //        validPdfFormat = true;
                            //        readablePDF = false;
                            //        redactedSSN = false;
                            //        break;
                            //    case 2:
                            //        jstLooksGood = true;
                            //        validPdfFormat = true;
                            //        readablePDF = true;
                            //        redactedSSN = false;
                            //        break;
                            //    case 3:
                            //        jstLooksGood = true;
                            //        validPdfFormat = true;
                            //        readablePDF = true;
                            //        redactedSSN = true;
                            //        break;
                            //}

                            //if (string.IsNullOrEmpty(pdf.ErrorMessage))
                            //{
                            //    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //    {
                            //        try
                            //        {
                            //            int vetIndex = 0;
                            //            //var mStream = new MemoryStream();
                            //            //streamJST.CopyToAsync(mStream);
                            //            //streamJST.Seek(0, SeekOrigin.Begin);

                            //            ImportProcess pdfreader = new ImportProcess(GlobalUtil.ReadSetting("AzureCVEndpoint"), GlobalUtil.ReadSetting("AzureCVSubscriptionKey"));
                            //            ems_app.Utility.AsyncHelper.RunSync(() => pdfreader.Import(streamJST));

                            //            foreach (ITPI.JSTranscriptPDFReader.Entities.Veteran veteran in pdfreader.CurrentVeterans)
                            //            {
                            //                if (veteran.FirstName != null && veteran.LastName != null)
                            //                {
                            //                    bool crSetToNA = false;

                            //                    // save records, parse images but collect names of veterans with image JST's
                            //                    if (!validPdfFormat)
                            //                    {
                            //                        images.Add(uploadedFile.GetName());
                            //                        veteransWithImages.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                            //                    }
                            //                    else if (!readablePDF)
                            //                    {
                            //                        unreadable.Add(uploadedFile.GetName());
                            //                        veteransWithUnreadablePDF.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                            //                    }
                            //                    if (pdfreader.TranscriptCount > 1)
                            //                    {
                            //                        veteransWithMultipleJSTs.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                            //                    }
                            //                    if (pdfreader.ErrorMessage.Count > vetIndex)
                            //                    {
                            //                        if (string.IsNullOrEmpty(pdfreader.ErrorMessage[vetIndex]))
                            //                        {
                            //                            if (pdfreader.SummaryCourseLists.Count > vetIndex)
                            //                            {
                            //                                crs = pdfreader.SummaryCourseLists[vetIndex];
                            //                                AddVeteran(veteran, jstLooksGood);
                            //                                LoadACECourses(crs);
                            //                                LoadCreditRecommendations(crs, ref crSetToNA);

                            //                                JstProcessCount += 1;
                            //                                veteransSuccessful.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");

                            //                                if (!string.IsNullOrEmpty(pdfreader.NoticeMessage[vetIndex]))
                            //                                {
                            //                                    JstNoticeCount += 1;
                            //                                    veteransWithNotices.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ALERT: " + pdfreader.NoticeMessage[vetIndex]);
                            //                                }
                            //                                string fileUploaded = "";
                            //                                string collegeIDfromJST = "";
                            //                                fileUploaded = uploadedFile.FileName.Replace(",", "_").Replace(";", "_");

                            //                                if (crSetToNA)
                            //                                {
                            //                                    JstSetToNACount += 1;
                            //                                    veteransWithSetToNA.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $")");
                            //                                }

                            //                                //if (jstLooksGood)   // save JST
                            //                                //{

                            //                                string TranscriptCollegeName = veteran.TranscriptCollegeName;
                            //                                collegeIDfromJST = Controllers.College.GetCollegeIDByName(TranscriptCollegeName).ToString();

                            //                                using (Stream stream = uploadedFile.InputStream)
                            //                                {
                            //                                    byte[] fileByes;
                            //                                    Stream outStream;
                            //                                    // Load the credit recs into a string List<> once for faster lookups
                            //                                    // and to pass into TelerikPDF without needing a reference to our entities
                            //                                    List<string> creditRecommendations = new List<string>();

                            //                                    foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse cr in crs)
                            //                                    {
                            //                                        foreach (ITPI.JSTranscriptPDFReader.Entities.CourseCreditRecommendation rec in cr.CreditRecommendations)
                            //                                        {
                            //                                            creditRecommendations.Add(rec.Criteria);
                            //                                        }
                            //                                    }

                            //                                    if (pdf.ProcessStreamAndSave(stream, creditRecommendations, veteran.JSTFirstPage, veteran.JSTLastPage))
                            //                                    {
                            //                                        outStream = pdf.OutputStream;
                            //                                        fileByes = new byte[outStream.Length];
                            //                                    }
                            //                                    else
                            //                                    {
                            //                                        outStream = stream;
                            //                                        fileByes = new byte[stream.Length];
                            //                                    }

                            //                                    string fileName;
                            //                                    if (pdfreader.TranscriptCount > 1)
                            //                                    {
                            //                                        fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}{uploadedFile.GetExtension()}";
                            //                                    }
                            //                                    else
                            //                                    {
                            //                                        fileName = uploadedFile.FileName.Replace(",", "_").Replace(";", "_");
                            //                                    }

                            //                                    //check JST again if redacted
                            //                                    if (valid < 3)
                            //                                    {
                            //                                        valid = pdf.IsValidPDFFormatForScan(outStream);
                            //                                        if (valid < 3)
                            //                                        {
                            //                                            readablePDF = false;
                            //                                        }
                            //                                    }


                            //                                    outStream.Position = 0;
                            //                                    outStream.Read(fileByes, 0, fileByes.Length);
                            //                                    // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                            //                                    //stream.Position = 0;
                            //                                    //stream.Read(fileByes, 0, fileByes.Length);
                            //                                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //                                    {
                            //                                        SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate, IsRedacted)" +
                            //                                                                " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate, @IsRedacted)", conn);
                            //                                        conn.Open();
                            //                                        cmd.Parameters.AddWithValue("@FileName", fileName);
                            //                                        cmd.Parameters.AddWithValue("@FileDescription", fileName);
                            //                                        cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                            //                                        cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                            //                                        //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                            //                                        cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                            //                                        cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                            //                                        cmd.Parameters.AddWithValue("@DocumentTypeID", 1);
                            //                                        cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                            //                                        cmd.Parameters.AddWithValue("@IsRedacted", readablePDF);

                            //                                        try
                            //                                        {
                            //                                            if (conn.State == ConnectionState.Open)
                            //                                            {
                            //                                                conn.Close();
                            //                                            }
                            //                                            conn.Open();
                            //                                            if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                            //                                            {
                            //                                                int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                            //                                                JstUploadCount += 1;
                            //                                            }
                            //                                            else
                            //                                            {
                            //                                                exist = true;
                            //                                            }
                            //                                        }
                            //                                        catch (Exception ex)
                            //                                        {

                            //                                            Logger.LogException_Page(ex, "Completing uploading JST", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                            //                                        }
                            //                                        conn.Close();

                            //                                    }
                            //                                }
                            //                                //save Education pages
                            //                                if (veteran.EducationFirstPage > 0 && veteran.EducationLastPage > 0)
                            //                                {
                            //                                    using (Stream stream = uploadedFile.InputStream)
                            //                                    {
                            //                                        byte[] fileByes;
                            //                                        Stream outStream;

                            //                                        pdf.ProcessAndSaveNoRedaction(stream, veteran.EducationFirstPage, veteran.EducationLastPage);
                            //                                        outStream = pdf.OutputStream;
                            //                                        fileByes = new byte[outStream.Length];

                            //                                        string fileName;
                            //                                        fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}_EducationInformation{uploadedFile.GetExtension()}";

                            //                                        outStream.Position = 0;
                            //                                        outStream.Read(fileByes, 0, fileByes.Length);
                            //                                        // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                            //                                        //stream.Position = 0;
                            //                                        //stream.Read(fileByes, 0, fileByes.Length);
                            //                                        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            //                                        {
                            //                                            SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate, IsBlank, IsRedacted)" +
                            //                                                                    " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate, @IsBlank, @IsRedacted)", conn);
                            //                                            cmd.Parameters.AddWithValue("@FileName", fileName);
                            //                                            cmd.Parameters.AddWithValue("@FileDescription", fileName);
                            //                                            cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                            //                                            cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                            //                                            //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                            //                                            cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                            //                                            cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                            //                                            cmd.Parameters.AddWithValue("@DocumentTypeID", 9);
                            //                                            cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                            //                                            cmd.Parameters.AddWithValue("@IsBlank", veteran.EducationIsBlank.ToString());
                            //                                            cmd.Parameters.AddWithValue("@IsRedacted", readablePDF);

                            //                                            try
                            //                                            {
                            //                                                if (conn.State == ConnectionState.Open)
                            //                                                {
                            //                                                    conn.Close();
                            //                                                }
                            //                                                conn.Open();
                            //                                                if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, fileName, fileName) == 0)
                            //                                                {
                            //                                                    cmd.ExecuteScalar();
                            //                                                }

                            //                                            }
                            //                                            catch (Exception ex)
                            //                                            {
                            //                                                Logger.LogException_Page(ex, "Completing uploading JST", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                            //                                            }
                            //                                            conn.Close();

                            //                                        }
                            //                                    }
                            //                                }
                            //                                //UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "1", "1", _VeteranID.ToString());

                            //                                Logger.LogException(null,
                            //                                                    $"The file {fileUploaded} has been uploaded into the System successfully with TranscriptCollegeName: {veteran.TranscriptCollegeName}.",
                            //                                                    collegeIDfromJST,
                            //                                                    3,
                            //                                                    _MenuID,
                            //                                                    Int32.Parse(Session["UserID"].ToString()),
                            //                                                    "Upload CPL Docs Button", null);
                            //                            }
                            //                            //else
                            //                            //{
                            //                            //    Logger.LogException(null,
                            //                            //                        $"The file {fileUploaded} uploaded is unredactable and not saved. TranscriptCollegeName: {veteran.TranscriptCollegeName}",
                            //                            //                        collegeIDfromJST,
                            //                            //                        3,
                            //                            //                        _MenuID,
                            //                            //                       Int32.Parse(Session["UserID"].ToString()),
                            //                            //                        "Upload CPL Docs Button", null);
                            //                            //}

                            //                        }
                            //                        else
                            //                        {
                            //                            JstErrorCount += 1;
                            //                            veteransWithErrors.Add(veteran.LastName + ", " + veteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ERROR MESSAGE: " + pdfreader.ErrorMessage[vetIndex]);

                            //                            Logger.LogException(null,
                            //                                                $"JST uploaded had errors being processed and was not saved.",
                            //                                                "",
                            //                                                3,
                            //                                                _MenuID,
                            //                                                Int32.Parse(Session["UserID"].ToString()),
                            //                                                "Upload CPL Docs Button", null);
                            //                        }

                            //                        vetIndex++;
                            //                    }
                            //                }
                            //                else
                            //                {
                            //                    JstErrorCount += 1;
                            //                    veteransWithErrors.Add("Filename: " + uploadedFile.GetName());
                            //                    Logger.LogException(null,
                            //                            $"JST uploaded had errors being processed and was not saved.",
                            //                            "",
                            //                            3,
                            //                            _MenuID,
                            //                            Int32.Parse(Session["UserID"].ToString()),
                            //                            "Upload CPL Docs Button", null);
                            //                }
                            //            }
                            //        }

                            //        catch (Exception ex)
                            //        {
                            //            // exception while processing the JST
                            //            JstErrorCount += 1;
                            //            veteransWithErrors.Add("Filename: " + uploadedFile.GetName());
                            //            Logger.LogException(ex,
                            //                            $"JST uploaded had errors being processed and was not saved.",
                            //                            "",
                            //                            3,
                            //                            _MenuID,
                            //                            Int32.Parse(Session["UserID"].ToString()),
                            //                            "Upload CPL Docs Button", null);

                            //        }
                            //    }

                            //}
                            //else
                            //{
                            //    JstErrorCount += 1;
                            //    veteransWithErrors.Add("Filename: " + uploadedFile.GetName());
                            //    Logger.LogException(null,
                            //                            $"The file {uploadedFile.FileName} caused the following error {pdf.ErrorMessage}.",
                            //                            null,
                            //                            3,
                            //                            _MenuID,
                            //                            Int32.Parse(Session["UserID"].ToString()),
                            //                            "Upload into document section of student profile",
                            //                            null);
                            //}

                        }
                    }


                    string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                    rnStudentIntake.Text = "";
                    rgStudents.Rebind();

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

                    if (JstSetToNACount > 0)
                    {
                        if (JstSetToNACount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong>The JST file had duplicate credit recommendations.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithSetToNA)}";
                            rnStudentIntake.Text += $" <br/>One or more credit recommendations were set to NA (not applicable) to prevent duplicates for the veteran.";
                            rnStudentIntake.Text += $" <br/>Please review their Student Information page and manually adjust credit recommendations if needed.";
                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/>  <strong> {JstSetToNACount.ToString()} JST files had duplicate credit recommendations.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithSetToNA)}";
                            rnStudentIntake.Text += $" <br/>One or more credit recommendations were set to NA (not applicable) to prevent duplicates for the veterans.";
                            rnStudentIntake.Text += $" <br/>Please review the Student Information pages and manually adjust credit recommendations if needed.";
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
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded and the JST was uploaded.</span></li>";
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
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded and the JST's were uploaded.</span></li>";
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
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST file could not be redacted because of formatting irregularities.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The student was created and the credit recommendations were uploaded and the JST was uploaded.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {unreadable.Count.ToString()} JST files could not be redacted because of formatting irregularities.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithUnreadablePDF)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The students were created and the credit recommendations were uploaded and the JST's were uploaded.</span></li>";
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
  
                    rgStudents.Rebind();
                    rnStudentIntake.Show();
                }
                loadingDiv.Style["display"] = "none";
                pnlUploadCPLDoc.Style["display"] = "none";
            //}
            //catch (Exception ex)
            //{

            //    Logger.LogException_Page(ex, "Completing uploading JST", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

            //    rnStudentIntake.Text = ex.Message;
            //    rnStudentIntake.Show();
            //}
        }


        private void LoadCreditRecommendations(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> cred, ref bool crSetToNA)
        {
            try
            {
                var credit_recommendation = "";
                var containsMilitaryRanks = false;


                foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in cred)
                {
                    if (c.CreditRecommendations != null)

                    {
                        foreach (var item in c.CreditRecommendations)
                        {
                            int id = 0;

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
                                    //int count = cmd.ExecuteNonQuery();
                                    var outParm = new SqlParameter("@Id", SqlDbType.Int);
                                    outParm.Direction = ParameterDirection.Output;
                                    cmd.Parameters.Add(outParm);
                                    cmd.ExecuteNonQuery();
                                    id = Convert.ToInt32(outParm.Value);
                                }
                            }
                            containsMilitaryRanks = Controllers.Criteria.ContainsMilitaryRanks(item.Subject);
                            //check if set to NA
                            if (crSetToNA == false)
                            {
                                if (id > 0)
                                {
                                    crSetToNA = CheckVeteranCreditRecommendationsSetToNA(id);
                                }
                            }
                        }
                        if (containsMilitaryRanks)
                        {
                            Controllers.Criteria.UpdateCPLDoc(_VeteranID, false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Loading Credit Recommendations", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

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
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE VeteranId = @VeteranID AND AceID = @AceID AND CreditRecommendation = @CreditRecommendation  AND MilitaryCourseNumber = @CourseNumber  AND Level = @Level) THEN 1 ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@VeteranID", veteranID);
                    cmd.Parameters.AddWithValue("@AceID", aceID);
                    cmd.Parameters.AddWithValue("@CreditRecommendation", creditRecommendation);
                    cmd.Parameters.AddWithValue("@CourseNumber", courseNumber);
                    cmd.Parameters.AddWithValue("@Level", level);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }


            }
            return result;
        }

        //checks if CR was set to NA which means it was a duplicate that was already articulated
        public static bool CheckVeteranCreditRecommendationsSetToNA(int ID)
        {
            bool result = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CAST(CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE Id = @ID AND DNA = 1) THEN 1 ELSE 0 END as bit) AS Result;";
                    cmd.Parameters.AddWithValue("@ID", ID);
                    result = (bool)cmd.ExecuteScalar();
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
            try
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
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Adding Veteran Doc", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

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
            try
            {
                int id = 0;
                DateTime dtBirthDate;
                if (veteran.BirthDate != null)
                {
                    dtBirthDate = (DateTime)veteran.BirthDate;
                }
                else
                {
                    dtBirthDate = new DateTime(2021, 1, 1);   //DEFAULT DATE! 
                }
                


                // 855 - 6/11/2025 This portion may need to go as uploading JSTs will now always make a new student when on student intake page
                //if (veteran.BirthDate != null)
                //{
                //    dtBirthDate = (DateTime)veteran.BirthDate;
                //    id = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));

                //}
                //else
                //{
                //    id = CheckVeteranExists(veteran.FirstName, veteran.LastName, Convert.ToInt32(Session["CollegeID"]));
                //}

                var lookup = new Common.models.GenericLookup();
                var serviceID = lookup.GetServiceID(veteran.Branch);

                if (id > 0)
                {
                    _VeteranID = id;
                    sqlVeteran.UpdateParameters["id"].DefaultValue = _VeteranID.ToString();
                    sqlVeteran.UpdateParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                    sqlVeteran.UpdateParameters["IsValidPDFFormat"].DefaultValue = jstLooksGood.ToString();
                    sqlVeteran.UpdateParameters["CPLDoc"].DefaultValue = jstLooksGood ? "1" : "0";
                    sqlVeteran.Update();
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
                    //_VeteranID = GetVeteranId(veteran.LastName, veteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));

                }
            }
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Adding Veteran", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

            }
        }

        protected void sqlVeteran_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.Exception == null && e.AffectedRows > 0)
            {
                _VeteranID = Convert.ToInt32(e.Command.Parameters["@veteranID"].Value);
                UpdateVeteranCPLType(_VeteranID, "1");
                UpdateVeteranLearningMode(_VeteranID, "1");
            }
        }

        private void UpdateVeteranCPLType(int veteranID, string cplType)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranCPLType", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", veteranID);
                        cmd.Parameters.AddWithValue("@CPLType", cplType);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Update Veteran CPL Type", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

            }
        }

        private void UpdateVeteranLearningMode(int veteranID, string learningMode)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranLearningMode", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", veteranID);
                        cmd.Parameters.AddWithValue("@LearningMode", learningMode);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Update Veteran Learning Mode", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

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
            try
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
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Update Veteran Ace Course", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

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
                DropDownList ddlCY = filteringItem.FindControl("RadComboBoxCatalogYear") as DropDownList;
                if (ddlCY != null)
                {
                    ddlCY.SelectedValue = hfCatalogYear.Value;
                }
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                // default not make a student selectable (only selectable when student has JST)
                dataItem.SelectableMode = GridItemSelectableMode.None;
                if (((DataRowView)e.Item.DataItem)["JSTUpload"].ToString() == "True")
                {
                    dataItem.SelectableMode = GridItemSelectableMode.ServerAndClientSide;
                }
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

                if (((DataRowView)e.Item.DataItem)["CPLDocsStatus"].ToString() == "1")  // Verified
                {
                    linkIconCPLDoc.Style.Add("color", "green");
                    linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "CPL documents successfully verified");
                }
                if (((DataRowView)e.Item.DataItem)["CPLDocsStatus"].ToString() == "2")  // Needs review
                {
                    linkIconCPLDoc.Style.Add("color", "orange");
                    linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                }
                if (((DataRowView)e.Item.DataItem)["CPLDocsStatus"].ToString() == "3")  // Modified JST
                {
                    RemoveCssClass(linkIconCPLDoc, "fa-check-circle");
                    linkIconCPLDoc.Style.Add("color", "orange");
                    linkIconCPLDoc.Attributes.Add("class", "fa-solid fa-triangle-exclamation fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                }
                if (((DataRowView)e.Item.DataItem)["CPLDocsStatus"].ToString() == "4")  // Incomplete
                {
                    linkIconCPLDoc.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                    linkIconCPLDoc.Attributes.Add("title", "CPL documents not verified");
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

            if (e.Item is GridFooterItem)
            {
                GridFooterItem footerItem = (GridFooterItem)e.Item;
                Control footerControl = footerItem["AppliedCredits"];
                if (footerControl != null)
                {
                    ((Telerik.Web.UI.GridTableCell)footerControl).ToolTip = "Public uploads without a student ID aren't included in the total.";
                }
            }
        }

        private void ClearAllFilters()
        {
            Session["SelectedCreditRecommendation"] = string.Empty;
            Session["SelectedExhibit"] = string.Empty;
            Session["SelectedProgramGoal"] = string.Empty;
            Session["SelectedTransferDestination"] = string.Empty;
            Session["FilterByCollegeMCCR"] = string.Empty;
            Session["FilterByCollegeCPLExhibits"] = string.Empty;
            Session["FilterCPLTypeIDCPLExhibits"] = string.Empty;
            Session["FilterCPLCollaborativeIDCPLExhibits"] = string.Empty;
            Session["PotentialStudent"] = 0;
            Session["CPLSearchUpload"] = 0;
            _Uploaded.Value = "";
            _EdPlan.Value = "";
            _Analysis.Value = "";
            _Counselor.Value = "";
            _Student.Value = "";
            _Transcribed.Value = "";
            _CPLDocsStatus.Value = String.Empty;
            foreach (GridFilteringItem filterItem in rgStudents.MasterTableView.GetItems(GridItemType.FilteringItem))
            {
                var publicUploadedToggle = (Telerik.Web.UI.RadSwitch)filterItem.FindControl("rsPublicUpload");
                if (publicUploadedToggle != null)
                {
                    publicUploadedToggle.Checked = false;
                    ViewState["rsPublicUpload"] = publicUploadedToggle.Checked;
                }

                // LearningMode RadComboBox
                var learningModeComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxLearningMode");
                if (learningModeComboBox != null)
                {
                    learningModeComboBox.SelectedValue = String.Empty;
                    ViewState["rdLearningMode"] = String.Empty;
                }
                
                // CPLType RadComboBox
                var cplTypeComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxCPLType");
                if (cplTypeComboBox != null)
                {
                    cplTypeComboBox.SelectedValue = String.Empty;
                    ViewState["rdCPLType"] = String.Empty;
                }

                // CatalogYear RadComboBox
                var catalogYearComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxCatalogYear");
                if (catalogYearComboBox != null)
                {
                    catalogYearComboBox.SelectedValue = String.Empty;
                    ViewState["rdCatalogYear"] = String.Empty;
                }
                
                // Uploaded RadComboBox
                var uploadedComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbUploaded");
                if (uploadedComboBox != null)
                {
                    uploadedComboBox.SelectedValue = String.Empty;
                    ViewState["rsUploaded"] = String.Empty;
                }

                // Ed Plan RadComboBox
                var edPlanComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbEdPlan");
                if (edPlanComboBox != null)
                {
                    edPlanComboBox.SelectedValue = String.Empty;
                    ViewState["rsEdPlan"] = String.Empty;
                }

                // Analysis RadComboBox
                var analysisComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbAnalysis");
                if (analysisComboBox != null)
                {
                    analysisComboBox.SelectedValue = String.Empty;
                    ViewState["rsAnalysis"] = String.Empty;
                }

                // Counselor RadComboBox
                var counselorComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbCounselor");
                if (counselorComboBox != null)
                {
                    counselorComboBox.SelectedValue = String.Empty;
                    ViewState["rsCounselor"] = String.Empty;
                }

                // Counselor RadComboBox
                var studentComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbStudent");
                if (studentComboBox != null)
                {
                    studentComboBox.SelectedValue = String.Empty;
                    ViewState["rsStudent"] = String.Empty;
                }

                // Transcribed RadComboBox
                var transcribedComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbTranscribed");
                if (transcribedComboBox != null)
                {
                    transcribedComboBox.SelectedValue = String.Empty;
                    ViewState["rsTranscribed"] = String.Empty;
                }
            }
            hfCPLType.Value = "";
            hfLearningMode.Value = "";
            hfCatalogYear.Value = "";
            rgStudents.MasterTableView.SortExpressions.Clear();
            rgStudents.Rebind();
            //rgCreditRecs.SelectedIndexes.Clear();
            //rgTransferDestinations.SelectedIndexes.Clear();
            //rgProgramGoals.SelectedIndexes.Clear();
            //rgExhibits.SelectedIndexes.Clear();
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
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT TOP 1 id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) THEN (SELECT TOP 1 id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID) ELSE 0 END AS Result;";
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
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT TOP 1 id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) THEN (SELECT TOP 1 id FROM Veteran WHERE FirstName = @FirstName AND LastName = @LastName AND CollegeID = @CollegeID AND StudentID = @StudentID) ELSE 0 END AS Result;";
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
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranACECourse WHERE VeteranId = @Veteran_id AND ExhibitID = @Exhibit_id) THEN 1 ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@Veteran_id", veteran_id);
                    cmd.Parameters.AddWithValue("@Exhibit_id", exhibit_id);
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
            rgStudents.Rebind();

        }

        protected void rbUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "block";
            pnlUploadCPLDoc.Style["display"] = "none";
            //rbCloseUpload.Visible = true;
            ucUploadStudents.ShowPanel = true;
            //string script = "function f(){$find(\"" + rw_customConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        protected void rbCloseUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Style["display"] = "none";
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
            ViewState["rdCPLType"] = selectedValue;
            rgStudents.Rebind();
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
            ViewState["rdLearningMode"] = selectedValue;
            rgStudents.Rebind();
        }

        protected void ddlCatalogYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadComboBox ddl = (RadComboBox)sender;
            string selectedValue = ddl.SelectedValue;

            if (selectedValue == "All") // If "All" is selected
            {
                hfCatalogYear.Value = string.Empty;
            }
            else
            {
                hfCatalogYear.Value = selectedValue;
            }
            ViewState["rdCatalogYear"] = selectedValue;
            rgStudents.Rebind();
        }
        protected void rsChange_CheckedChanged(object sender, EventArgs e)
        {

            // If the event comes from the RadComboBox
            RadComboBox combo = sender as RadComboBox;
            if (combo != null)
            {
                string comboId = combo.ID;
                string selectedValue = combo.SelectedValue;
                Boolean? isOn = null;
                if (selectedValue == "true")
                    isOn = true;
                else if (selectedValue == "false")
                    isOn = false;

                switch (comboId)
                {
                    case "rcbUploaded":
                        _CPLDocsStatus.Value = selectedValue;
                        ViewState["rsUploaded"] = selectedValue;
                        break;
                    case "rcbEdPlan":
                        _EdPlan.Value = selectedValue;
                        ViewState["rsEdPlan"] = isOn;
                        break;
                    case "rcbAnalysis":
                        _Analysis.Value = selectedValue;
                        ViewState["rsAnalysis"] = isOn;
                        break;
                    case "rcbCounselor":
                        _Counselor.Value = selectedValue;
                        ViewState["rsCounselor"] = isOn;
                        break;
                    case "rcbStudent":
                        _Student.Value = selectedValue;
                        ViewState["rsStudent"] = isOn;
                        break;
                    case "rcbTranscribed":
                        _Transcribed.Value = selectedValue;
                        ViewState["rsTranscribed"] = isOn;
                        break;
                    default:
                        break;
                }
            }

            rgStudents.Rebind();
        }

        private void UpdateStudentStatus(string college_id, string user_id, string nroStatus, string swStatus, string veteran_id)
        {
            try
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
            catch (Exception ex)
            {

                Logger.LogException_Page(ex, "Updating Student Status", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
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

                // LearningMode RadComboBox
                var learningModeComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxLearningMode");
                if (learningModeComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rdLearningMode"] != null)
                    {
                        learningModeComboBox.SelectedValue = ViewState["rdLearningMode"].ToString();
                    }
                }               

                // CPLType RadComboBox
                var cplTypeComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxCPLType");
                if (cplTypeComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rdCPLType"] != null)
                    {
                        cplTypeComboBox.SelectedValue = ViewState["rdCPLType"].ToString();
                    }
                }

                // CatalogYear RadComboBox
                var catalogYearComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("RadComboBoxCatalogYear");
                if (catalogYearComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rdCatalogYear"] != null)
                    {
                        catalogYearComboBox.SelectedValue = ViewState["rdCatalogYear"].ToString();
                    }
                }
                
                // Uploaded CPL Doc RadComboBox
                var uploadedCPLDocComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbUploaded");
                if (uploadedCPLDocComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsUploaded"] != null)
                    {
                        uploadedCPLDocComboBox.SelectedValue = ViewState["rsUploaded"].ToString().ToLower();
                    }
                }

                // Ed Plan RadComboBox
                var edPlanComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbEdPlan");
                if (edPlanComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsEdPlan"] != null)
                    {
                        edPlanComboBox.SelectedValue = ViewState["rsEdPlan"].ToString().ToLower();
                    }
                }

                // Analysis RadComboBox
                var analysisComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbAnalysis");
                if (analysisComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsAnalysis"] != null)
                    {
                        analysisComboBox.SelectedValue = ViewState["rsAnalysis"].ToString().ToLower();
                    }
                }

                // Counselor RadComboBox
                var counselorComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbCounselor");
                if (counselorComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsCounselor"] != null)
                    {
                        counselorComboBox.SelectedValue = ViewState["rsCounselor"].ToString().ToLower();
                    }
                }

                // Student RadComboBox
                var studentComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbStudent");
                if (studentComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsStudent"] != null)
                    {
                        studentComboBox.SelectedValue = ViewState["rsStudent"].ToString().ToLower();
                    }
                }

                // Transcribed RadComboBox
                var transcribedComboBox = (Telerik.Web.UI.RadComboBox)filterItem.FindControl("rcbTranscribed");
                if (transcribedComboBox != null)
                {
                    // Restore the RadSwitch state from ViewState
                    if (ViewState["rsTranscribed"] != null)
                    {
                        transcribedComboBox.SelectedValue = ViewState["rsTranscribed"].ToString().ToLower();
                    }
                }
            }

            // #1757 - get the query info for the totals and store it in hidden field; it will be used on the client side to get the totals and update the footer via ajax
            var queryInfo = GetStudentListQueryInfo(StudentListResultsetType.Totals);
            // we can't serialize the sql parameters, so we can remove them; they are stored in the serialized sql parameter array
            queryInfo.Parameters = null;
            var queryInfoJson = JsonConvert.SerializeObject(queryInfo);
            hfStudentListTotalsQueryInfo.Value = queryInfoJson;

            if (!queryInfo.CancelCustomPaging)
            {
                // clear footer values
                GridFooterItem footerItem = rgStudents.MasterTableView.GetItems(GridItemType.Footer)[0] as GridFooterItem;
                if (footerItem != null)
                {
                    footerItem["EligibleCredits"].Text = "Loading";
                    footerItem["CreditsInReview"].Text = "Loading";
                    footerItem["AppliedCredits"].Text = "Loading";
                    footerItem["TranscribedCredits"].Text = "Loading";
                }
            }

            // Hides Highest Potential Credits and Articulating Colleges for Credit Colleges
            try
            {
                int collegeId = Convert.ToInt32(Session["CollegeID"]);
                string creditCollegeType = null;

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string sql = "SELECT CreditCollegeType FROM LookupColleges WHERE CollegeID = @CollegeID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@CollegeID", collegeId);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    creditCollegeType = result != null ? result.ToString() : null;
                }

                bool isNonCredit = creditCollegeType != null &&
                                   creditCollegeType.Equals("Non-Credit", StringComparison.OrdinalIgnoreCase);

                var grid = rgStudents.MasterTableView;

                // Show these columns only for NON-CREDIT colleges
                var highPotCol = grid.GetColumn("HighestPotentialCredits");
                if (highPotCol != null)
                    highPotCol.Visible = isNonCredit;

                var collegeCountCol = grid.GetColumn("CollegeCount");
                if (collegeCountCol != null)
                    collegeCountCol.Visible = isNonCredit;

                // Show these columns only for CREDIT colleges
                string[] creditOnlyColumns = new[]
                {
                    "EligibleCredits",
                    "CreditsInReview",
                    "AppliedCredits",
                    "TranscribedCredits"
                };

                foreach (var colName in creditOnlyColumns)
                {
                    var col = grid.GetColumn(colName);
                    if (col != null)
                        col.Visible = !isNonCredit;
                }
            }
            catch (Exception ex)
            {
                // Optional: log the error or fallback to default visibility
                // e.g., Logger.Log(ex); or EventLog.WriteEntry(...);
            }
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
            Session["SelectedCreditRecommendation"] = string.Empty;
            Session["SelectedExhibit"] = string.Empty;
            Session["SelectedProgramGoal"] = string.Empty;
            Session["SelectedTransferDestination"] = string.Empty;
            Session["FilterByCollegeMCCR"] = string.Empty;
            Session["FilterByCollegeCPLExhibits"] = string.Empty;
            Session["FilterCPLTypeIDCPLExhibits"] = string.Empty;
            Session["FilterCPLCollaborativeIDCPLExhibits"] = string.Empty;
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

        // #1457 - student list optimization - implementing NeedDataSource is required to use custom paging in order to only return the current page's records
        protected void rgStudents_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            GetStudentListDetails();
        }

        // #1757 - this method is used to get the students displayed in the eligible credits table
        private void GetStudentListDetails()
        {
            var queryInfo = GetStudentListQueryInfo(StudentListResultsetType.Details);

            var studentListDetails = Database.ExecuteStoredProcedure("GetStudentList", queryInfo.Parameters);

            // retrieve the TotalRowCount parameter from the parameters collection
            var totalRowCountParam = queryInfo.Parameters.FirstOrDefault(p => p.ParameterName == "TotalRowCount");

            // Retrieve total row count for Telerik paging
            if (!queryInfo.CancelCustomPaging)
            {
                rgStudents.VirtualItemCount = (int)totalRowCountParam.Value;
            }

            // if there is no sort in the UI, radgrid may still have a sort expression listed.  Clear sort expressions so default sort expression in SP will apply.
            if (queryInfo.DeleteRadGridSort)
            {
                if (rgStudents.MasterTableView.SortExpressions.Count > 0)
                {
                    rgStudents.MasterTableView.SortExpressions.Clear();
                }
            }

            if (queryInfo.CancelCustomPaging)
            {
                rgStudents.AllowCustomPaging = false;
            }
            else
            {
                rgStudents.AllowCustomPaging = true;
                // clear filter expression to prevent telerik from managing the filtering
                rgStudents.MasterTableView.FilterExpression = "";
            }

            // Bind grid data
            rgStudents.DataSource = studentListDetails;
        }

        // #1757 - This web method is called async using ajax from the client side after the page is loaded to get the totals in the footer of the eligible credits table.
        // The parameter queryInfoJson is a JSON string that represents a StudentListQueryInfo object, which is stored in a hidden field when the page is rendered.
        // The method needs to be public and static to work as a web method. Because it's static, it cannot reference any instance members, which is why we need to retrieve the sql parameters when the page is available and store them in a hidden field.
        [WebMethod]
        public static StudentListTotals GetStudentListTotals(string queryInfoJson)
        {
            // deserialize the JSON string into a StudentListQueryInfo object
            var queryInfo = JsonConvert.DeserializeObject<StudentListQueryInfo>(queryInfoJson);

            var parameters = new SqlParameter[queryInfo.SerializableParameters.Length];
            for (int i = 0; i < queryInfo.SerializableParameters.Length; i++)
            {
                var serializableParameter = queryInfo.SerializableParameters[i];
                parameters[i] = new SqlParameter(serializableParameter.ParameterName, serializableParameter.Value);
            }

            var studentListTotalsResults = Database.ExecuteStoredProcedure("GetStudentList", parameters);

            if (!queryInfo.CancelCustomPaging)
            {
                double totalEligibleCredits = 0;
                double totalCreditsInReview = 0;
                double TotalAppliedCredits = 0;
                double totalTranscribedCredits = 0;

                if (studentListTotalsResults.Rows.Count > 0)
                {
                    var totalsRow = studentListTotalsResults.Rows[0];
                    totalEligibleCredits = DbNullToDouble(totalsRow["TotalEligibleCredits"]);
                    totalCreditsInReview = DbNullToDouble(totalsRow["TotalCreditsInReview"]);
                    TotalAppliedCredits = DbNullToDouble(totalsRow["TotalAppliedCredits"]);
                    totalTranscribedCredits = DbNullToDouble(totalsRow["TotalTranscribedCredits"]);
                }

                var studentListTotals = new StudentListTotals
                {
                    EligibleCredits = totalEligibleCredits.ToString("N1"),
                    CreditsInReview = totalCreditsInReview.ToString("N1"),
                    AppliedCredits = TotalAppliedCredits.ToString("N1"),
                    TranscribedCredits = totalTranscribedCredits.ToString("N1")
                };

                return studentListTotals;
            }

            return null;
        }

        // #1757 - this method is called to get the query parameters and related information; used by both the student list details and totals
        private StudentListQueryInfo GetStudentListQueryInfo(StudentListResultsetType resultsetType)
        {
            var queryInfo = new StudentListQueryInfo();

            var filterAndSortBuilder = (RadGridFilterAndSortSqlBuilder)ViewState["FilterAndSortBuilder"];
            var outputFilter = filterAndSortBuilder.BuildFilter();
            queryInfo.DeleteRadGridSort = true;
            // get the sort expressions as a sql statement
            filterAndSortBuilder.ClearSorts();
            foreach (GridSortExpression sortExpression in rgStudents.MasterTableView.SortExpressions)
            {
                var sort = new RadGridFilterAndSortSqlBuilder.RadGridSort()
                {
                    ColumnName = sortExpression.FieldName,
                    SortDirection = sortExpression.SortOrderAsString()
                };
                // if the sort direction is empty, it means the column should not be sorted on, so don't add it to the sort builder.
                if (!string.IsNullOrEmpty(sort.SortDirection))
                {
                    sort.ColumnPrefix = GetFilterSortColumnPrefix(sort.ColumnName);
                    filterAndSortBuilder.AddSort(sort);
                    queryInfo.DeleteRadGridSort = false;
                }
            }

            string sqlSort = filterAndSortBuilder.BuildSort();

            // for calculated columns returned by fn_GetEligibleCredits, if the user wants to filter or sort on these, we need to return the entire resultset.
            // this is done by cancelling the custom paging, returning the entire resultset, and allowing Telerik to manage the sorting and paging.
            queryInfo.CancelCustomPaging = false;
            if (filterAndSortBuilder.FilterContainsExcludedColumn() || filterAndSortBuilder.SortContainsExcludedColumn())
            {
                queryInfo.CancelCustomPaging = true;
            }

            int pageNumber;
            int pageSize;
            if (queryInfo.CancelCustomPaging)
            {
                pageNumber = 1;
                pageSize = 1000000;
                sqlSort = null;
            }
            else
            {
                pageNumber = rgStudents.CurrentPageIndex + 1;
                pageSize = rgStudents.PageSize;
            }

            SqlParameter totalRowCountParam = new SqlParameter("TotalRowCount", SqlDbType.Int)
            {
                Direction = ParameterDirection.InputOutput,
                Value = 0
            };

            // configure the parameters to be passed into the stored procedure
            var parameters = new SqlParameter[]
            {
                new SqlParameter("CollegeID", (int)Session["CollegeID"]),
                new SqlParameter("PageNumber", pageNumber),
                new SqlParameter("PageSize", pageSize),
                totalRowCountParam,
                new SqlParameter("SortExpression", sqlSort),
                new SqlParameter("FilterSql", outputFilter?.FilterSql),
                new SqlParameter("FilterParameterDefinitions", outputFilter?.ParameterDefinitions),
                new SqlParameter("FilterParameterValues", outputFilter?.ParameterValues),
                new SqlParameter("_PotentialStudent", GetBitParameterValue(Session["PotentialStudent"]?.ToString())),
                new SqlParameter("_CreditRecommendation", GetVarcharParameterValue(Session["SelectedCreditRecommendation"]?.ToString())),
                new SqlParameter("_CPLType", GetVarcharParameterValue(hfCPLType.Value)),
                new SqlParameter("_LearningMode", GetVarcharParameterValue(hfLearningMode.Value)),
                new SqlParameter("_CatalogYear", GetVarcharParameterValue(hfCatalogYear.Value)),
                new SqlParameter("_Uploaded", GetBitParameterValue(_Uploaded.Value)),
                new SqlParameter("_EdPlan", GetBitParameterValue(_EdPlan.Value)),
                new SqlParameter("_Analysis", GetBitParameterValue(_Analysis.Value)),
                new SqlParameter("_Counselor", GetBitParameterValue(_Counselor.Value)),
                new SqlParameter("_Student", GetBitParameterValue(_Student.Value)),
                new SqlParameter("_Transcribed", GetBitParameterValue(_Transcribed.Value)),
                new SqlParameter("_TransferDestination", GetVarcharParameterValue(Session["SelectedTransferDestination"]?.ToString())),
                new SqlParameter("_ProgramGoal", GetVarcharParameterValue(Session["SelectedProgramGoal"]?.ToString())),
                new SqlParameter("_Exhibit", GetVarcharParameterValue(Session["SelectedExhibit"]?.ToString())),
                new SqlParameter("GetTotals", resultsetType == StudentListResultsetType.Totals ? true : false),
                new SqlParameter("_CPLDocsStatus", GetVarcharParameterValue(_CPLDocsStatus.Value)),
            };

            queryInfo.Parameters = parameters;

            // convert parameters into serializable parameters
            queryInfo.SerializableParameters = new SerializableParameter[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                var parameter = parameters[i];
                queryInfo.SerializableParameters[i] = new SerializableParameter
                {
                    ParameterName = parameter.ParameterName,
                    Value = parameter.Value
                };
            }

            return queryInfo;
        }

        private string GetVarcharParameterValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            return value;
        }

        private bool? GetBitParameterValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            if (bool.TryParse(value, out var parsedValue))
            {
                if (parsedValue)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (value == "1")
            {
                return true;
            }
            else if (value == "0")
            {
                return null;
            }
            else
            {
                throw new InvalidOperationException("The value " + value + " does not contain a boolean value");
            }
        }

        private static double DbNullToDouble(object value)
        {
            if (value == DBNull.Value)
            {
                return 0;
            }
            return (double)(value);
        }

        private string GetFilterSortColumnPrefix(string columnName)
        {
            var columnPrefix = "v";
            var kColumnNames = new string[] { "DocUpload", "EdPlan", "Analysis", "Counselor", "Student", "Transcribed", "CreatedOn" };
            if (kColumnNames.Contains(columnName))
            {
                columnPrefix = "k";
            }
            return columnPrefix;
        }

        protected void rgStudents_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {
            var batchEditingCommands = (List<GridBatchEditingCommand>)e.Commands;

            // Update CatalogYear value
            foreach (GridBatchEditingCommand batchCommand in batchEditingCommands)
            {
                Hashtable editCommandValues = batchCommand.NewValues;
                UpdateStudentStatus(Session["CollegeID"].ToString(), Session["UserID"].ToString(), "9", editCommandValues["ID"].ToString(), editCommandValues["id"].ToString());
            }
        }

        protected void ddlArticulationOptions_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the reference to the RadDropDownList
            var ddl = (RadDropDownList)sender;
            // Get the GridDataItem (row) that contains the RadDropDownList
            var dataItem = (GridDataItem)ddl.NamingContainer;
            // Get the value of the CreditRecommendation data field
            var creditRecommendation = dataItem["CreditRecommendation"].Text;
            Session["SelectedCourse"] = "";
            Session["SelectedCourseText"] = "";
            Session["SelectedCriteria"] = creditRecommendation;
            Session["SelectedCriteriaText"] = creditRecommendation;
            // handle selected action
            switch (ddl.SelectedValue)
            {
                case "Course":
                    // Logic for "Articulate as Course"
                    string script = "function f(){$find(\"" + createCourseCreditRecommendationArticulation.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    break;
                case "Area":
                    // Logic for "Articulate as Area"
                    string areascript = "function f(){$find(\"" + createAreaCreditRecommendationArticulation.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", areascript, true);
                    break;
                default:
                    // Default logic or do nothing
                    break;
            }
        }

        public void RebindStudentList()
        {
            rgStudents.Rebind();
        }


        protected void btnHiddenPostback_Click(object sender, EventArgs e)
        {
            RebindStudentList();
        }

    }
}