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
using ems_app.Common.infrastructure;
using System.Linq;
using ems_app.Utility;
using System.Web.Services;
using System.Web.Script.Services;
using static QRCoder.PayloadGenerator;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Diagnostics.Metrics;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;


public partial class CheckCPLProcessWorkFlow : System.Web.UI.Page
{
    static int _MenuID = 64;

    protected void Page_Load(object sender, EventArgs e)
    {

        hfCollegeID.Value = Session["CollegeID"].ToString();
        hfUserID.Value = Session["UserID"].ToString();
        hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();
        hfHideImplementation.Value = "true";

        string nroStatus = "";
        string processValidate = "";
        string NextStep = "";
      

        if ((IsPostBack && Request["__EVENTTARGET"] == txtdata1_1.UniqueID) || hfToggleIndicator.Value.ToString()=="1")
        {
            SetTemplateText(txtdata1_1.Text.Trim());
       

            string script = "function f(){ toggleNewUserPanelNewUser(); } window.onload = f;";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "changesize", script, true);
            return;
        }
        if (!IsPostBack)
        {
            txtdata1_1.Attributes["autocomplete"] = "off";
            txtdata1_2.Attributes["autocomplete"] = "off";
            txtdata1_3.Attributes["autocomplete"] = "off";
            txtdata2.Attributes["autocomplete"] = "off";

            hfSelectedEmails.Value = string.Empty;
            hfSelectedUserIds.Value = string.Empty;
            txtEmail.Text = string.Empty;
            hfCurrentUserEmail.Value = string.Empty;

            string veteranIDStep = Request.QueryString["veteranIDStep"];
            string CompletedStep = Request.QueryString["CompletedStep"];
            string processValidateColumn = Request.QueryString["processValidateColumn"];
            processValidate = processValidateColumn == "True" ? "0" : "1";

            switch (CompletedStep)
            {
                case "CPLDoc":
                    NextStep = "EdPlan";
                    nroStatus = "1";
                    break;
                case "EdPlan":
                    NextStep = "Analysis";
                    nroStatus = "2";
                    break;
                case "Analysis":
                    NextStep = "Counselor";
                    nroStatus = "4";
                    break;
                case "Counselor":
                    NextStep = "Student";
                    nroStatus = "6";
                    break;
                case "Student":
                    NextStep = "Transcribed";
                    nroStatus = "7";
                    break;
                case "Transcribed":
                    NextStep = "GlobalCR";
                    nroStatus = "8";
                    break;
                case "GlobalCR":
                    NextStep = "Applied";
                    nroStatus = "3";
                    break;
                case "Applied":
                    nroStatus = "5";
                    break;
                default:
                    break;
            }

            Session["nroStatus"] = nroStatus;
            Session["processValidate"] = processValidate;
            Session["veteranIDStep"] = veteranIDStep;
            Session["CPLProcessAction"] = "False";
            rlNextStep.Text = $"Who should handle the next step ({NextStep})?";

            SetTemplateText("0");
            int ambassadorVal = GetAmbasadorValidator(System.Convert.ToInt32(Session["UserID"]));

            if (ambassadorVal == 0)
            {
                rbAddUser.Enabled = false;
            }

        }
        else
        {
            if (hfToggleIndicator.Value == "0") 
            {
                rcbUser.Enabled = true;
            }

            if (hfNewUser.Value == "2")
            {
                sqlUser.SelectCommand = @"WITH LastUser AS (
                                            SELECT TOP 1 
                                                A.UserID, 
                                                FirstName + ' ' + LastName + ' (' + B.ROLENAME + ')' + ' - NEW' as UserName,
                                                0 as SortOrder
                                            FROM TBLUSERS A 
                                            INNER JOIN ROLES B ON B.ROLEID = A.ROLEID 
                                            WHERE A.collegeid = 1 
                                              AND A.userid != 22 
                                              AND B.RoleName NOT IN ('Faculty', 'Articulation Officer', 'Student Intake Aide')
                                            ORDER BY A.UserID DESC
                                        )
                                        SELECT 
                                            UserID, 
                                            UserName,
	                                        SortOrder
                                        FROM LastUser

                                        UNION ALL

                                        SELECT 
                                            A.UserID, 
                                            FirstName + ' ' + LastName + ' (' + B.ROLENAME + ')' as UserName,
                                            1 as SortOrder
                                        FROM TBLUSERS A 
                                        INNER JOIN ROLES B ON B.ROLEID = A.ROLEID 
                                        WHERE A.collegeid = 1 
                                          AND A.userid != 22 
                                          AND A.UserID NOT IN (SELECT UserID FROM LastUser)
                                          AND B.RoleName NOT IN ('Faculty', 'Articulation Officer', 'Student Intake Aide')
                                        ORDER BY SortOrder, UserName";
            }


            if (hfSelectedEmails.Value == "") {
                hfSelectedEmails.Value = string.Empty;
                hfSelectedUserIds.Value = string.Empty;
                txtEmail.Text = string.Empty;
                hfCurrentUserEmail.Value = string.Empty;
            }
        }
    }

    private void UpdateVeteranStatusbyStep(string nextUserID, string flagNewUser, string message, string flagSent)
    {
        UpdateStudentStatusWorkFlow(Session["CollegeID"].ToString(), Session["UserID"].ToString(), Session["nroStatus"].ToString(), Session["processValidate"].ToString(), Session["veteranIDStep"].ToString(), nextUserID, flagNewUser, message, flagSent);

    }

    protected void rcbUser_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        try
        {
            List<string> currentEmails = new List<string>();
            List<string> currentIds = new List<string>();

            if (!string.IsNullOrEmpty(hfSelectedEmails.Value))
            {
                currentEmails = hfSelectedEmails.Value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                      .Select(email => email.Trim())
                                                      .ToList();
            }

            if (!string.IsNullOrEmpty(hfSelectedUserIds.Value))
            {
                currentIds = hfSelectedUserIds.Value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(id => id.Trim())
                                                    .ToList();
            }

            if (currentEmails.Count >= 3)
            {
                rcbUser.ClearSelection();
                foreach (RadComboBoxItem item in rcbUser.Items)
                {
                    if (!currentIds.Contains(item.Value))
                    {
                        item.Checked = false;
                    }
                }
                return;
            }


            var checkedItems = rcbUser.CheckedItems;

            foreach (RadComboBoxItem checkedItem in checkedItems)
            {
                string userId = checkedItem.Value;

                if (!currentIds.Contains(userId))
                {
                    string[] userInfo = GetUserEmail(userId);
                    if (userInfo != null && userInfo.Length >= 2)
                    {
                        string userEmail = userInfo[0];

                        if (currentEmails.Count < 4)
                        {
                            currentEmails.Add(userEmail);
                            currentIds.Add(userId);

                            hfCurrentUserEmail.Value = userEmail;
                            hfSelectedUserIds.Value = userId;
                            btnAddEmail.Disabled = false;
                            btnAddEmail.Attributes["class"] = "btn btn-primary btn-rounded"; 

                        }
                        else
                        {
                            checkedItem.Checked = false;
                        }
                    }
                }
            }

            List<string> checkedIds = checkedItems.Select(item => item.Value).ToList();

            for (int i = currentIds.Count - 1; i >= 0; i--)
            {
                if (!checkedIds.Contains(currentIds[i]))
                {
                    currentIds.RemoveAt(i);
                    if (i < currentEmails.Count)
                    {
                        currentEmails.RemoveAt(i);
                    }
                }
            }

            hfSelectedEmails.Value = string.Join(";", currentEmails);
            hfSelectedUserIds.Value = string.Join(",", currentIds);

            txtEmail.Text = currentEmails.Count > 0 ? string.Join("; ", currentEmails) + "; " : "";

            if (checkedItems.Count == 0)
            {
                hfCurrentUserEmail.Value = "";
                btnAddEmail.Disabled = true;
                //btnAddEmail.Attributes["class"] = "btn btn-secondary";
                rcbUser.ClearSelection();
            }
        }
        catch (Exception ex)
        {
            string error = ex.ToString();
            throw;
        }
    }


    private void SetTemplateText(string selectedUserId)
    {
        int userID = System.Convert.ToInt32(Session["UserID"]);
        string userData = GetUserData(userID);
        string[] userInfo = GetUserEmail(selectedUserId);

        string userNameCB = "";
        if (rcbUser.Enabled)
        {
            userNameCB = userInfo[1];
        }
        else
        {
            userNameCB = txtdata1_1.Text.Trim();
        }

        //txtMultiline.Text = $"Hi {userNameCB},\r\n\r\nI have analyzed the student's potential CPL credits. The next step is for you to review.\r\n\r\nYou can view the student profile here: StudentProfileLink \r\n\r\nThanks! \r\n\r\n{userData}";
        txtMultiline.Text = $"Hi,\r\n\r\nI have analyzed the student's potential CPL credits. The next step is for you to review.\r\n\r\nYou can view the student profile here: StudentProfileLink \r\n\r\nThanks! \r\n\r\n{userData}";
    }

    private string[] GetUserEmail(string selectedUserId)
    {
        string[] userInfo = new string[4];

        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            string query = "SELECT Email, FirstName as UserFName, UserName, Password FROM TBLUSERS WHERE UserID = @UserID";
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                conn.Open();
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

    private static string CreateStudentProfileLink(string userNamme, string userPass, int veteranID)
    {
        string url = string.Empty;
        string MessageID = EncryptDB("CPLMMessage");
        string Action = EncryptDB("Send");
        string AceID = EncryptDB(userNamme);
        string TeamRevd = EncryptDB(userPass);
        string ActionTaken = EncryptDB("StudentProfile");

        string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");
       // string val_domain = "http://localhost:49573";

        url = $"<a href='{val_domain}/modules/Notifications/EmailAccess_o.aspx?Action={Action}&MessageID={MessageID}&VeteranID={EncryptDB(veteranID.ToString())}&AceID={AceID}&TeamRevd={TeamRevd}&ActionTaken={ActionTaken}'>StudentProfileLink</a>";


        return url;
    }


    private static string GetUserData(int userID)
    {
        string userName = "";
        string queryString = "select CONCAT(rtrim(FirstName),' ', rtrim(LastName)) as userFLnamme from tblusers where userID = @userID";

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
    protected void rbSaveNewUserForm_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtdata1_1.Text) ||
            string.IsNullOrWhiteSpace(txtdata1_2.Text) ||
            string.IsNullOrWhiteSpace(txtdata1_3.Text) ||
            string.IsNullOrWhiteSpace(txtdata2.Text) ||
            string.IsNullOrWhiteSpace(rcbRoles.SelectedValue))
        {
            return;
        }
        else
        {
            string newUserEmail = txtdata2.Text.Trim();
            string newUserFirstName = txtdata1_1.Text.Trim();
            string newUserLastName = txtdata1_2.Text.Trim();
            string newUserRole = rcbRoles.SelectedItem.Text;

            string nextUserID = createNewUser().ToString();

            if (nextUserID != "-1")
            {
                UpdateHiddenFieldsWithNewUser(nextUserID, newUserEmail, newUserFirstName, newUserLastName, newUserRole);
                txtdata1_1.Text = string.Empty;
                txtdata1_2.Text = string.Empty;
                txtdata1_3.Text = string.Empty;
                txtdata2.Text = string.Empty;
                rcbRoles.ClearSelection();
                rcbSubjects.ClearCheckedItems();
                hfNewUser.Value = "2";

                string script_ = "function g(){ closeAfterSave(); } window.onload = g;";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeAS", script_, true);
            }
        }
    }
    private void UpdateHiddenFieldsWithNewUser(string userId, string email, string firstName, string lastName, string role)
    {
        List<string> currentEmails = new List<string>();
        List<string> currentIds = new List<string>();

        if (!string.IsNullOrEmpty(hfSelectedEmails.Value))
        {
            currentEmails = hfSelectedEmails.Value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                  .Select(e => e.Trim())
                                                  .ToList();
        }

        if (!string.IsNullOrEmpty(hfSelectedUserIds.Value))
        {
            currentIds = hfSelectedUserIds.Value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                .Select(id => id.Trim())
                                                .ToList();
        }

        if (currentEmails.Count < 3)
        {
            currentEmails.Add(email);
            currentIds.Add(userId);

            hfSelectedEmails.Value = string.Join(";", currentEmails);
            hfSelectedUserIds.Value = string.Join(",", currentIds);
            hfCurrentUserEmail.Value = email;

            txtEmail.Text = string.Join("; ", currentEmails) + "; ";

            //btnAddEmail.Disabled = false;
            btnAddEmail.Attributes["class"] = "btn btn-primary btn-rounded";
        }
    }


    protected async void rbConfirmCPLProcess_Click(object sender, EventArgs e)
    {
        settingCplProcess("1");
    }

    protected async void rbConfirmCPLProcessWSending_Click(object sender, EventArgs e)
    {
        settingCplProcess("0");
    }

    private async void settingCplProcess(string flagSentMesage)
    {
        try
        {
            string nextUserID = "0";
            string flagNewUser = "0";
            if (rcbUser.Enabled)
            {
                //nextUserID = rcbUser.SelectedValue.ToString();
                string userID_ = hfSelectedUserIds.Value.ToString();
                string userId = userID_.Split(',')[0];
                nextUserID = userId;
                //int numericId = int.Parse(userId);
            }
            else
            {
                nextUserID = createNewUser().ToString();
                flagNewUser = "1";
            }
            if (nextUserID != "-1")
            {
                string message = txtMultiline.Text;
                string flagSent = flagSentMesage;

                if (flagSentMesage == "1")
                {
                    string firstEmail = string.Empty;
                    if (!string.IsNullOrEmpty(txtEmail.Text))
                    {
                        string[] emailArray = txtEmail.Text.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        if (emailArray.Length > 0)
                        {
                            firstEmail = emailArray[0].Trim();
                        }
                    }

                    string[] userInfo = GetUserEmail(nextUserID);
                    //string userEmail = userInfo[0];
                    string userNameCB = userInfo[1];
                    string UserName = userInfo[2];
                    string UserPass = userInfo[3];
                    //string subject = "Action Required: Review of CPL for Student";
                    string subject = rtbSubjectText.Text;
                    string body = txtMultiline.Text.Trim();
                    string StudentProfileLink = string.Empty;

                    string userEmail = firstEmail;

                    if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(UserPass))
                    {
                        StudentProfileLink = CreateStudentProfileLink(UserName, UserPass, System.Convert.ToInt32(Session["veteranIDStep"]));
                    }
                    string htmlBody = body.Replace("\r\n", "<br>");
                    htmlBody = htmlBody.Replace("StudentProfileLink", StudentProfileLink);

                    string htmlWithTemplate = GetMessage(htmlBody);

                    if (!string.IsNullOrWhiteSpace(userEmail) && !string.IsNullOrWhiteSpace(body))
                    {
                        string[] emailsL = txtEmail.Text.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                        foreach (string email in emailsL)
                        {
                            string cleanEmail = email.Trim();
                            if (!string.IsNullOrEmpty(cleanEmail))
                            {
                                Task<int> emailTask = EmailProgram.Send_Email_CPL_ProcessAsync(cleanEmail, subject, htmlWithTemplate);
                                int result = await emailTask;
                            }
                        }
                    }
                }

                UpdateVeteranStatusbyStep(nextUserID, flagNewUser, message, flagSent);

                string script = "function f(){ closeWindowAction(); } window.onload = f;";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseRadWindow", script, true);


            }
            else
            {
                hfUserExists.Value = "true";
            }


        }
        catch (Exception ex)
        {
            string error = ex.ToString();
            throw;
        }
    }

    private string GetMessage(string emailContent)
    {
        string htmlTemplatePath = Server.MapPath("~/cpl_email.html");
        string msg = File.ReadAllText(htmlTemplatePath);
        msg = msg.Replace("{Email_content}", emailContent);
        return msg;
    }



    private void UpdateStudentStatusWorkFlow(string college_id, string user_id, string nroStatus, string swStatus, string veteran_id, string nextUserID, string flagNewUser, string message, string flagSent)
    {
        try
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateStudentStatusWorkFlow", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@collegeid", college_id);
                    cmd.Parameters.AddWithValue("@nroStatus", nroStatus);
                    cmd.Parameters.AddWithValue("@swStatus", swStatus);
                    cmd.Parameters.AddWithValue("@upd_user", user_id);
                    cmd.Parameters.AddWithValue("@ID", veteran_id);
                    cmd.Parameters.AddWithValue("@nextUserID", nextUserID);
                    cmd.Parameters.AddWithValue("@flagNewUser", flagNewUser);
                    cmd.Parameters.AddWithValue("@message", message);
                    cmd.Parameters.AddWithValue("@flagSent", flagSent);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {

            Logger.LogException_Page(ex, "Updating Student Status", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, System.Convert.ToInt32(Session["UserID"]), null);
        }
    }

    private int createNewUser()
    {
        var insertUser = 0;
        try
        {
            string email = txtdata2.Text.Trim();
         
            string firstName = txtdata1_1.Text.Trim();
            string lastnames = txtdata1_2.Text.Trim();
            string userName = txtdata1_3.Text.Trim();

            string userPasswordValue = autoGeneratePassword();
            string roleName = rcbRoles.Text.Trim();

            insertUser = ems_app.Controllers.User.InsertUser(userName, GlobalUtil.Encrypt(userPasswordValue), firstName, lastnames, email, System.Convert.ToInt32(rcbRoles.SelectedValue), System.Convert.ToInt32(Session["CollegeID"]), true, true, false, false, true);

            if (insertUser > 0)
            {


                if (roleName == "Faculty")
                {
                    string ids = string.Empty;
                    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        connection.Open();
                        foreach (RadComboBoxItem item in rcbSubjects.CheckedItems)
                        {
                          
                            using (SqlCommand cmd = new SqlCommand("INSERT INTO [UserSubjects] ([UserID], [SubjectID]) VALUES (@UserID, @SubjectID)", connection))
                            {
                                cmd.CommandType = CommandType.Text;

                                cmd.Parameters.AddWithValue("@UserID", insertUser);
                                cmd.Parameters.AddWithValue("@SubjectID", item.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        connection.Close();
                    }
                }

                hfUserID.Value = insertUser.ToString();
                sendCredentialsEmail("User Credentials", insertUser.ToString(), userName, firstName, lastnames, userPasswordValue, email, roleName);
            }
        }
        catch (Exception ex)
        {
            Logger.LogException_Page(ex, "Save new student button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, System.Convert.ToInt32(Session["UserID"]), null);

        }
        return insertUser;
    }
    private string autoGeneratePassword()
    {
        PasswordGenerator passwordGenerator = new PasswordGenerator();
        return passwordGenerator.getNewAutoGeneratedPassword();
    }
    private void sendCredentialsEmail(string subject, string userID, string userName, string firstName, string lastName, string password, string email, string roleName)
    {
        string userToken = "";
        userToken = GenerateToken(System.Convert.ToInt32(hfUserID.Value));
        var systemNotificationEmail = GlobalUtil.ReadSetting("SystemNotificationEmail");
        var decryptedPwd = password;
        var _subject = subject;
        var _body = String.Empty;
        if (subject == "User Credentials")
        {
            _body = GetEmailBody_Password(userName, firstName, lastName, password, userToken);
            _subject = "Your MAP Account Information";
        }
        else
        {
            _body = ems_app.Controllers.User.GetUser(email);
        }
        var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
        var _to = email;
        var _cc = systemNotificationEmail;
        var _isBodyHtml = true;
        GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml);
    }

    private string GetEmailBody_Password(string userName, string firstName, string lastName, string decryptedPwd, string userToken)
    {
        var _body = "";
        var siteName = GlobalUtil.GetDatabaseSetting("SiteName");
        //string siteName = "http://localhost:49573";
     
        var college = Session["College"].ToString().Trim();
        var roleName = rcbRoles.Text.Trim();
        _body += $"<p>Dear {firstName + " " + lastName},</p>";
        _body += "<p>Here's your account information for the Mapping Articulated Pathways (MAP) Platform:</p>";
        _body += $"<p>College: {college}</p>";
        _body += $"<p>Role: {roleName}</p>";
        _body += $"<p>Username: {userName}</p>";
        _body += $"<p>Temporary password: {decryptedPwd}</p>";
        _body += $"<p>To set your password and access your account, please log in to: <a href='{siteName}/modules/security/TokenVerify.aspx?token={userToken}'>MAP.</a></p>";
        return _body;
    }

    private string GenerateToken(int userId)
    {
        string generatedToken = "";
        try
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("InsertUserTokenAndReturn", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int)).Value = userId;
                    SqlParameter outputParam = new SqlParameter("@GeneratedToken", SqlDbType.VarChar, 30)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);
                    connection.Open();
                    command.ExecuteNonQuery();
                    generatedToken = outputParam.Value.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error generating token", ex);
        }
        return generatedToken;
    }

    private static int GetAmbasadorValidator(int userID)
    {
        int roleCount = 0;
        string queryString = "SELECT COUNT(*) AS TotalRoles FROM (SELECT A.RoleID FROM TBLUSERS A INNER JOIN ROLES B ON B.RoleID = A.RoleID WHERE A.UserID = @userID AND B.rolename = 'Ambassador' UNION ALL SELECT RU.RoleID FROM ROLES_USER RU LEFT OUTER JOIN Stages S ON RU.RoleID = S.RoleId LEFT JOIN ROLES ROL ON ROL.RoleID = RU.RoleID WHERE RU.UserID = @userID AND ROL.rolename = 'Ambassador') AS CombinedRoles;";

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        {
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.Parameters.Add(new SqlParameter("@userID", userID));
            var roleCountExecuted = cmd.ExecuteScalar();
            if (roleCountExecuted != null)
                roleCount = (int)roleCountExecuted;
        }
        return roleCount;
    }


}
