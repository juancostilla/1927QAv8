using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Data;

namespace ems_app.modules.popups
{
    public partial class CreateArticulation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    // Debug logging for troubleshooting
                    System.Diagnostics.Debug.WriteLine("CreateArticulation Page_Load started");

                    // Validate session variables
                    var collegeId = Session["CollegeID"]?.ToString();
                    var userId = Session["UserID"]?.ToString();

                    if (string.IsNullOrEmpty(collegeId) || collegeId == "0")
                    {
                        System.Diagnostics.Debug.WriteLine("WARNING: CollegeID is missing or invalid");
                        rnMessage.Text = "Session expired. Please log in again.";
                        rnMessage.Show();
                        return;
                    }

                    if (string.IsNullOrEmpty(userId) || userId == "0")
                    {
                        System.Diagnostics.Debug.WriteLine("WARNING: UserID is missing or invalid");
                        rnMessage.Text = "Session expired. Please log in again.";
                        rnMessage.Show();
                        return;
                    }

                    // Set session values with validation
                    hvCollegeID.Value = collegeId;
                    hvUserID.Value = userId;

                    System.Diagnostics.Debug.WriteLine($"Session values set - CollegeID: {collegeId}, UserID: {userId}");

                    // Validate required query parameters
                    var aceId = Request["AceID"];
                    var teamRevd = Request["TeamRevd"];

                    if (string.IsNullOrEmpty(aceId) || string.IsNullOrEmpty(teamRevd))
                    {
                        System.Diagnostics.Debug.WriteLine($"WARNING: Missing required parameters - AceID: {aceId}, TeamRevd: {teamRevd}");
                        rnMessage.Text = "Missing required parameters. Please try opening the dialog again.";
                        rnMessage.Show();
                        return;
                    }

                    System.Diagnostics.Debug.WriteLine($"Query parameters - AceID: {aceId}, TeamRevd: {teamRevd}");

                    // Check user roles for access using union-of-roles model
                    var userRoles = Session["UserRoles"] as List<string>;
                    if (userRoles == null)
                    {
                        System.Diagnostics.Debug.WriteLine("WARNING: UserRoles not found in session");
                        userRoles = new List<string>();
                    }

                    // CRITICAL FIX: Check if user has Initiator role or roles that can act as Initiator
                    bool canCreateArticulation = userRoles.Contains("Initiator") || userRoles.Contains("Ambassador") || userRoles.Contains("Superuser");
                    if (!canCreateArticulation)
                    {
                        System.Diagnostics.Debug.WriteLine($"WARNING: User does not have permission to create articulations. Roles: {(userRoles != null ? string.Join(", ", userRoles) : "null")}");
                        rnMessage.Text = "You do not have permission to create articulations. Only users with the Initiator role can create articulations.";
                        rnMessage.Show();
                        return;
                    }

                    System.Diagnostics.Debug.WriteLine($"User has Initiator role access. Roles: {string.Join(", ", userRoles)}");

                    // Handle OutlineID parameter with null checking
                    var outlineId = Request["OutlineID"];
                    if (!string.IsNullOrEmpty(outlineId) && outlineId != "0")
                    {
                        hvOutlineID.Value = outlineId;
                        rcbCourses.SelectedValue = outlineId;
                        System.Diagnostics.Debug.WriteLine($"OutlineID set: {outlineId}");
                    }

                    // Handle AreaCredit parameter
                    if (Request["AreaCredit"] != null)
                    {
                        System.Diagnostics.Debug.WriteLine("AreaCredit parameter detected, configuring for area credits");
                        sqlCourses.SelectParameters["CourseType"].DefaultValue = "2";
                        sqlCourses.DataBind();
                        rcbCourses.Label = "Area Credit : ";
                        rcbCourses.EmptyMessage = "Select Area Credit...";
                        rcbCourses.DataBind();
                        pnlDisclaimer.Visible = true;
                    }

                    // Force data binding to ensure controls are populated
                    try
                    {
                        sqlCourses.DataBind();
                        rcbCourses.DataBind();
                        System.Diagnostics.Debug.WriteLine("Data binding completed successfully");
                    }
                    catch (Exception dbEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"ERROR during data binding: {dbEx.Message}");
                        rnMessage.Text = "Error loading course data. Please check your database connection.";
                        rnMessage.Show();
                        return;
                    }

                    System.Diagnostics.Debug.WriteLine("CreateArticulation Page_Load completed successfully");
                }
                catch (Exception ex)
                {
                    // Enhanced error logging
                    System.Diagnostics.Debug.WriteLine($"ERROR in CreateArticulation Page_Load: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    rnMessage.Text = $"Error loading page: {ex.Message}. Please try again or contact support.";
                    rnMessage.Show();
                }
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
                {
                    // For popup windows, we need to handle this differently
                    if (Request.QueryString["popup"] != null || Request.UrlReferrer?.AbsolutePath.Contains("popup") == true)
                    {
                        // Close popup and redirect parent window
                        Response.Write("<script>if(window.parent){window.parent.location.href='/modules/security/Login.aspx';}else{window.location.href='/modules/security/Login.aspx';}</script>");
                        Response.End();
                    }
                    else
                    {
                        SessionManager.SignOutAndGoToLoginPage();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in CreateArticulation Page_Init: {ex.Message}");
                // Fallback - redirect to login
                Response.Redirect("~/modules/security/Login.aspx");
            }
        }
        protected void rbCreate_Click(object sender, EventArgs e)
        {
            try
            {
                // CRITICAL FIX: Check if user has Initiator role using union-of-roles model
                var userRoles = Session["UserRoles"] as List<string>;
                var userId = Session["UserID"];

                bool canCreateArticulation = userRoles != null && (userRoles.Contains("Initiator") || userRoles.Contains("Ambassador") || userRoles.Contains("Superuser"));
                if (userId == null || !canCreateArticulation)
                {
                    rnMessage.Text = "You do not have permission to create articulations. Only users with the Initiator role can create articulations.";
                    rnMessage.Show();
                    return;
                }

                // Validate required parameters
                if (string.IsNullOrEmpty(rcbCourses.SelectedValue) || rcbCourses.SelectedValue == "0")
                {
                    rnMessage.Text = "Please select a course.";
                    rnMessage.Show();
                    return;
                }

                var aceId = Request["AceID"];
                var teamRevd = Request["TeamRevd"];
                var title = Request["Title"];
                var articulationType = Request["ArticulationType"];
                var sourceId = Request["SourceID"];

                if (string.IsNullOrEmpty(aceId) || string.IsNullOrEmpty(teamRevd) ||
                    string.IsNullOrEmpty(articulationType) || string.IsNullOrEmpty(sourceId))
                {
                    rnMessage.Text = "Missing required parameters. Please try again.";
                    rnMessage.Show();
                    return;
                }

                int articulation_id = 0;
                int exhibit = 99;
                string outline = hvOutlineID.Value == String.Empty ? rcbCourses.SelectedValue : hvOutlineID.Value;

                DateTime teamRevdDate;
                if (!DateTime.TryParse(teamRevd, out teamRevdDate))
                {
                    rnMessage.Text = "Invalid date format. Please try again.";
                    rnMessage.Show();
                    return;
                }

                var articulationExists = Controllers.Articulation.CheckArticulationExists(Convert.ToInt32(outline), aceId, teamRevdDate);
                if (articulationExists == 0)
                {
                    // Handle exhibit ID
                    if (Session["AceExhibitID"] != null && !string.IsNullOrEmpty(Session["AceExhibitID"].ToString()))
                    {
                        if (int.TryParse(Session["AceExhibitID"].ToString(), out int exhibitId))
                        {
                            exhibit = exhibitId;
                        }
                    }

                    // CRITICAL FIX: Log the action as Initiator role for audit purposes
                    LogArticulationCreationAction(Convert.ToInt32(hvUserID.Value), "create", $"Articulation for {title ?? "Unknown"}");

                    // Get criteria and criteriaID with null checking
                    var criteria = Session["Criteria"]?.ToString() ?? "";
                    var criteriaId = Session["CriteriaID"]?.ToString() ?? "";

                    articulation_id = Controllers.Articulation.AddArticulation(
                        Convert.ToInt32(rcbCourses.SelectedValue),
                        aceId,
                        teamRevdDate,
                        title ?? "",
                        "", "", "", "",
                        Convert.ToInt32(articulationType),
                        Convert.ToInt32(hvUserID.Value),
                        Convert.ToInt32(hvCollegeID.Value),
                        false,
                        Convert.ToInt32(sourceId),
                        false,
                        exhibit,
                        criteria,
                        criteriaId);

                    rnMessage.Text = "Articulation has been created successfully.";
                    rnMessage.Show();
                    ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModal();", true);
                }
                else
                {
                    rnMessage.Text = "Articulation already exists for this course and exhibit.";
                    rnMessage.Show();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in CreateArticulation rbCreate_Click: {ex.Message}");
                rnMessage.Text = $"Error creating articulation: {ex.Message}";
                rnMessage.Show();
            }
        }

        /// <summary>
        /// CRITICAL FIX: Logs articulation creation actions with Initiator role
        /// This ensures all creation actions are logged as Initiator regardless of user's active role
        /// </summary>
        private void LogArticulationCreationAction(int userId, string action, string details)
        {
            try
            {
                var collegeId = Convert.ToInt32(Session["CollegeID"]);
                var userRoles = Session["UserRoles"] as List<string>;
                
                // CRITICAL FIX: Always log creation actions as Initiator role
                var initiatorRoleId = GetInitiatorRoleId(userId, collegeId);
                
                // Store the Initiator role ID in session for ArticulationLog table usage
                Session["ArticulationActionRoleID"] = initiatorRoleId;
                Session["CurrentActiveRoleID"] = initiatorRoleId;
                Session["CurrentActiveRoleName"] = "Initiator";
                
                System.Diagnostics.Debug.WriteLine($"ARTICULATION_CREATION_LOG: Action '{action}' by user {userId} logged with Initiator role (ID: {initiatorRoleId}): {details}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error logging articulation creation action: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the Initiator role ID for logging purposes
        /// </summary>
        private int GetInitiatorRoleId(int userId, int collegeId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                var cmd = new SqlCommand(@"SELECT TOP 1 r.RoleID FROM ROLES r WHERE r.RoleName = 'Initiator' AND r.CollegeID = @CollegeID", connection);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                connection.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}