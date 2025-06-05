using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Controllers;

namespace ems_app.modules.popups
{
    public partial class ShowACECourseDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                string AceID = Request["AceID"];
                string TeamRevd = Request["TeamRevd"];
                string criteria = Request["creditRecomend"];

                string teamRevdString = Request["TeamRevd"];
                DateTime date = DateTime.Parse(teamRevdString);
                string formattedDate = date.ToString("yyyy-MM-dd HH:mm:ss");
                string htmlContent = GetExhibitDisplay(AceID, formattedDate);

                string oldTitle = "Ace Id:";
                string newTitle = "Id:";

                string fcr01 = "";
                string fcr02 = "";

                string updatedHtmlContent = htmlContent.Replace(oldTitle, newTitle);
                updatedHtmlContent = updatedHtmlContent.Replace("credit-rec", "creditREC");

                int splitIndex = criteria.IndexOf("in");

                if (splitIndex != -1)
                {
                    string firstPart = criteria.Substring(0, splitIndex).Trim();
                    string secondPart = criteria.Substring(splitIndex + 2).Trim();

                    int foundCR = updatedHtmlContent.IndexOf(secondPart.ToLower());

                    if (foundCR != -1)
                    {
                        fcr01 = secondPart;
                        fcr02 = "<span class=\"credit-rec\">" + fcr01 + "</span>";
                        updatedHtmlContent = updatedHtmlContent.Replace(fcr01, fcr02);
                        string lineToReplace = updatedHtmlContent.Substring(foundCR-220).Trim();
                        string textToReplace = lineToReplace.Substring( 0, lineToReplace.IndexOf(secondPart.ToLower()) ).Trim();
                        string textToReplace2 = textToReplace.Replace("creditREC", "credit-rec");
                        updatedHtmlContent = updatedHtmlContent.Replace(textToReplace, textToReplace2);
                    }

                }

                Label2.Text = updatedHtmlContent;

                //string htmlcontentlocation = GetLocation(AceID, formattedDate);
                //Label8.Text = htmlcontentlocation;

                if (Request.QueryString["AdvancedSearch"] != null)
                {
                    Session["SelectedCourseTitle"] = string.Join(" ", Request.QueryString["AdvancedSearch"].ToString());
                } else
                {
                    Session["SelectedCourseTitle"] = string.Join(" ", Request.QueryString["Title"].ToString());
                }
                hfAdvancedSearch.Value = Session["SelectedCourseTitle"].ToString();
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }

        private static string GetExhibitDisplay(string aceid, string teamRevD)
        {
            string exhibitDisplay = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("GetACEInformation", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("AceID", aceid);
                    command.Parameters.AddWithValue("TeamRevd", teamRevD);
                    command.Parameters.AddWithValue("StartDate", "");
                    command.Parameters.AddWithValue("EndDate", "");
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read()) {
                        exhibitDisplay = (string)reader["ExhibitDisplay"];
                    }
                    
                }
                finally
                {
                    connection.Close();
                }
            }
            return exhibitDisplay;
        }

        private static string GetLocation(string aceid, string teamRevD)
        {
            string result = "";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string firstQuery = $"select distinct  Location  from AceExhibitLocation ac WHERE ac.AceID = '{aceid}' and ac.TeamRevd = '{teamRevD}' and ac.EndDate = (select max(EndDate) from AceExhibitLocation WHERE  AceID = '{aceid}' and TeamRevd = '{teamRevD}' group by AceID, TeamRevd)";
                SqlCommand command = new SqlCommand(firstQuery, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = result + (string)reader["Location"] + " <br> ";
                    }
                }
                reader.Close();
            }
            return result;
        }

        //select Recommendation, LearningOutcome  from ACEExhibitRecommendation ac WHERE ac.AceID = @AceID and ac.TeamRevd = @TeamRevd

    }
}