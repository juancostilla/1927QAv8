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
using System.Diagnostics;
using ems_app.Common.models;
using DocumentFormat.OpenXml.Wordprocessing;
using Telerik.Windows.Documents.Spreadsheet.Model;
using ems_app.Controllers;
using ems_app;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Net.PeerToPeer;
using static ems_app.Controllers.User;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

using System.Collections.Generic;
using System.IO;
using ems_app.modules.military;
using DocumentFormat.OpenXml.Presentation;

public partial class CheckCPLProcessWorkFlow : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
            hfCollegeID.Value = Session["CollegeID"].ToString();
            hfUserID.Value = Session["UserID"].ToString();
            hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();
            hfHideImplementation.Value = "false";

        string valStep = Request.QueryString["valStep"];
        if (!string.IsNullOrEmpty(valStep))
        {
            Session["StepOrder"] = valStep;
        }

        string vetID = Request.QueryString["vetID"];
        Session["VeteranID"] = vetID;

        //string status = Request.QueryString["Status"].ToString();
        //string studentName = Request.QueryString["Name"].ToString();


        SetTemplateText();


        //    // grab and parse passed-in notification id
        //    var notificationIdString = Request.QueryString["notificationId"];
        //    if (int.TryParse(notificationIdString, out int notificationId))
        //    {
        //        // load maintenance options
        //        rrblMaintenanceDescription.DataBind();
        //        // get the notification data via its ID
        //        var systemMaintenanceNotificationDataAccess = new SystemMaintenanceNotificationsDataAccess();
        //        var systemNotificationData = systemMaintenanceNotificationDataAccess.GetNotificationById(notificationId);

        //        // load notification's data into fields
        //        // notification type
        //        int notificationType = (int)systemNotificationData?.Rows?[0]["NotificationType"];
        //        rrblNotificationType.SelectedValue = notificationType.ToString();
        //        // update view
        //        if (notificationType == 1)
        //        {
        //            rrblMaintenanceDescription.Visible = false;
        //            rtbUpdateDescription.Visible = true;
        //        }
        //        // maintenance view
        //        else
        //        {
        //            rrblMaintenanceDescription.Visible = true;
        //            rtbUpdateDescription.Visible = false;
        //        }
        //        // dates
        //        rdtpNotificationStartDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceStartDate"];
        //        rdtpNotificationEndDate.SelectedDate = (DateTime)systemNotificationData?.Rows?[0]["MaintenanceEndDate"];
        //        // update description textbox
        //        rtbUpdateDescription.Text = systemNotificationData?.Rows?[0]["ChangeDetails"]?.ToString() ?? string.Empty;
        //        // maintenance description radio button list
        //        rrblMaintenanceDescription.SelectedValue = systemNotificationData?.Rows?[0]["SystemMaintenanceMessageID"]?.ToString();
        //        // active/inactive 
        //        rrblNotificationActivity.SelectedValue = (bool)systemNotificationData?.Rows?[0]["DisabledFlag"] ? "1" : "0";
        //        // created/modified information
        //        if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["CreatedBy"]?.ToString()))
        //        {
        //            rlCreatedInformation.Text = systemNotificationData?.Rows[0]["CreatedBy"]?.ToString() + "  " + systemNotificationData?.Rows[0]["CreatedDate"]?.ToString();
        //        }
        //        else
        //        {
        //            rlCreatedInformation.Text = "N/A";
        //        }

        //        if (!string.IsNullOrEmpty(systemNotificationData?.Rows[0]["ModifiedBy"]?.ToString()))
        //        {
        //            rlModifiedInformation.Text = systemNotificationData.Rows[0]["ModifiedBy"]?.ToString() + "  " + systemNotificationData.Rows[0]["ModifiedDate"]?.ToString();
        //        }
        //        else
        //        {
        //            rlModifiedInformation.Text = "N/A";
        //        }
        //    }
        //}
    }

    //protected void Page_Init(object sender, EventArgs e)
    //{
    //    if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
    //    {
    //        SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
    //    }
    //}

    private string GetNextStep(string currentStep)
    {
        string[] steps = { "CPLDoc", "EdPlan", "Analysis", "Counselor", "Student", "Transcribed" };

        int index = Array.IndexOf(steps, currentStep);
        if (index >= 0 && index < steps.Length - 1)
        {
            return steps[index + 1];
        }
        return "";
    }

    protected void rcbUser_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetTemplateText();
    }

    private void SetTemplateText() 
    {
        int userID = Convert.ToInt32(Session["UserID"]);
        //string studentName = GetVeteranId(Convert.ToInt32(Session["VeteranID"]));
        string userData = GetUserData(userID);
        string[] userInfo = GetUserEmail();
        //string userEmail = userInfo[0];
        string userNameCB = userInfo[1];

        //string UserName = userInfo[2];
        //string UserPass = userInfo[3];

        string stepName = string.Empty;
        if (!string.IsNullOrEmpty(Session["StepOrder"]?.ToString()))
        {
            stepName = Session["StepOrder"].ToString();
        }
        string nextStep = GetNextStep(stepName);

        //txtMultiline.Text = $"Hi {userNameCB},\r\n\r\nI've completed the {stepName} step for student [Your Student].\r\nThe next step is {nextStep}.\r\n\r\nYou can view the student profile here: StudentProfileLink \r\n\r\nThanks! \r\n\r\n{userData}";
        RadLabel3.Text = $"Who should handle the next step ({nextStep})";
        txtMultiline.Text = $"Hi {userNameCB},\r\n\r\nI have analyzed the student's potential CPL credits. The next step is for you to review.\r\n\r\nYou can view the student profile here: StudentProfileLink \r\n\r\nThanks! \r\n\r\n{userData}";
    }

    private string GetMessage(string emailContent)
    {
        string htmlTemplatePath = Server.MapPath("~/cpl_email.html");
        string msg = File.ReadAllText(htmlTemplatePath);
        msg = msg.Replace("{Email_content}", emailContent);
        return msg;
    }

    private static string CreateStudentProfileLink(string userNamme, string userPass, int veteranID)
    {
        string url = string.Empty;
        string MessageID = EncryptDB("CPLMMessage");
        string Action = EncryptDB("Send");
        string AceID = EncryptDB(userNamme);
        string TeamRevd = EncryptDB(userPass);
        string ActionTaken = EncryptDB("CPLReport");
                
        //string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");
        string val_domain = "http://localhost:49573";

        url = $"<a href='{val_domain}/modules/Notifications/EmailAccess_o.aspx?Action={Action}&MessageID={MessageID}&VeteranID={EncryptDB(veteranID.ToString())}&AceID={AceID}&TeamRevd={TeamRevd}&ActionTaken={ActionTaken}'>StudentProfileLink</a>";

        return url;
    }
    private static string GetVeteranId(int veteranID)
    {
        string veteralName = "";
        string queryString = "select CONCAT(FirstName, ' ', LastName) as 'UserName', FirstName, MiddleName, LastName from Veteran WHERE id = @VeteranID";

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.Parameters.Add(new SqlParameter("@VeteranID", veteranID));
            var veteranString = cmd.ExecuteScalar();
            if (veteranString != null)
                veteralName = (string)veteranString;
        }

        return veteralName;
    }

    protected async void rbConfirmSending_Click(object sender, EventArgs e)
    {
        string[] userInfo = GetUserEmail();
        string userEmail = userInfo[0];
        string userNameCB = userInfo[1];
        string UserName = userInfo[2];
        string UserPass = userInfo[3];
        string subject = "Action Required: Review of CPL for Student";
        string body = txtMultiline.Text.Trim();
        string StudentProfileLink = string.Empty;

        if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(UserPass))
        {
            StudentProfileLink = CreateStudentProfileLink(UserName, UserPass, Convert.ToInt32(Session["VeteranID"]));
        }
        string htmlBody = body.Replace("\r\n", "<br>");
        htmlBody = htmlBody.Replace("StudentProfileLink", StudentProfileLink);

        string htmlWithTemplate = GetMessage(htmlBody);

        if (!string.IsNullOrWhiteSpace(userEmail) && !string.IsNullOrWhiteSpace(body))
        {
            Task<int> emailsTask = EmailProgram.Send_Email_CPL_ProcessAsync("pedro.bernal@theinfotechpartners.com", subject, htmlWithTemplate);
            int emails = await emailsTask;
        }
        else
        {
            RadScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select a user');", true);
        }

        string script = @"
        <script type='text/javascript'>
            function closeRadWindow() {
                if (window.frameElement && window.frameElement.radWindow) {
                    window.frameElement.radWindow.close();
                }
            }
            closeRadWindow();
        </script>";

        ClientScript.RegisterStartupScript(this.GetType(), "closeModal", script);

    }

    private string[] GetUserEmail()
    {
        string selectedUserId = rcbUser.SelectedValue;
        string[] userInfo = new string[4];

        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            string query = "SELECT Email, FirstName as UserFName, UserName, Password FROM TBLUSERS WHERE UserID = @UserID";
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                conn.Open();
                //var result = cmd.ExecuteScalar();
                //if (result != null) email = result.ToString();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows) 
                    {
                        if (reader.Read())
                        {
                            userInfo[0] = reader["Email"]?.ToString();
                            userInfo[1] = reader["UserFName"]?.ToString();
                            userInfo[2] = reader["UserName"]?.ToString();
                            userInfo[3] = reader["Password"]?.ToString();
                        }
                    }
                }

            }
        }

        return userInfo;
    }

    private static string GetUserData(int userID)
    {
        string userName = "";
        string queryString = "select CONCAT(FirstName, LastName) as userFLnamme from tblusers where userID = @userID";

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.Parameters.Add(new SqlParameter("@userID", userID));
            var userNameString = cmd.ExecuteScalar();
            if (userNameString != null)
                userName = (string)userNameString;
        }
        return userName;
    }

    private static string Enc_Decrypt_DB_VetID(string ciphMMode, string ciphText)
    {
        string cipherText = "";
        string spDef = string.Empty;
        string fieldName = string.Empty;
        if (ciphMMode == "enc")
        {
            spDef = "Encrypt_VeteranID_Student_Intake";
            fieldName = "Encrypted";
        }
        else if(ciphMMode == "dec") {
            spDef = "Decryt_VeteranID_Student_Intake";
            fieldName = "Decrypted";
        }
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = connection.CreateCommand();
            connection.Open();
            try
            {
                SqlCommand command = new SqlCommand(spDef, connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("inputText", ciphText);
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                cipherText = (string)reader[fieldName];
            }
            finally
            {
                connection.Close();
            }
        }
        return cipherText;
    }
    private static string EncryptDB(string encText)
    {
        string cipherText = "";
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = connection.CreateCommand();
            connection.Open();
            try
            {
                SqlCommand command = new SqlCommand("Encryt_DB_Email", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("inputText", encText);
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                cipherText = (string)reader["Encrypted"];
            }
            finally
            {
                connection.Close();
            }
        }
        return cipherText;
    }

}
