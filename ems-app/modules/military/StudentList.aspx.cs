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

namespace ems_app.modules.military
{
    public partial class StudentList : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        int _VeteranID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
			if (!IsPostBack)
            {
                Session["PotentialStudent"] = 0;
                Session["CPLSearchUpload"] = 0;
                //Session["_CreditRecommendation"] = string.Empty;
            } 
        }

        protected void rgStudents_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.CommandName == "btnEditStudent")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                Session["EditStudent"] = "True";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", string.Format("window.open('../military/Student.aspx?VeteranID={0}')", itemDetail["id"].Text), true);
            }
            if (e.CommandName == "ViewMilitarCredits")
            {
                GridDataItem itemDetail = (GridDataItem)e.Item;
                Session["VeteranID"] = itemDetail["id"].Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/MilitaryCredits.aspx')", true);
            }
            /* if (e.CommandName == "NewStudent")
            {
                Session["EditStudent"] = "False";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/Student.aspx')", true);
            }
            */
            if (e.CommandName == "Refresh")
            {
                rgStudents.Rebind();
               // rgCreditRecommendations.Rebind();
            } 
        }

        protected void btnCompleteUpload_Click(object sender, EventArgs e)
        {
            int JstUploadCount = 0;
            int JstProcessCount = 0;
            int JstErrorCount = 0;
            bool jstLooksGood = false;
            bool exist = false;
            string msg = "";
            List<string> images = new List<string>(); // 2022-11-28
            List<string> errors = new List<string>(); // 2022-11-28
			List<string> veteransWithImages = new List<string>();
            List<string> veteransWithErrors = new List<string>();
            List<string> veteransSuccessful = new List<string>();

            TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();
			List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = new List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> ();																															 
            try
            {
                if (AsyncUpload1.UploadedFiles.Count > 0)
                {
                    bool validPdfFormat = false;

                    foreach (UploadedFile uploadedFile in AsyncUpload1.UploadedFiles)
                    {
                        using (Stream streamJST = uploadedFile.InputStream)
                        {
                            // First check for an image. If it's an image, we can't redact it so we need to ask what the user wants to do.
                            // The challenge is that the user may upload a mix of images and pdfs, so we need to decide how to handle these.
                            validPdfFormat = pdf.IsValidPDFFormat(streamJST);

                            //if (!validPdfFormat)
                            //{
                            //    images.Add(uploadedFile.GetName()); // 2022-11-28
                            //}
                            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                try
                                {
                                    jstLooksGood = false;

                                    ImportProcess pdfreader = new ImportProcess(GlobalUtil.ReadSetting("AzureCVEndpoint"), GlobalUtil.ReadSetting("AzureCVSubscriptionKey"));
                                    ems_app.Utility.AsyncHelper.RunSync(() => pdfreader.Import(streamJST));
                                    //List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = pdfreader.SummaryCourseList;

                                    // save records, parse images but collect names of veterans with image JST's
                                    if (!validPdfFormat)
                                    {
                                        images.Add(uploadedFile.GetName()); // 2022-11-28
                                        veteransWithImages.Add(pdfreader.CurrentVeteran.LastName + ", " + pdfreader.CurrentVeteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                    }
                                    if (string.IsNullOrEmpty(pdfreader.ErrorMessage))
										{
											crs = pdfreader.SummaryCourseList;
											AddVeteran(pdfreader);
											LoadACECourses(crs);
											LoadCreditRecommendations(crs);
											jstLooksGood = true;
											JstProcessCount += 1;
                                            veteransSuccessful.Add(pdfreader.CurrentVeteran.LastName + ", " + pdfreader.CurrentVeteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
                                            //veteransSuccessful.Add(pdfreader.CurrentVeteran.LastName + ", " + pdfreader.CurrentVeteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - " + crs.Sum(x => x.CreditRecommendations.Count).ToString() + " Uploaded Credit Recs");
                                        }
                                        else
                                        {
                                            JstErrorCount += 1;
                                            //errors.Add(uploadedFile.GetName()); // 2022-11-28
                                            //    DisplayMessage(false, string.Format("Oops! It looks as though the JST you are attempting to upload has no summary page. Please upload the summary page or manually load the exhibit IDs within the student record!", Jstcount.ToString()));
                                            //}
                                            veteransWithErrors.Add(pdfreader.CurrentVeteran.LastName + ", " + pdfreader.CurrentVeteran.FirstName + " (Filename: " + uploadedFile.GetName() + $") - ERROR MESSAGE: " + pdfreader.ErrorMessage);
                                        }
                                    //}
                                   // else
                                   // {
                                   //     veteransWithImages.Add(pdfreader.CurrentVeteran.LastName + ", " + pdfreader.CurrentVeteran.FirstName + " (Filename: " + uploadedFile.GetName() + ")");
																						 
																																																																						 
										   
                                   //}
                                }
                                catch (Exception ex)
                                {
                                    JstErrorCount += 1;
                                    //2022-08-24 DISPLAY ERROR MESSAGE IF UPLOAD DID NOT WORK SUCCESSFULLY
                                    //DisplayMessage(false, string.Format("Oops! It looks as though the JST you are attempting to upload has no summary page. Please upload the summary page or manually load the exhibit IDs within the student record!", Jstcount.ToString()));
                                }
                            }
                        }
                        if (jstLooksGood)
                        {
                            using (Stream stream = uploadedFile.InputStream)
                            {
                                byte[] fileByes;
                                Stream outStream;
								// Load the credit recs into a string List<> once for faster lookups
                                // and to pass into TelerikPDF without needing a reference to our entities
                                List<string> creditRecommendations = new List<string>();
                                foreach ( ITPI.JSTranscriptPDFReader.Entities.SummaryCourse cr in crs)
                                {
                                    foreach (ITPI.JSTranscriptPDFReader.Entities.CourseCreditRecommendation rec in cr.CreditRecommendations)
                                    {
                                        creditRecommendations.Add(rec.Criteria);
                                    }
                                }
                                if (pdf.ProcessStreamAndSave(stream, creditRecommendations))
                                {
                                    outStream = pdf.OutputStream;
                                    fileByes = new byte[outStream.Length];
                                }
                                else
                                {
                                    outStream = stream;
                                    fileByes = new byte[stream.Length];
                                }
                                //byte[] fileByes = new byte[stream.Length];
                                /////////

                                outStream.Position = 0;
                                outStream.Read(fileByes, 0, fileByes.Length);
                                // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                //stream.Position = 0;
                                //stream.Read(fileByes, 0, fileByes.Length);
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field],IsValidPdfFormat)" +
                                                         " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @IsValidPdfFormat)", conn);
                                    conn.Open();
                                    cmd.Parameters.AddWithValue("@FileName", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                                    cmd.Parameters.AddWithValue("@FileDescription", uploadedFile.FileName.Replace(",", "_").Replace(";", "_"));
                                    cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                    cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                    //cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                    cmd.Parameters.AddWithValue("@VeteranID", _VeteranID);
                                    cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                    cmd.Parameters.AddWithValue("@IsValidPdfFormat", validPdfFormat);
                                    try
                                    {
                                        if (conn.State == ConnectionState.Open)
                                        {
                                            conn.Close();
                                        }
                                        conn.Open();
                                        if (Controllers.Veteran.CheckVeteranDocumentExists(_VeteranID, uploadedFile.FileName.Replace(",", "_").Replace(";", "_"), uploadedFile.FileName.Replace(",", "_").Replace(";", "_")) == 0)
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
                        }

                    }


                    string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                    rnStudentIntake.Text = "";
                    rgStudents.DataBind();

                    if (JstProcessCount > 0 )
                    {  
                        if (JstProcessCount == 1)
                        {
                            rnStudentIntake.Text = $" <strong> {JstProcessCount.ToString()} JST File was loaded successfully.</strong><br/>" +
                            $"{ string.Join(";<br/> ", veteransSuccessful)}";
                            //rnStudentIntake.Text += $" <br/> Please review the successfully uploaded JST file and manually add missing Ace Exhibits to the Eligible Credits table using the <strong>Manually Add Exhibit</strong> button.";

                        }
                        else
                        {
                            rnStudentIntake.Text = $" <strong> {JstProcessCount.ToString()} JST Files were loaded successfully.</strong><br/>" +
                            $"{ string.Join(";<br/> ", veteransSuccessful)}";
                            //rnStudentIntake.Text += $" <br/> Please review all successfully uploaded JST files and manually add missing Ace Exhibits to the Eligible Credits table using the <strong>Manually Add Exhibit</strong> button.";

                        }
                    }

                    if (JstErrorCount > 0)
                    {
                        if (JstErrorCount == 1)
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST File had an error and was not uploaded and a student profile was not created.</strong><br/> " +
                            $"{ string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/>There are two options for this student:";
                            rnStudentIntake.Text += $" <br/> 1.	Upload an another PDF version of the JST (see " + link + " to obtain a JST).";
                            rnStudentIntake.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the student; Click on the pencil icon to edit the student record; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary page.";

                        }
                        else
                        {
                            rnStudentIntake.Text += $"<br/><br/> <strong> {JstErrorCount.ToString()} JST Files had errors and were not uploaded and student profiles were not created.</strong><br/> " +
                            $"{ string.Join(";<br/> ", veteransWithErrors)}" + $"<br/>";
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
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: Imaged JSTs may display the student’s Social Security Number and Date of Birth.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts these data for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            rnStudentIntake.Text += $" <li>The file was uploaded and a caution icon " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " was added to Step 1 for the student.</li>";
                            rnStudentIntake.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                        }
                        else
                        {
                            rnStudentIntake.Text += $" <br/><br/><strong> {images.Count.ToString()} JST Files were image files rather than original PDF's.</strong><br/>" +
                            $"{string.Join(";<br/> ", veteransWithImages)}" + $"<br/>";
                            rnStudentIntake.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: Imaged JSTs may display the student’s Social Security Number and Date of Birth.</span></li>";
                            rnStudentIntake.Text += $" <li><span style='font-weight:bold; font-style:italic;'>NOTE: MAP redacts these data for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                            rnStudentIntake.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                            rnStudentIntake.Text += $" <li>The files were uploaded and caution icons " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " were added to Step 1 for the students.</li>";
                            rnStudentIntake.Text += $" <li>Please review JSTs and Student Information pages and manually add missing credit recommendations if needed.</li></ul>";
                            rnStudentIntake.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST's (" + link + ") and reupload the JST's. </strong>";
                        }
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
                    rgCreditRecommendations.Rebind();
                    rnStudentIntake.Show();
                }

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

                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                            SqlCommand cmd = new SqlCommand("INSERT INTO VeteranCreditRecommendations" +
                            "([VeteranId], [AceID],[TeamRevd],[CreditRecommendation],[MilitaryCourseNumber],[CourseVersion],[Level]) " +
                            "VALUES (@VeteranId, @AceID, @TeamRevd, @CreditRecommendation, @CourseNumber, @CourseVersion, @Level) ", conn);
                            // Added on 10/7/22 - to replace previous SqlCommand

                            conn.Open();

                                cmd.Parameters.AddWithValue("@VeteranId", _VeteranID);
                                cmd.Parameters.AddWithValue("@AceID", c.AceID);
                                cmd.Parameters.AddWithValue("@TeamRevd", GetTeamRevd(Convert.ToInt32(_VeteranID),c.AceID));
                                cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation);
                                cmd.Parameters.AddWithValue("@CourseNumber", c.CourseNumber);
                                cmd.Parameters.AddWithValue("@CourseVersion", c.CourseVersion);
                                cmd.Parameters.AddWithValue("@Level", item.Level);																				  
                            int count = cmd.ExecuteNonQuery();
                            }
                        }
                    }

                }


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

        private void AddVeteran(ImportProcess pdfreader)
        {
            int id = 0;
            DateTime dtBirthDate;

            dtBirthDate = new DateTime(2021, 1, 1);   //DEFAULT DATE! 

            if (pdfreader.CurrentVeteran.BirthDate != null) {
                dtBirthDate = (DateTime)pdfreader.CurrentVeteran.BirthDate;
                id = GetVeteranId(pdfreader.CurrentVeteran.LastName, pdfreader.CurrentVeteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));

            }
            //INSERT INTO [dbo].[Veteran] (CampaignID,[FirstName],[LastName],[BirthDate],[Rank],[CollegeID]) VALUES(@CampaignID,@StudentID,@FirstName,@LastName,@BirthDate,@Rank,@CollegeID

            if (id > 0)
            {
               _VeteranID = id;
                sqlVeteran2.UpdateParameters["id"].DefaultValue = _VeteranID.ToString();
                sqlVeteran2.UpdateParameters["CampaignID"].DefaultValue = hfCampaignID.Value;

                sqlVeteran2.Update();
            }
            else
            {
                
                sqlVeteran.InsertParameters["CampaignID"].DefaultValue = hfCampaignID.Value;
                sqlVeteran.InsertParameters["FirstName"].DefaultValue = pdfreader.CurrentVeteran.FirstName;
                sqlVeteran.InsertParameters["LastName"].DefaultValue = pdfreader.CurrentVeteran.LastName;
                sqlVeteran.InsertParameters["Rank"].DefaultValue = pdfreader.CurrentVeteran.Rank;
                if (pdfreader.CurrentVeteran.BirthDate != null)
                {
                    sqlVeteran.InsertParameters["BirthDate"].DefaultValue = ((DateTime)pdfreader.CurrentVeteran.BirthDate).ToShortDateString();
                }
                else
                {
                    pdfreader.CurrentVeteran.BirthDate = new DateTime(2021, 01, 01);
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

                int result = sqlVeteran.Insert();
                _VeteranID = GetVeteranId(pdfreader.CurrentVeteran.LastName, pdfreader.CurrentVeteran.FirstName, dtBirthDate, Convert.ToInt32(Session["CollegeID"].ToString()));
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

        private int GetVeteranId(string lastName, string FirstName,  DateTime birthDate, int collegeID)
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
            DateTime teamrevd = System.DateTime.Now;
            string ids = "";
            //string sql = "SELECT AceID, TeamRevd = MAX(TeamRevd) " +
            //        "FROM AceExhibit acc " +
            //        "WHERE AceID not in ( select AceID from VeteranACECourse where VeteranId = @VeteranID ) " +
            //        "AND   AceID in ({0}) " +
            //        "GROUP BY AceID ";

            DataSet ds = new DataSet();
            //string aceFilter = "  (AE.AceID ='{0}' AND '{1}' BETWEEN ae.StartDate and ae.EndDate) ";
            string aceFilter = "  (AE.AceID ='{0}' AND AE.TeamRevd = (SELECT TeamRevd FROM DBO.fn_GetAceIDbyCourseDate('{0}', '{1}', '{2}')) ) ";
            string aceWhereClause = "";

            string sql = "SELECT AceID = IDs.value,  ae.StartDate, ae.EndDate, " +
                 " TeamRevd = CASE WHEN ae.TeamRevd IS NULL THEN AEMAX.TeamRevd ELSE ae.TeamRevd END, " +
                 " UsingMaxTeamRevd = CASE WHEN ae.TeamRevd IS NULL THEN 1 ELSE 0 END " +
                 " FROM   STRING_split('{0}', ',') IDs " + 
                 " LEFT JOIN AceExhibit AE ON IDs.value = AE.AceID AND ( {1} ) " +
                 " LEFT JOIN " +
                 "  (SELECT AceID, TeamRevd = MAX(TeamRevd) FROM AceExhibit GROUP BY AceID) AEMAX  ON IDs.value = AEMAx.AceID " +
                 " WHERE ae.TeamRevd IS NOT NULL and IDs.value not in (select AceID from VeteranACECourse where VeteranId = @VeteranID ) ";


            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in crs)
            {
                if (c.CourseDate != null || Convert.ToString(c.CourseDate) != "")
                {
                    ids += (ids.Length != 0 ? "," : "") + string.Format("{0}", c.AceID);
					aceWhereClause += aceWhereClause.Length > 0 ? " OR " : "";
                
					aceWhereClause += string.Format(aceFilter, c.AceID, c.CourseDate, c.CourseVersion);

                    UpdateAceIDbyCourseDate(c);

                    UpdateVeteranAceCourse(c.AceID, c.CourseDate, c.CourseNumber, c.CourseVersion, _VeteranID, Convert.ToInt32(Session["CollegeID"].ToString()));

                    //norco_db.AddVeteranACECourse(c.AceID, Convert.ToDateTime(GetAceIDbyCourseDate(c.AceID, c.CourseDate.ToString(), c.CourseVersion.ToString())), c.CourseNumber, c.CourseVersion, _VeteranID,
                    //Convert.ToInt32(Session["CollegeID"].ToString()));
                }
            }

            sql = string.Format(sql, ids, aceWhereClause);


            using (var adapter = new SqlDataAdapter(sql,
                ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                adapter.SelectCommand.Parameters.Add(new SqlParameter("@VeteranID", _VeteranID));
                adapter.Fill(ds);
            }

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    foreach (DataRow dr in ds.Tables[0].Rows)
            //    {
                  

            //        norco_db.AddVeteranACECourse(dr["AceID"].ToString(), Convert.ToDateTime(dr["TeamRevd"].ToString()), dr["CourseNumber"].ToString(), dr["CourseVersion"].ToString(),
            //                _VeteranID,
            //                Convert.ToInt32(Session["CollegeID"].ToString()));
            //    }
            //}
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
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                CheckBox chk = (CheckBox)dataItem["PotentialStudent"].Controls[0];
                LinkButton lk = (LinkButton)dataItem.FindControl("btnPublicUpload");
                if (lk != null)
                    lk.Visible = chk.Checked;

                HtmlControl divDocUpload = (HtmlControl)dataItem.FindControl("divDocUpload");
                if (divDocUpload != null)
                {
                    if (((DataRowView)e.Item.DataItem)["DocUpload"].ToString() == "True")
                    {
                        if (((DataRowView)e.Item.DataItem)["IsValidPDFFormat"].ToString() == "False")
                        {
                            divDocUpload.Style.Add("color", "yellow");
                            divDocUpload.Attributes.Add("class", "fa-solid fa-triangle-exclamation fa-2xl");
                            divDocUpload.Attributes.Add("title", "Image file uploaded");
                        }
                        else if (((DataRowView)e.Item.DataItem)["NeedsFurtherReview"].ToString() == "True")
                        {
                            divDocUpload.Style.Add("color", "orange");
                            divDocUpload.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                            divDocUpload.Attributes.Add("title", "Needs further review");
                        }
                        else
                        {
                            divDocUpload.Style.Add("color", "green");
                            divDocUpload.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                            divDocUpload.Attributes.Add("title", "File uploaded successfully");
                        }
                    }
                    else
                    {
                        divDocUpload.Attributes.Add("class", "fa fa-check-circle fa-2xl");
                        divDocUpload.Attributes.Add("title", "No file uploaded");
                    }
                }
                

                if (((DataRowView)e.Item.DataItem)["EdPlan"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divEdPlan");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["GlobalCR"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divGlobalCR");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Analysis"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divAnalysis");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Applied"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divApplied");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Counselor"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divCounselor");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Student"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divStudent");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
                if (((DataRowView)e.Item.DataItem)["Transcribed"].ToString() == "True")
                {
                    HtmlControl div = (HtmlControl)dataItem.FindControl("divTranscribed");

                    if (div != null)
                        div.Style.Add("color", "green");
                }
            }
        }

        protected void rsShowPotential_CheckedChanged(object sender, EventArgs e)
        {
            if (rsPotential.Checked == true)
            {
                Session["PotentialStudent"] = 1; // Set the @PotentialStudent parm to 1 - Get all students and potential students
                Session["CPLSearchUpload"] = 1;  // Set the @CPLSearchUpload parm to 1 - Get all students and potential students
   
            }
            else
            {
                Session["PotentialStudent"] = 0; // Set the @PotentialStudent parm to 0 - Get all students Only - No potential students
                Session["CPLSearchUpload"] = 0;  // Set the @CPLSearchUpload parm to 0 - Get all students Only - No potential students

            }

            sqlVeteran.DataBind();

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

        protected void rbClear_Click(object sender, EventArgs e)
        {
            Session["SelectedCreditRecommendation"] = string.Empty;
            Session["PotentialStudent"] = 0; 
            Session["CPLSearchUpload"] = 0;
            //sqlVeteran.SelectParameters["CollegeID"].DefaultValue = Session["CollegeID"].ToString();
            //sqlVeteran.SelectParameters["_PotentialStudent"].DefaultValue = Session["PotentialStudent"].ToString();
            //sqlVeteran.SelectParameters["_CPLSearchUpload"].DefaultValue = Session["CPLSearchUpload"].ToString();
            //sqlVeteran.SelectParameters["_CreditRecommendation"].DefaultValue = string.Empty;
            sqlVeteran.DataBind();
            rgStudents.DataBind();
            rgCreditRecommendations.MasterTableView.ClearSelectedItems();
        }
    }
}