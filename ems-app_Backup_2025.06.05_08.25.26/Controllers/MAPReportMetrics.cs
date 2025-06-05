using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using ems_app.Common.infrastructure;
using static ems_app.Controllers.User.UserData;

namespace ems_app.Controllers
{
    public class MAPReportMetrics
    {
        public class MAPReportSummaryMetrics
        {
            // AVERAGE TIME TO APPLIED CREDITS
            public int TotalStudentUploadedToMap { get; set; }
            public int AvgAppliedCreditsDays { get; set; }

            // ARTICULATION IN PROCESS
            public int TotalApprovedArticulationsSingleCollege { get; set; }
            public int TotalDeniedArticulationsSingleCollege { get; set; }
            public int TotalPendingArticulationsSingleCollege { get; set; }
            public int TotalImplementedArticulationsSingleCollege { get; set; }
            public int TotalApprovedArticulationsSisterCollege { get; set; }
            public int TotalDeniedArticulationsSisterCollege { get; set; }
            public int TotalPendingArticulationsSisterCollege { get; set; }
            public int TotalImplementedArticulationsSisterCollege { get; set; }
            public int TotalArticulations { get; set; }

            // STUDENT INTAKE MODULE
            public int TotalStudentsMAPFilterableMilitaryCPL { get; set; }
            public string CollegeWithHighestStudent { get; set; }
            public int TotalAppliedCredits { get; set; }

            public int TotalStudentUploadedbyManually { get; set; }
            public int TotalStudentUploadedbyBatch { get; set; }
            public int TotalStudentUploadedbyPublic { get; set; }

            // EMAIL METRICS
            public int TotalemailsSent { get; set; }
            public int TotalFailedEmails { get; set; }
        }

        public class CPLStatusLifecycle
        {
            public string StatusLifecycleProcess { get; set; }
            public int StudentCount { get; set; }
        }

        public class StudentAddedByPeriod
        {
            public string PeriodType { get; set; }
            public string PeriodValue { get; set; }
            public int StudentCount { get; set; }
        }

        public class EmailSentByUser
        {
            public int UserID { get; set; }
            public string UserName { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string RoleName { get; set; }
            public int TotalEmailSent { get; set; }
        }

        public class MAPReportDetailedMetrics
        {
            public List<CPLStatusLifecycle> CPLStatusLifecycles { get; set; } = new List<CPLStatusLifecycle>();
            public List<StudentAddedByPeriod> StudentsAddedByPeriod { get; set; } = new List<StudentAddedByPeriod>();
            public List<EmailSentByUser> EmailsSentByUsers { get; set; } = new List<EmailSentByUser>();

        }


        public static T GetSafeValue<T>(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
            {
                return default(T);
            }

            object value = reader.GetValue(ordinal);

            if (typeof(T) == typeof(DateTime?))
            {
                return (T)(object)((DateTime?)value);
            }

            return (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
        }

        public static MAPReportSummaryMetrics GetMAPReportSummaryMetrics(int collegeID)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_GetMAPReportSummaryMetrics", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CollegeID", collegeID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapMAPReportSummaryMetrics(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in GetMAPReportSummaryMetrics: {ex.Message}");
                        throw;
                    }
                }
            }
            return null;
        }

        public static MAPReportSummaryMetrics MapMAPReportSummaryMetrics(SqlDataReader reader)
        {
            return new MAPReportSummaryMetrics
            {
                // AVERAGE TIME TO APPLIED CREDITS
                TotalStudentUploadedToMap = GetSafeValue<int>(reader, "TotalStudentUploadedToMap"),
                AvgAppliedCreditsDays = GetSafeValue<int>(reader, "AvgAppliedCreditsDays"),

                // ARTICULATION IN PROCESS
                TotalApprovedArticulationsSingleCollege = GetSafeValue<int>(reader, "TotalApprovedArticulationsSingleCollege"),
                TotalDeniedArticulationsSingleCollege = GetSafeValue<int>(reader, "TotalDeniedArticulationsSingleCollege"),
                TotalPendingArticulationsSingleCollege = GetSafeValue<int>(reader, "TotalPendingArticulationsSingleCollege"),
                TotalImplementedArticulationsSingleCollege = GetSafeValue<int>(reader, "TotalImplementedArticulationsSingleCollege"),
                TotalApprovedArticulationsSisterCollege = GetSafeValue<int>(reader, "TotalApprovedArticulationsSisterCollege"),
                TotalDeniedArticulationsSisterCollege = GetSafeValue<int>(reader, "TotalDeniedArticulationsSisterCollege"),
                TotalPendingArticulationsSisterCollege = GetSafeValue<int>(reader, "TotalPendingArticulationsSisterCollege"),
                TotalImplementedArticulationsSisterCollege = GetSafeValue<int>(reader, "TotalImplementedArticulationsSisterCollege"),
                TotalArticulations = GetSafeValue<int>(reader, "TotalArticulations"),

                // STUDENT INTAKE MODULE
                TotalStudentsMAPFilterableMilitaryCPL = GetSafeValue<int>(reader, "TotalStudentsMAPFilterableMilitaryCPL"),
                CollegeWithHighestStudent = GetSafeValue<string>(reader, "CollegeWithHighestStudent"),
                TotalAppliedCredits = GetSafeValue<int>(reader, "TotalAppliedCredits"),

                TotalStudentUploadedbyManually = GetSafeValue<int>(reader, "TotalStudentUploadedbyManually"),
                TotalStudentUploadedbyBatch = GetSafeValue<int>(reader, "TotalStudentUploadedbyBatch"),
                TotalStudentUploadedbyPublic = GetSafeValue<int>(reader, "TotalStudentUploadedbyPublic"),

                // EMAIL METRICS
                TotalemailsSent = GetSafeValue<int>(reader, "TotalemailsSent"),
                TotalFailedEmails = GetSafeValue<int>(reader, "TotalFailedEmails")
            };
        }

        public static MAPReportDetailedMetrics GetMAPReportDetailedMetrics(int collegeID)
        {
            var result = new MAPReportDetailedMetrics();

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_GetMAPReportDetailedMetrics", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CollegeID", collegeID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // 1. CPL Status Lifecycle
                        while (reader.Read())
                        {
                            result.CPLStatusLifecycles.Add(new CPLStatusLifecycle
                            {
                                StatusLifecycleProcess = GetSafeValue<string>(reader, "StatusLifecycleProcess"),
                                StudentCount = GetSafeValue<int>(reader, "StudentCount")
                            });
                        }

                        // 2. Students Added by Period
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                result.StudentsAddedByPeriod.Add(new StudentAddedByPeriod
                                {
                                    PeriodType = GetSafeValue<string>(reader, "PeriodType"),
                                    PeriodValue = GetSafeValue<string>(reader, "PeriodValue"),
                                    StudentCount = GetSafeValue<int>(reader, "StudentCount")
                                });
                            }
                        }

                        // 3. Emails Sent By Users
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                result.EmailsSentByUsers.Add(new EmailSentByUser
                                {
                                    UserID = GetSafeValue<int>(reader, "UserID"),
                                    UserName = GetSafeValue<string>(reader, "UserName"),
                                    FirstName = GetSafeValue<string>(reader, "FirstName"),
                                    LastName = GetSafeValue<string>(reader, "LastName"),
                                    Email = GetSafeValue<string>(reader, "Email"),
                                    RoleName = GetSafeValue<string>(reader, "RoleName"),
                                    TotalEmailSent = GetSafeValue<int>(reader, "TotalEmailSent")
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in GetMAPReportDetailedMetrics: {ex.Message}");
                    throw;
                }
            }

            return result;
        }

    }
}