using System;
using System.Collections.Generic;
using System.Net.Mail;
using ems_app.Controllers;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using ems_app.Common.infrastructure;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;

namespace ems_app
{
    public class EmailProgram
    {
        public static string dbConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        public static int emails = 0;
        public static bool resend = false;
        public static int messageID = 0;

        public static async Task<int> Resend_Email_Notif(bool resendFunc, int collegeID, int messID)
        {
            resend = resendFunc;
            messageID = messID;
            int resendReturn = await Send_Email_NotifAsync(collegeID);
            return resendReturn;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var apiKey = GlobalUtil.ReadSetting("SendGridApiKey");
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(GlobalUtil.ReadSetting("SystemNotificationEmail"), "MAP");
            var to = new EmailAddress(toEmail);
            var plainTextContent = message;
            var htmlContent = $"{message}";
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);
        }

        public static async Task<int> Send_Email_NotifAsync(int college_ID)
        {
            string systemNotificationEmail = GlobalUtil.ReadSetting("SystemNotificationEmail");
            string storproc = "";

            int result = 0;
            string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");
            if (!resend)
            {
                if (GetTotalColleges(college_ID) > 1 )
                {
                    storproc = "Sister_Colleges_Send_Notification_Email";
                }
                else
                {
                    storproc = "Send_Notification_Email";
                }
            }
            else
            {
                storproc = "Resend_Notification_Email";
            }

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand(storproc, connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CollegeID", college_ID);
                    command.Parameters.AddWithValue("Domain", val_domain);
                    if (resend)
                    {
                        command.Parameters.AddWithValue("MessageIDToFind", messageID);
                    }
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var body = "";
                            var subject = "";
                            int ordinal = reader.GetOrdinal("RESULT");
                            if (!reader.IsDBNull(ordinal))
                            {
                                result = reader.GetInt32(ordinal);
                                if (result == 1)
                                {
                                    body = (string)reader["txtHtml_bodyTable"];
                                    GetOrderStage((string)reader["useremail"]);
                                    if (GetOrderStage((string)reader["useremail"]) == 1)
                                    {
                                        subject = "MAP Notifications - Articulation(s) pending Your review";
                                    }
                                    else {
                                        subject = "Action Required: Articulations Pending Your Review";
                                    }
                                    
                                    try
                                    {
                                        var EmailProgram = new EmailProgram();
                                        await EmailProgram.SendEmailAsync((string)reader["useremail"].ToString(), subject, body);
                                        SetIsSentMessage(reader.GetInt32(reader.GetOrdinal("messageID")));
                                        CreateArticulationLog(reader.GetInt32(reader.GetOrdinal("messageID")));
                                        emails++;
                                    }
                                    catch (SmtpException ex)
                                    {
                                        Logger.LogException(ex, "Error sending email", $"To: {reader["useremail"]}, Subject: {subject}", 1, 0, 0);
                                        emails = -1;
                                    }

                                    resend = false;
                                }
                                else
                                {
                                    emails = -1;
                                }
                            }
                            else
                            {
                                emails = -1;
                            }

                        }
                    }
                    else
                    {
                        emails = -1;

                    }
                }
                finally
                {
                    connection.Close();
                }
            }
            return emails;
        }

        public static async Task<int> Send_Email_CPL_ProcessAsync(string userEmail, string subject, string msg)
        {
            try
            {
                var EmailProgram = new EmailProgram();
                await EmailProgram.SendEmailAsync(userEmail, subject, msg);
                emails++;
            }
            catch (SmtpException ex)
            {
                Logger.LogException(ex, "Error sending email", $"To: pedro.bernal@theinfotechpartners.com, Subject: subsubject", 1, 0, 0);
                emails = -1;
            }
            return emails;
        }
        // LS - not used, to be deleted if not needed
        //private static (byte[] fileBytes, string fileName) GetFileFromDatabase(int messageID)
        //{
        //    byte[] fileBytes = null;
        //    string fileName = null;

        //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        string sqlGetBinaryData = $@"
        //    SELECT DISTINCT BinaryData, FileName 
        //    FROM ArticulationDocuments 
        //    WHERE ArticulationID IN (
        //        SELECT CAST(value AS INT) AS articulation 
        //        FROM STRING_SPLIT((SELECT articulations FROM Messages WHERE messageID = {messageID}), ',')
        //    )";

        //        conn.Open();
        //        using (SqlCommand comm = new SqlCommand(sqlGetBinaryData, conn))
        //        {
        //            using (SqlDataReader reader = comm.ExecuteReader())
        //            {
        //                if (reader.HasRows && reader.Read())
        //                {
        //                    fileBytes = (byte[])reader["BinaryData"];
        //                    fileName = reader["FileName"].ToString();
        //                }
        //            }
        //        }
        //    }
        //    return (fileBytes, fileName);
        //}

        public static int GetTotalColleges(int collegeID)
        {
            int result = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                //string sqlUserInStage = $"select DistrictID, COUNT(DistrictID) as 'TotalColleges' from tblDistrictCollege where DistrictID in (select DistrictID from tblDistrictCollege where CollegeID = {collegeID}) group by DistrictID";
                string sqlUserInStage = $"select D.DistrictID, COUNT(D.DistrictID) as 'TotalColleges' from tblDistrictCollege D join LookupColleges C ON D.CollegeID = C.CollegeID where C.SharedCurriculum = 1 AND D.DistrictID in (select DistrictID from tblDistrictCollege where CollegeID = {collegeID}) group by D.DistrictID";
                SqlCommand command = new SqlCommand(sqlUserInStage, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = (int)reader["TotalColleges"];
                    }
                }
                reader.Close();
            }
            return result;
        }
        public static void CreateArticulationLog(int messageID)
        {
            string dbConnection = dbConnectionString;
            //string sqlColleges = $"SELECT DISTINCT m.ToUserID, m.FromUserID, m.FromRoleID, CONCAT(u2.FirstName,' ',u2.LastName) AS 'ToUser', S2.[Order], m.Articulations FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON M.ToUserID = u2.UserID JOIN ROLES S ON u1.RoleID = S.RoleID LEFT OUTER JOIN CriteriaPackage CP ON m.CriteriaPackageID = CP.Id JOIN Stages S2 ON U2.RoleID = S2.RoleId WHERE u1.collegeid = {college_ID} and M.IsRead = 0 AND m.Deleted = 0 AND (m.IsSent = 0 OR m.IsSent is null) AND cast(M.Received as date) >= cast(dbo.ReturnPSTDate(GETDATE()-0) as date)";
            string sqlColleges = $"SELECT DISTINCT m.ToUserID, ISNULL(m.FromUserID,0) as FromUserID, ISNULL(m.FromRoleID,0) as FromRoleID, CONCAT(u2.FirstName,' ',u2.LastName) AS 'ToUser', S2.[Order], m.Articulations FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON M.ToUserID = u2.UserID JOIN ROLES S ON u1.RoleID = S.RoleID LEFT OUTER JOIN CriteriaPackage CP ON m.CriteriaPackageID = CP.Id JOIN Stages S2 ON U2.RoleID = S2.RoleId WHERE m.MessageID = {messageID}";
            using (SqlConnection connectionMainColleges = new SqlConnection(dbConnection))
            {
                connectionMainColleges.Open();
                SqlCommand commandMain1 = new SqlCommand(sqlColleges, connectionMainColleges);
                SqlDataReader readerMain1 = commandMain1.ExecuteReader();
                //List<DataItemArticulation> transformedList = new List<DataItemArticulation>();
                if (readerMain1.HasRows)
                {
                    while (readerMain1.Read())
                    {
                        string ArticulationItems = readerMain1["Articulations"].ToString();
                        var articulations = ArticulationItems.Split(',');
                        int larts = articulations.Length;
                        foreach (string articulation in articulations)
                        {
                            //InsertArticulationLog((int)readerMain1["ToUserID"], (string)readerMain1["ToUser"], (int)readerMain1["Order"], articulation.TO );
                            if (int.TryParse(articulation, out int articulationInt))
                            {
                                //InsertArticulationLog((int)readerMain1["ToUserID"], (string)readerMain1["ToUser"], (int)readerMain1["Order"], articulationInt);
                                var info = "Submitted to " + readerMain1["ToUser"].ToString() + " by";
                                Articulation.CreateArticulationLog(articulationInt, (int)readerMain1["FromUserID"], info, "", (int)readerMain1["FromRoleID"]);
                            }
                        }
                    }
                }
            }
        }

        public static void InsertArticulationLog(int ToUserID, string ToUser, int Order, int Articulation_ID)
        {
            string sqlColleges = $"SELECT * FROM ArticulationLog WHERE UserID={ToUserID} AND Articulation_ID={Articulation_ID} AND Info like '%articulation was submitted to%'";
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            SqlCommand commandMain1 = new SqlCommand(sqlColleges, conn);
            SqlDataReader readerMain1 = commandMain1.ExecuteReader();
            readerMain1.Read();

            if (!readerMain1.HasRows)
            {
                SqlConnection conn2 = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
                conn2.Open();
                SqlCommand cmd = new SqlCommand("CreateArticulationLog", conn2);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Articulation_ID", Articulation_ID);
                cmd.Parameters.AddWithValue("UserID", ToUserID);
                cmd.Parameters.AddWithValue("info", "Articulation was submitted to " + ToUser);
                cmd.ExecuteReader();
                conn2.Close();
            }
            conn.Close();
        }

        private static int GetOrderStage(string userEmail)
        {
            int result = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sqlUserInStage = $"SELECT [order] FROM TBLUSERS u INNER JOIN Stages s ON u.RoleID = s.RoleId \r\nwhere Email = '{userEmail}'";
                SqlCommand command = new SqlCommand(sqlUserInStage, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = (int)reader["Order"];
                    }
                }
                reader.Close();
            }
            return result;
        }


        public static void SetIsSentMessage(int msgid)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[Messages] SET IsSent = 1, EmailSentAt = dbo.ReturnPSTDate(GETDATE()) WHERE MessageID = @Id", connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Id", msgid);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void ApproveMajorityRule()
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("ApproveMajorityRule", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 12000;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // LS - not used, to be deleted if not needed
        //private static void DenyMajorityRule()
        //{
        //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        conn.Open();
        //        using (SqlCommand cmd = new SqlCommand("DenyMajorityRule", conn))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 12000;
        //            cmd.ExecuteNonQuery();
        //        }
        //    }
        //}

        public static async Task<int> ProcessMajorityRulesAndNotify()
        {
            ApproveMajorityRule();
            int totalSentEmails = 0;
            using (SqlConnection conn = new SqlConnection(dbConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT CollegeID FROM [dbo].[LookupColleges] WHERE DistrictID IN ( SELECT DistrictID FROM [dbo].[LookupColleges] GROUP BY DistrictID HAVING COUNT(CollegeID) > 1)", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int collegeID = reader.GetInt32(0);
                            totalSentEmails += await Send_Email_NotifAsync(collegeID);
                        }
                    }
                }
            }
            return totalSentEmails;
        }




        public static async Task<int> ProcessPendingEmailsBackground()
        {
            int totalEmailsProcessed = 0;

            try
            {
                Logger.LogDebug("BackgroundEmailProcessor: Starting email processing...");

                var pendingColleges = GetCollegesWithPendingEmails();

                foreach (var collegeId in pendingColleges)
                {
                    try
                    {
                        Logger.LogDebug($"Processing emails for College ID: {collegeId}");

                        int emailsForCollege = await ProcessEmailsForCollege(collegeId);
                        totalEmailsProcessed += emailsForCollege;

                        Logger.LogDebug($"Processed {emailsForCollege} emails for College ID: {collegeId}");

                        await Task.Delay(1000);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogExceptionManual(ex, $"Error processing emails for College ID: {collegeId}");
                    }
                }

                Logger.LogDebug($"BackgroundEmailProcessor: Completed. Total emails processed: {totalEmailsProcessed}");
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error in ProcessPendingEmailsBackground");
                throw;
            }

            return totalEmailsProcessed;
        }


        public static async Task<int> ProcessEmailsForCollege(int collegeId)
        {
            int emailsSent = 0;
            string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");

            string storproc = GetTotalColleges(collegeId) > 1
                ? "Sister_Colleges_Send_Notification_Email"
                : "Send_Notification_Email";

            using (var connection = new SqlConnection(dbConnectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(storproc, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CollegeID", collegeId);
                    command.Parameters.AddWithValue("Domain", val_domain);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var emailTasks = new List<Task<bool>>();
                        var messageIds = new List<int>();

                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                int ordinal = reader.GetOrdinal("RESULT");
                                if (!reader.IsDBNull(ordinal) && reader.GetInt32(ordinal) == 1)
                                {
                                    string body = reader["txtHtml_bodyTable"].ToString();
                                    string userEmail = reader["useremail"].ToString();
                                    int messageId = reader.GetInt32(reader.GetOrdinal("messageID"));

                                    string subject = GetOrderStageByEmail(userEmail) == 1
                                        ? "MAP Notifications - Articulation(s) pending Your review"
                                        : "Action Required: Articulations Pending Your Review";

                                    var emailProgram = new EmailProgram();
                                    var emailTask = emailProgram.SendEmailBackgroundAsync(userEmail, subject, body);
                                    emailTasks.Add(emailTask);
                                    messageIds.Add(messageId);
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.LogExceptionManual(ex, $"Error processing email record for College ID: {collegeId}");
                            }
                        }

                        if (emailTasks.Count > 0)
                        {
                            var results = await Task.WhenAll(emailTasks);

                            for (int i = 0; i < results.Length; i++)
                            {
                                if (results[i])
                                {
                                    emailsSent++;
                                    await SetIsSentMessageAsync(messageIds[i]);
                                    //await CreateArticulationLogAsync(messageIds[i]);
                                }
                            }
                        }
                    }
                }
            }

            return emailsSent;
        }

        private async Task<bool> SendEmailBackgroundAsync(string toEmail, string subject, string message)
        {
            try
            {
                var apiKey = GlobalUtil.ReadSetting("SendGridApiKey");
                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(GlobalUtil.ReadSetting("SystemNotificationEmail"), "MAP");
                var to = new EmailAddress(toEmail);
                var plainTextContent = message;
                var htmlContent = $"{message}";
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

                var response = await client.SendEmailAsync(msg);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error sending background email to: {toEmail}");
                return false;
            }
        }

        private static List<int> GetCollegesWithPendingEmails()
        {
            var colleges = new List<int>();

            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT DISTINCT u.CollegeID
                        FROM [Messages] m inner join TBLUSERS u ON m.ToUserID = u.UserID
                        WHERE IsSent = 0
                        AND MajorityRule = 'A' ";

                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                colleges.Add(reader.GetInt32(reader.GetOrdinal("CollegeID")));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error getting colleges with pending emails");
            }

            return colleges;
        }

        private static async Task SetIsSentMessageAsync(int messageId)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("UPDATE Messages SET IsSent = 1, SentDate = @SentDate WHERE MessageID = @MessageID", connection))
                    {
                        command.Parameters.AddWithValue("@MessageID", messageId);
                        command.Parameters.AddWithValue("@SentDate", DateTime.Now);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error updating message sent status for MessageID: {messageId}");
            }
        }

        private static async Task CreateArticulationLogAsync(int messageId)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("INSERT INTO ArticulationLogs (MessageID, CreatedDate, LogType) VALUES (@MessageID, @CreatedDate, 'EmailSent')", connection))
                    {
                        command.Parameters.AddWithValue("@MessageID", messageId);
                        command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error creating articulation log for MessageID: {messageId}");
            }
        }

        private static int GetOrderStageByEmail(string userEmail)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand("SELECT ISNULL(OrderStage, 0) FROM Users WHERE Email = @Email", connection))
                    {
                        command.Parameters.AddWithValue("@Email", userEmail);
                        var result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error getting order stage for email: {userEmail}");
                return 0;
            }
        }

        public static async Task<int> ProcessEmailsFromCLI(string[] args)
        {
            try
            {
                Logger.LogDebug("Starting CLI email processing...");

                if (args.Length > 0)
                {
                    if (args[0].Equals("--help", StringComparison.OrdinalIgnoreCase) ||
                        args[0].Equals("-h", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Usage: EmailProcessor.exe [options]");
                        Console.WriteLine("Options:");
                        Console.WriteLine("  --college-id <id>  Process emails for specific college");
                        Console.WriteLine("  --help, -h         Show this help message");
                        return 0;
                    }

                    if (args[0].Equals("--college-id", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
                    {
                        if (int.TryParse(args[1], out int collegeId))
                        {
                            Logger.LogDebug($"Processing emails for specific College ID: {collegeId}");
                            return await ProcessEmailsForCollege(collegeId);
                        }
                        else
                        {
                            Console.WriteLine("Error: Invalid college ID format");
                            return -1;
                        }
                    }
                }

                return await ProcessPendingEmailsBackground();
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error in CLI email processing");
                Console.WriteLine($"Error: {ex.Message}");
                return -1;
            }
        }

        public static async Task<int> ProcessPendingEmailsBackground()
        {
            int totalEmailsProcessed = 0;

            try
            {
                Logger.LogDebug("BackgroundEmailProcessor: Starting email processing...");

                var pendingColleges = GetCollegesWithPendingEmails();

                foreach (var collegeId in pendingColleges)
                {
                    try
                    {
                        Logger.LogDebug($"Processing emails for College ID: {collegeId}");

                        int emailsForCollege = await ProcessEmailsForCollege(collegeId);
                        totalEmailsProcessed += emailsForCollege;

                        Logger.LogDebug($"Processed {emailsForCollege} emails for College ID: {collegeId}");

                        await Task.Delay(1000);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogExceptionManual(ex, $"Error processing emails for College ID: {collegeId}");
                    }
                }

                Logger.LogDebug($"BackgroundEmailProcessor: Completed. Total emails processed: {totalEmailsProcessed}");
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error in ProcessPendingEmailsBackground");
                throw;
            }

            return totalEmailsProcessed;
        }


        public static async Task<int> ProcessEmailsForCollege(int collegeId)
        {
            int emailsSent = 0;
            string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");

            string storproc = GetTotalColleges(collegeId) > 1
                ? "Sister_Colleges_Send_Notification_Email"
                : "Send_Notification_Email";

            using (var connection = new SqlConnection(dbConnectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(storproc, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CollegeID", collegeId);
                    command.Parameters.AddWithValue("Domain", val_domain);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var emailTasks = new List<Task<bool>>();
                        var messageIds = new List<int>();

                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                int ordinal = reader.GetOrdinal("RESULT");
                                if (!reader.IsDBNull(ordinal) && reader.GetInt32(ordinal) == 1)
                                {
                                    string body = reader["txtHtml_bodyTable"].ToString();
                                    string userEmail = reader["useremail"].ToString();
                                    int messageId = reader.GetInt32(reader.GetOrdinal("messageID"));

                                    string subject = GetOrderStageByEmail(userEmail) == 1
                                        ? "MAP Notifications - Articulation(s) pending Your review"
                                        : "Action Required: Articulations Pending Your Review";

                                    var emailProgram = new EmailProgram();
                                    var emailTask = emailProgram.SendEmailBackgroundAsync(userEmail, subject, body);
                                    emailTasks.Add(emailTask);
                                    messageIds.Add(messageId);
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.LogExceptionManual(ex, $"Error processing email record for College ID: {collegeId}");
                            }
                        }

                        if (emailTasks.Count > 0)
                        {
                            var results = await Task.WhenAll(emailTasks);

                            for (int i = 0; i < results.Length; i++)
                            {
                                if (results[i])
                                {
                                    emailsSent++;
                                    await SetIsSentMessageAsync(messageIds[i]);
                                    //await CreateArticulationLogAsync(messageIds[i]);
                                }
                            }
                        }
                    }
                }
            }

            return emailsSent;
        }

        private async Task<bool> SendEmailBackgroundAsync(string toEmail, string subject, string message)
        {
            try
            {
                var apiKey = GlobalUtil.ReadSetting("SendGridApiKey");
                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(GlobalUtil.ReadSetting("SystemNotificationEmail"), "MAP");
                var to = new EmailAddress(toEmail);
                var plainTextContent = message;
                var htmlContent = $"{message}";
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

                var response = await client.SendEmailAsync(msg);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error sending background email to: {toEmail}");
                return false;
            }
        }

        private static List<int> GetCollegesWithPendingEmails()
        {
            var colleges = new List<int>();

            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT DISTINCT u.CollegeID
                        FROM [Messages] m inner join TBLUSERS u ON m.ToUserID = u.UserID
                        WHERE IsSent = 0
                        AND MajorityRule = 'A' ";

                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                colleges.Add(reader.GetInt32(reader.GetOrdinal("CollegeID")));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error getting colleges with pending emails");
            }

            return colleges;
        }

        private static async Task SetIsSentMessageAsync(int messageId)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("UPDATE Messages SET IsSent = 1, SentDate = @SentDate WHERE MessageID = @MessageID", connection))
                    {
                        command.Parameters.AddWithValue("@MessageID", messageId);
                        command.Parameters.AddWithValue("@SentDate", DateTime.Now);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error updating message sent status for MessageID: {messageId}");
            }
        }

        private static async Task CreateArticulationLogAsync(int messageId)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("INSERT INTO ArticulationLogs (MessageID, CreatedDate, LogType) VALUES (@MessageID, @CreatedDate, 'EmailSent')", connection))
                    {
                        command.Parameters.AddWithValue("@MessageID", messageId);
                        command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error creating articulation log for MessageID: {messageId}");
            }
        }

        private static int GetOrderStageByEmail(string userEmail)
        {
            try
            {
                using (var connection = new SqlConnection(dbConnectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand("SELECT ISNULL(OrderStage, 0) FROM Users WHERE Email = @Email", connection))
                    {
                        command.Parameters.AddWithValue("@Email", userEmail);
                        var result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, $"Error getting order stage for email: {userEmail}");
                return 0;
            }
        }

        public static async Task<int> ProcessEmailsFromCLI(string[] args)
        {
            try
            {
                Logger.LogDebug("Starting CLI email processing...");

                if (args.Length > 0)
                {
                    if (args[0].Equals("--help", StringComparison.OrdinalIgnoreCase) ||
                        args[0].Equals("-h", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Usage: EmailProcessor.exe [options]");
                        Console.WriteLine("Options:");
                        Console.WriteLine("  --college-id <id>  Process emails for specific college");
                        Console.WriteLine("  --help, -h         Show this help message");
                        return 0;
                    }

                    if (args[0].Equals("--college-id", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
                    {
                        if (int.TryParse(args[1], out int collegeId))
                        {
                            Logger.LogDebug($"Processing emails for specific College ID: {collegeId}");
                            return await ProcessEmailsForCollege(collegeId);
                        }
                        else
                        {
                            Console.WriteLine("Error: Invalid college ID format");
                            return -1;
                        }
                    }
                }

                return await ProcessPendingEmailsBackground();
            }
            catch (Exception ex)
            {
                Logger.LogExceptionManual(ex, "Error in CLI email processing");
                Console.WriteLine($"Error: {ex.Message}");
                return -1;
            }
        }

    }







    public class NotificacionEventArgs : EventArgs
    {
        public string Titulo { get; set; }
        public string Mensaje { get; set; }

        public NotificacionEventArgs(string titulo, string mensaje)
        {
            Titulo = titulo;
            Mensaje = mensaje;
        }
    }
    class CreditRecommendation
    {

        public static string GetNumberLink(string cadena, string urlhr)
        {
            string[] partes = cadena.Split(new string[] { "<b><u>", "</u></b>" }, StringSplitOptions.None);
            string parte1 = partes[0];
            string parte2 = partes[1];
            string parte3 = partes[2];
            return parte1 + "<b><a href='" + urlhr + "'>" + parte2 + "</a></b>" + parte3;
        }

        private static string GetCourses(int cpi)
        {
            //int cpi = 0;
            string courses2 = "";

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    //cmd.CommandText = $"select CPA.PackageId from Articulation a inner join CriteriaPackageArticulation CPA ON a.id = CPA.ArticulationId WHERE a.id = {id_articulaction}";
                    //cpi = (int)cmd.ExecuteScalar();

                    SqlCommand command = new SqlCommand("GetCriteriaPackage", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CriteriaPackageID", cpi);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    courses2 = (string)reader["Course2"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return courses2;
        }

        public static string GetArticulations(string msgrecipient, int collegeid, int message_id, string action_taken, string articulations, string username, string password, string subject, string db_connection, bool tookaction, int cpi)
        {
            string ArticulationList = "";
            string style_button = "text-align:center; display:flex;justify-content:center;color:#000;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
            string style_button_grey = "text-align:center;display:flex;color:#f8f8f8;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
            string style_cell = "padding:5px; color:#000;";
            //string host = "http://localhost:49573";
            //string host = "https://maptrainingplatformv2.azurewebsites.net/";

            string host = GlobalUtil.GetDatabaseSetting("SiteName");
            //string host = "https://militaryarticulationplatformweb.azurewebsites.net/";
            //string url = $"{host}modules/Notifications/Confirm_o.aspx";
            string url = $"{host}/modules/Notifications/EmailAccess_o.aspx";
            //string url = $"{host}/modules/security/Login.aspx";

            string url_parameters = $"&MessageID={Security.Encrypt(message_id.ToString())}&AceID={Security.Encrypt(username)}&TeamRevd={Security.Encrypt(password)}&ActionTaken={Security.Encrypt(action_taken)}";

            int messageID = 0;
            int cpID = 0;
            string criteria_text = "";
            string sql_2 = "";
            string courses = "";


            using (SqlConnection connection = new SqlConnection(db_connection))
            {
                connection.Open();

                //sql_2 = $"SELECT m.MessageID, m.CriteriaPackageID, cp.Criteria FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON M.ToUserID = u2.UserID JOIN ROLES S ON u1.RoleID = S.RoleID LEFT OUTER JOIN CriteriaPackage CP ON m.CriteriaPackageID = CP.Id JOIN Stages S2 ON U2.RoleID = S2.RoleId WHERE u2.CollegeID = {collegeid} and m.Articulations = '{articulations}' And m.tookaction = 1 AND (Criteria is not null) AND  (m.CriteriaPackageId <>0 OR m.CriteriaPackageId is not null) AND cast(M.Received as date) >= cast(dbo.ReturnPSTDate(GETDATE() - 0) as date)";

                sql_2 = $"SELECT m.MessageID, m.CriteriaPackageID, cp.Criteria, m.* FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON M.ToUserID = u2.UserID JOIN ROLES S ON u1.RoleID = S.RoleID LEFT OUTER JOIN CriteriaPackage CP ON m.CriteriaPackageID = CP.Id JOIN Stages S2 ON U2.RoleID = S2.RoleId WHERE u1.CollegeID = {collegeid} and m.Articulations = '{articulations}' And m.tookaction = 0 AND (Criteria is not null) AND  (m.CriteriaPackageId <>0 OR m.CriteriaPackageId is not null) AND (m.IsSent = 0 OR m.IsSent is null) AND cast(M.Received as date) >= cast(dbo.ReturnPSTDate(GETDATE() - 0) as date)";

                using (SqlCommand command_2 = new SqlCommand(sql_2, connection))
                {
                    SqlDataReader reader_2 = command_2.ExecuteReader();
                    if (reader_2.HasRows)
                    {
                        while (reader_2.Read())
                        {
                            messageID = (int)reader_2["MessageID"];
                            cpID = (int)reader_2["CriteriaPackageID"];
                            criteria_text = (string)reader_2["Criteria"];
                        }

                    }
                    reader_2.Close();
                }

                //    sql_2 = $"select distinct aa.id, concat(s.subject, '-', c.course_number, ' ', course_title, ' ', u.unit, ' Unit(s)') 'Course', ISNULL(STUFF((SELECT ',' + Criteria FROM ACEExhibitCriteria a join Articulation b on a.CriteriaID = b.CriteriaID where b.id = aa.id FOR XML PATH('')), 1, 1, ''),'') CreditRecommendations, concat(aa.AceID, ' ', FORMAT(aa.TeamRevd, 'MM/dd/yyyy '), ' ', aa.Title) Exhibit from articulation aa join Course_IssuedForm c on aa.outline_id = c.outline_id join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id where aa.id in ( select value from dbo.fn_Split('{articulations}',',') )";
                string sql = $"select count(aa.id) as total, concat(s.subject, '-', c.course_number, ' ', course_title, ' ', u.unit, ' Unit(s)') 'Course', isnull((SELECT distinct Criteria FROM ACEExhibitCriteria a join Articulation b on a.CriteriaID = b.CriteriaID where b.id in (select value from dbo.fn_Split('{articulations}', ',') )), '') CreditRecommendations, concat('This credit recommendation occurs in <b><u>', count(aa.id), '</u></b> Exhibit(s) course(s)') Exhibit from articulation aa join Course_IssuedForm c on aa.outline_id = c.outline_id join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id where aa.id in (select value from dbo.fn_Split('{articulations}', ',') ) group by s.subject, c.course_number, course_title, u.unit";


                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    SqlDataReader reader = command.ExecuteReader();
                    //ArticulationList += $"<h3><b style='color:#000;'>{subject}</b></h3>";
                    while (reader.Read())
                    {

                        //ArticulationList += $"<label><b>{(string)reader["Course"]}</b></label>";
                        ArticulationList += "<table class='styled-table' width='100%'><tbody>";
                        //ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:#76D7C4;{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"{url_parameters}'>Approve</a><a style='background-color:#F7DC6F;{style_button}' href='{url}?Action=" + Security.Encrypt("Return") + $"{url_parameters}'>Return</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"{url_parameters}'>Deny</a></div></td>";

                        string urlhref = url + $"?Action=" + Security.Encrypt("View") + $"&Criteria={Security.Encrypt(criteria_text)}&CriteriaPackageID={Security.Encrypt(cpID.ToString())}" + $"{url_parameters}";

                        if (tookaction)
                        {
                            string style_gray = "#B2B2B2";
                            ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='15%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:#76D7C4;{style_button}' href='javascript:;'>Approve</a><a style='background-color:#F5B7B1;{style_button_grey}' href='javascript:;'>Deny</a></div></td>";
                        }
                        else
                        {
                            string style_gray = "#76D7C4";
                            ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='15%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:{style_gray};{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"&Criteria={Security.Encrypt(criteria_text)}&CriteriaPackageID={Security.Encrypt(cpID.ToString())}" + $"{url_parameters}'>Approve</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"&Criteria={Security.Encrypt(criteria_text)}&CriteriaPackageID={Security.Encrypt(cpID.ToString())}" + $"{url_parameters}'>Deny</a></div></td>";
                        }



                        string occur = (string)reader["Exhibit"];
                        string numLink = GetNumberLink(occur, urlhref);

                        courses = GetCourses(cpi);

                        //ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{(string)reader["CreditRecommendations"]}</td>";
                        ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{courses}</td>";
                        ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{(string)reader["CreditRecommendations"]}</td>";
                        //ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{numLink}</td>";
                        //ArticulationList += $"<td width='10%' style='{style_cell}'><a href='{urlhref}' style='{style_button}'>View Exhibits</a></td>";
                        ArticulationList += $"<td width='10%' style='{style_cell}'><a href='{urlhref}' style='width:80px;{style_button}'>View Details</a></td>";


                        ArticulationList += $"<td width='10%' style='{style_cell}'>" + $"<label for='txtMsgRecipient'><b>Message from Sender:</b></label>" + $"<div style='color: #000; border: none; width: 300px;'>" + $"{msgrecipient.Replace("<br />", " ")}" + $"</div>" + $"</td></tr>";

                        ArticulationList += "</tbody></table>";


                    }
                }
            }
            return ArticulationList;
        }
        public static string GetPackage(string msgrecipient, int criteria_package_id, int message_id, string action_taken, string username, string password, string subject, string db_connection, bool tookaction)
        {
            string CriteriaPackage = "";
            string style_button = "text-align:center;display:flex;color:#000;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
            string style_link = "text-align:center;display:flex;color:#203864;font-size:13px !important;margin:3px;padding:8px;text-decoration:underline;font-weight:700;border-radius:5px;cursor:pointer;";
            string style_button_grey = "text-align:center;display:flex;color:#f8f8f8;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
            string style_cell = "padding:5px; color:#000;";
            //string host = "http://localhost:49573";
            //string host = "https://maptrainingplatformv2.azurewebsites.net/";
            //string host = "https://militaryarticulationplatformweb.azurewebsites.net/";
            string host = GlobalUtil.GetDatabaseSetting("SiteName");

            //string url = $"{host}modules/Notifications/Confirm_o.aspx";
            string url = $"{host}/modules/Notifications/EmailAccess_o.aspx";
            //string url = $"{host}/modules/security/Login.aspx";

            //string url = $"{host}modules/popups/AssignOccupationArticulation.aspx";
            string url_parameters = $"&MessageID={Security.Encrypt(message_id.ToString())}&AceID={Security.Encrypt(username)}&TeamRevd={Security.Encrypt(password)}&ActionTaken={Security.Encrypt(action_taken)}";


            using (SqlConnection connection = new SqlConnection(db_connection))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("GetCriteriaPackage", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("CriteriaPackageID", criteria_package_id);
                SqlDataReader reader = command.ExecuteReader();
                //CriteriaPackage += $"<h3><b style='color:#000;'>{subject}</b></h3>";

                while (reader.Read())
                {
                    string encryptedCriteria = Security.Encrypt(reader.GetString(0));
                    CriteriaPackage += "<table class='styled-table' width='100%'><tbody>";

                    if (tookaction)
                    {
                        string style_gray = "#B2B2B2";
                        CriteriaPackage += $"<tr style='background-color:#F7F7F7;'><td width='15%' style='{style_cell}'><div style='display:flex;'><a style='background-color:{style_gray};{style_button_grey}' href='javascript:;'>Approve</a><a style='background-color:{style_gray};{style_button_grey}' href='javascript:;'>Deny</a></div></td>";
                    }
                    else
                    {
                        string style_gray = "#76D7C4";

                        CriteriaPackage += $"<tr style='background-color:#F7F7F7;'><td width='15%' style='{style_cell}'><div style='display:flex;'><a style='background-color:{style_gray};{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}'>Approve</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}'>Deny</a></div></td>";
                    }

                    CriteriaPackage += $"<td width='20%' style='{style_cell}'>{(string)reader["Course2"]}</td>";
                    CriteriaPackage += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{(string)reader["Criteria"]}</td>";

                    string occur = (string)reader["Ocurrences"];
                    //string urlhref = $"{host}/modules/Notifications/Exhibits.aspx?Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}";
                    string urlhref = $"{host}/modules/Notifications/EmailAccess_o.aspx?Action=" + Security.Encrypt("ViewExhi") + $"&Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}" + $"{url_parameters}";

                    //string numLink = GetNumberLink(occur, urlhref);
                    //CriteriaPackage += $"<td width='30%' style='{style_cell}'>{numLink}</td>";

                    //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{host}modules/Notifications/Exhibits.aspx?Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}' style='{style_link}'>View Exhibit</a></td>";

                    //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{urlhref}' style='{style_link}'>View Exhibit</a></td>";

                    //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{url}?Action=" + Security.Encrypt("View") + $"{url_parameters}' style='{style_link}'>View Details</a></td></tr>";

                    CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{url}?Action=" + Security.Encrypt("View") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}' style='{style_link}'>View Details</a></td>";

                    //CriteriaPackage += $"<td width='10%' style='{style_cell}'>" + $"<label for='txtMsgRecipient'><b>Message from Sender:</b></label>" + $"<textarea name='txtMsgRecipient' readonly disabled style='color: #000; border: none; width: 300px; resize: none !important; user-select: none; -webkit-user-select: none; -moz-user-select: none; -ms-user-select: none;' rows='4'>" + $"{msgrecipient.Replace("<br />", " ")}" + $"</textarea>" + $"</td></tr>";

                    CriteriaPackage += $"<td width='10%' style='{style_cell}'>" + $"<label for='txtMsgRecipient'><b>Message from Sender:</b></label>" + $"<div style='color: #000; border: none; width: 300px;'>" + $"{msgrecipient.Replace("<br />", " ")}" + $"</div>" + $"</td></tr>";

                    //CriteriaPackage += $"<td width='10%' style='{style_cell}'><input type='text' name='txtMsgRecipient' style='font-size:12px; color: #2233AA; background-color: #CCC; width: 200px; pointer-events: none; user-select: none;' value='{msgrecipient.Replace("<br />", " ")}' readonly disabled></td></tr>";

                    CriteriaPackage += "</tbody></table>";

                }
                reader.Close();

            }
            return CriteriaPackage;
        }

        private class Security
        {
            public static string Encrypt(string clearText)
            {
                string encryptionKey = "MAKV2SPBNI99212";
                return Common.infrastructure.Security.Encrypt(clearText, encryptionKey);
            }
        }

    }

}