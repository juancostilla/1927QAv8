using DocumentFormat.OpenXml.Presentation;
using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ems_app.modules.popups
{
    public partial class CreditRecommendations : System.Web.UI.Page
    {
        NORCODataContext db = new NORCODataContext();
        private int SourceVal = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // check for selected course url parameter; if passed in, use that to set course related session variables
                string selectedCourse = Request.QueryString["selectedCourse"];
                int selectedOutlineId;
                int.TryParse(selectedCourse, out selectedOutlineId);
                if (!string.IsNullOrEmpty(selectedCourse))
                {
                    Session["SelectedCourse"] = selectedCourse;
                    Session["SelectedCourseText"] = GetCourseDescription(selectedOutlineId);
                }
                else
                {
                    selectedCourse = Session["SelectedCourse"]?.ToString() ?? "";
                    int.TryParse(selectedCourse, out selectedOutlineId); 
                }

                hfSelectedCourse.Value = selectedCourse;
                rsInclude.Checked = true;
                Session["FirstTime"] = true;

                // Get Source from the query string
                string source = "";
                source = Request.QueryString["Source"];
                int SourceNum = Convert.ToInt32(Request.QueryString["ExhibitSourceID"]);

                if (SourceNum == 4)
                {
                    source = "MAP";
                }
                else if (SourceNum == 1)
                {
                    source = "ACE";
                }
                SourceVal = SourceNum;

                // Set the Include MAP Exhibits checkbox based on the source
                if (!string.IsNullOrEmpty(source) && source.ToUpper() == "MAP")
                {
                    rsInclude.Checked = true;  // Check the checkbox for MAP

                    // Manually trigger OnCheckedChanged event since it's not triggered automatically
                    rsInclude_CheckedChanged(rsInclude, EventArgs.Empty);
                }
                else
                {
                    if (!string.IsNullOrEmpty(source) && source.ToUpper() == "ACE")
                    {
                        rsInclude.Checked = false; // Uncheck the checkbox for ACE
                    }
                }

                // Check for the CreditRecommendation URL parameter
                string creditRecommendation = Request.QueryString["title"];
                if (!string.IsNullOrEmpty(creditRecommendation))
                {
                    Session["SelectedCriteria"] = creditRecommendation;
                    Session["SelectedCriteriaText"] = creditRecommendation;
                }

                // for the case where user creating articulation from homepage (course is already selected)
                if (selectedOutlineId != 0)
                {
                    // get subject id from course outline id to be passed in
                    int subject_id = GetSubjectIdFromOutlineId(selectedOutlineId);
                    rwArticulationPresubmission.NavigateUrl = $"ArticulationPresubmission.aspx?subjectIDs={subject_id}&outlineIDs={selectedOutlineId}";
                }
                hfSelectedCriteria.Value = Session["SelectedCriteria"] != null ? Session["SelectedCriteria"].ToString().Replace("|", ",") : string.Empty;
                hfAdvancedSarch.Value = Session["SelectedCriteria"] != null ? Session["SelectedCriteria"].ToString() : string.Empty;
                hfACECourseAdvancedSearch.Value = Session["SelectedCriteria"] != null ? Session["SelectedCriteria"].ToString() : string.Empty;
                //hfAceExhibitID.Value = Session["SelectedAceExhibitID"].ToString() ; //Added on 10/18/23 to use proper exhibit version number when highlighting in lightblue  ** PC **
                string selectedCourseText = Session["SelectedCourseText"] != null ? Session["SelectedCourseText"].ToString() : string.Empty;
                string[] courseTitleArr = selectedCourseText.Split(':');
                if (!courseTitleArr[courseTitleArr.Length - 1].Contains(" - "))
                    CheckCriteriaHaveArticulations();
                else
                    CheckCriteriaHaveArticulationsVariableUnits();
                rlExclude.Text += string.Format(" {0} years.", GlobalUtil.ReadSetting("ExcludeArticulationOverYears"));
                hfExcludeArticulationOverYears.Value = "200";
                toggleCourse();
                // Added on 03-13-23 to check for null value (coming from student intake where value will always be a single cr)
                Session["CreditRecommendationsCount"] = 1;
                if (Session["CreditRecommendationsCount"] != null)
                {
                    int count = 1;
                    int.TryParse(Session["CreditRecommendationsCount"].ToString(), out count);
                    string selectedCriteriaText = Session["SelectedCriteriaText"] != null ? Session["SelectedCriteriaText"].ToString() : string.Empty;
                    if (count > 1)
                    {
                        rlSelectedCRiteria.Text = $"Credit Recommendations : {selectedCriteriaText}";
                    }
                    else
                    {
                        rlSelectedCRiteria.Text = $"Credit Recommendation : {selectedCriteriaText}";
                    }
                }
                else
                {
                    Session["CreditRecommendationCount"] = 1;
                    Session["SelectedCriteriaText"] = Session["SelectedCriteria"] != null ? Session["SelectedCriteria"].ToString() : string.Empty;
                    rlSelectedCRiteria.Text = $"Credit Recommendation : {Session["SelectedCriteriaText"]}";
                }

                //GridTableViewRow row = new GridTableViewRow();

                //RadGrid1.row.AddNewRow();

                // Establecer el contenido de las celdas de la fila
                //row.Cells.Add(new GridTableCell(""));
                //row.Cells.Add(new GridTableCell(""));
                //row.Cells.Add(new GridTableCell(""));

                //ChildGridDetails.InsertTableRow(row, 0);

                if (Request["AreaCredit"] != null)
                {
                    sqlCourses.SelectParameters["CourseType"].DefaultValue = "2";
                    sqlCourses.DataBind();
                    rcbCourses.Label = "Area Credit : ";
                    rcbCourses.EmptyMessage = "Select Area Credit...";
                    rcbCourses.DataBind();
                    //pnlDisclaimer.Visible = true;
                }
                else
                {
                    sqlCourses.SelectParameters["CourseType"].DefaultValue = "1";
                }
                if (Session["RoleName"].ToString() == "Ambassador")
                {
                    var script = "function f(){$find(\"" + modalConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
            }
            else
            {
                int SourceNum = Convert.ToInt32(Request.QueryString["ExhibitSourceID"]);
                SourceVal = SourceNum;
                if (!(bool)Session["FirstTime"])
                {

                    string script2 = @"
                        function simulateHeaderCheckboxClick() {
                            var grid = $find('" + rgCreditRecommendations.ClientID + @"');
                            var detailTable = grid.get_detailTables()[0];

                            if (!detailTable) return;                                
                            var headerRow = detailTable.get_element().querySelector("".rgCheck"");
                            var headerCheckbox = headerRow.querySelector(""input[type='checkbox']"");
                            headerCheckbox.click(); 
                        }
                        Sys.Application.add_load(simulateHeaderCheckboxClick);";

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "simulateHeaderCheckboxClick", script2, true);
                }
            }
            // #1255 - wire up event handlers for events raised from ConfirmCreateArticulation user control
            ucConfirmCreateArticulation.UserConfirmed += new EventHandler(ucConfirmCreateArticulation_UserConfirmed);
            ucConfirmCreateArticulation.UserCancelled += new EventHandler(ucConfirmCreateArticulation_UserCancelled);

        }
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
        public void toggleCourse()
        {
            if (hfSelectedCourse.Value == "")
            {
                pnlSelectCourse.Visible = true;
                rcbCourses.SelectedValue = "";
            }
            else
            {
                pnlSelectCourse.Visible = false;
                rcbCourses.SelectedValue = hfSelectedCourse.Value;
            }
        }
        public void CheckCriteriaHaveArticulations()
        {
            pnlCriteriaPackage.Visible = false;
            string criteria = hfSelectedCriteria.Value;
            var values = !string.IsNullOrEmpty(criteria)
                ? criteria.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(v => v.Trim()).ToList()
                : new List<string>();
            if (values.Count > 0)
            {
                pnlCriteriaPackage.Visible = true;
                foreach (var value in values)
                {
                    var criteriaHasArticulations = Criteria.CheckCriteriaHasArticulations(hfSelectedCourse.Value, value, Convert.ToInt32(Session["CollegeID"]));
                    if (criteriaHasArticulations > 0)
                    {
                        HtmlGenericControl divAlert = new HtmlGenericControl("div");
                        divAlert.Attributes["class"] = "alert m-2 alert-info alert-dismissible fade show d-flex align-items-center justify-content-between";
                        divAlert.Attributes["role"] = "alert";

                        HtmlGenericControl p = new HtmlGenericControl("p");
                        p.InnerHtml = string.Format("<strong>{0} Articulations</strong> between <strong>{1}</strong> and {2} already exists.", criteriaHasArticulations.ToString(), string.Join("", Session["SelectedCourseText"].ToString()), value);
                        p.Attributes["class"] = "m-0";
                        divAlert.Controls.Add(p);

                        HtmlGenericControl button = new HtmlGenericControl("button");
                        button.Attributes["type"] = "button";
                        button.Attributes["class"] = "btn-close";
                        button.Attributes["data-bs-dismiss"] = "alert";
                        button.Attributes["aria-label"] = "Close";
                        divAlert.Controls.Add(button);

                        pnlCriteriaPackage.Controls.Add(divAlert);
                    }
                }
            }
        }

        public void CheckCriteriaHaveArticulationsVariableUnits()
        {
            string[] outline_ids_array = GetVariableCourseOutline(hfSelectedCourse.Value);

            pnlCriteriaPackage.Visible = false;
            string criteria = hfSelectedCriteria.Value;
            var values = !string.IsNullOrEmpty(criteria)
                ? criteria.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(v => v.Trim()).ToList()
                : new List<string>();
            if (values.Count > 0)
            {
                pnlCriteriaPackage.Visible = true;
                foreach (var value in values)
                {
                    foreach (var outline_id in outline_ids_array)
                    {
                        var criteriaHasArticulations = Criteria.CheckCriteriaHasArticulations(outline_id.Split('-')[0], value, Convert.ToInt32(Session["CollegeID"]));


                        if (criteriaHasArticulations > 0)
                        {
                            HtmlGenericControl divAlert = new HtmlGenericControl("div");
                            divAlert.Attributes["class"] = "alert m-2 alert-info alert-dismissible fade show d-flex align-items-center justify-content-between";
                            divAlert.Attributes["role"] = "alert";

                            HtmlGenericControl p = new HtmlGenericControl("p");
                            p.InnerHtml = string.Format("<strong>{0} Articulations</strong> between <strong>{1}</strong> and {2} already exists.", criteriaHasArticulations.ToString(), string.Join("", Session["SelectedCourseText"]).ToString().Split(new[] { "Units : " }, StringSplitOptions.None)[0] + "Units: " + outline_id.Split('-')[1], value);
                            p.Attributes["class"] = "m-0";
                            divAlert.Controls.Add(p);

                            HtmlGenericControl button = new HtmlGenericControl("button");
                            button.Attributes["type"] = "button";
                            button.Attributes["class"] = "btn-close";
                            button.Attributes["data-bs-dismiss"] = "alert";
                            button.Attributes["aria-label"] = "Close";
                            divAlert.Controls.Add(button);

                            pnlCriteriaPackage.Controls.Add(divAlert);
                        }
                    }



                }
            }
        }

        private void ResetForm()
        {
            rtbNotes.Text = "";
            tbSelectedItems.Text = "0";
        }

        private static int CheckArticulationExists(int outline_id, int exhibit_id, int criteria_id)
        {
            int exists = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckArticulationExist] ({outline_id},{exhibit_id},{criteria_id});";
                    exists = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }

        private static int CheckArticulationCriteriaExists(int outline_id, string ace_id, DateTime team_revd, string criteria)
        {
            int exists = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = string.Format("select [dbo].[CheckArticulationCriteriaExist] ({0},'{1}','{2}','{3}');", outline_id, ace_id, team_revd, criteria);
                    exists = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }

        protected void rbClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // #1255 - handle user confirmed event from ConfirmCreateArticulation user control
        protected void ucConfirmCreateArticulation_UserConfirmed(object sender, EventArgs e)
        {
            CreateArticulation();
        }

        // #1255 - handle user cancelled event from ConfirmCreateArticulation user control
        protected void ucConfirmCreateArticulation_UserCancelled(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "confirmCreateArticulationCancel", "closeWindowWithoutReload();", true);
        }

        private void CreateArticulation()
        {
            Dictionary<int, int> articulations = new Dictionary<int, int>();
            var outline_id = "";
            var articulation_id = 0;
            var subject = "";
            var units = 0.0;
            var course_number = "";
            var course_title = "";
            int package_id = 0;
            int total_courses = 0;
            bool auto_adopt = false;
            var file_name = "";
            var file_description = "";
            byte[] bytes = null;
            var criteria_package_id = 0;

            bool isArea = string.Equals(Request["AreaCredit"], "true", StringComparison.OrdinalIgnoreCase);

            int baseOutline;
            if (int.TryParse(hfSelectedCourse.Value, out baseOutline) &&
                !string.IsNullOrWhiteSpace(hfUnits.Value))
            {
                int collegeId = Convert.ToInt32(Session["CollegeID"] ?? 0);

                // 1) get subject_id from the currently selected (base) outline
                int subjectId = GetSubjectIdFromOutlineId_Local(baseOutline); // helper below

                // 2) map units value -> unit_id (use your GetUnitID; fallback included)
                int? unitId = GetUnitID(hfUnits.Value);
                if (!unitId.HasValue)
                    unitId = GetUnitIdByUnitsValue(hfUnits.Value, collegeId); // helper below

                // 3) map (subject_id, unit_id) -> outline_id and overwrite hfSelectedCourse - Keep hfSelectedCourse if it is college course
                if (subjectId > 0 && unitId.HasValue && isArea)
                {
                    int outlineForUnits = GetOutlineIdForSubjectUnit(baseOutline, unitId.Value, collegeId);
                    if (outlineForUnits > 0)
                    {
                        hfSelectedCourse.Value = outlineForUnits.ToString();

                        // keep your "variable unit" branch consistent
                        if (string.IsNullOrWhiteSpace(hfUnitsMax.Value))
                            hfUnitsMax.Value = hfUnits.Value;
                    }
                }
            }


            // #1255 - since the Articulate button only validates on the client-side now, need to check for server-side validation errors before proceeding.
            Page.Validate("CriteriaValidation");
            if (!Page.IsValid)
            {
                rnMessage.Text = "Unable to create articulation. Please correct errors shown on the page.";
                rnMessage.Show();
                return;
            }

            if (db.CheckIsDisabledForArticulate(Convert.ToInt32(hfSelectedCourse.Value)) == false)
            {
                //Get additional course information
                if (!string.IsNullOrEmpty(hfUnitsMax.Value) && !isArea)
                {
                    var course = db.GetCourseInformationVariableUnit(Convert.ToInt32(hfSelectedCourse.Value), GetUnitID(hfUnits.Value), GetUnitID(hfUnitsMax.Value));

                    foreach (GetCourseInformationVariableUnitResult item in course)
                    {
                        outline_id = item.outline_id.ToString();
                        subject = item.subject;
                        course_number = item.course_number;
                        units = Convert.ToDouble(item._Units);
                        course_title = item.course_title;
                    }

                    // update hidden field
                    hfSelectedCourse.Value = outline_id;
                }
                else
                {
                    var course = db.GetCourseInformation(Convert.ToInt32(hfSelectedCourse.Value));

                    foreach (GetCourseInformationResult item in course)
                    {
                        subject = item.subject;
                        course_number = item.course_number;
                        units = Convert.ToDouble(item.Units);
                        course_title = item.course_title;
                    }
                }

                total_courses = GetTotalCoursesInDistrict(Convert.ToInt32(Session["CollegeID"]), subject, course_number);
                if (rgCreditRecommendations.SelectedItems.Count > 0)
                {
                    //Create Criteria Package
                    package_id = Criteria.AddCriteriaPackage(hfSelectedCourse.Value, hfSelectedCriteria.Value, Convert.ToInt32(Session["UserID"]));
                    GridTableView CreditRecommendationTbl = rgCreditRecommendations.MasterTableView;
                    foreach (GridDataItem crItem in CreditRecommendationTbl.Items)
                    {
                        if (crItem.HasChildItems)
                        {
                            RadComboBox combo = (RadComboBox)crItem.FindControl("rcbCondition");
                            //Created selected criteria
                            criteria_package_id = Criteria.AddCriteriaPackagereditRecommendation(package_id, crItem["Criteria"].Text, Convert.ToInt32(combo.SelectedValue), Convert.ToInt32(Session["UserID"]));
                            GridTableView ExhibitsTbl = crItem.ChildItem.NestedTableViews[0];
                            foreach (GridDataItem exhibitItem in ExhibitsTbl.Items)
                            {
                                if (exhibitItem.Selected)
                                {
                                    var articulationExists = CheckArticulationExists(Convert.ToInt32(hfSelectedCourse.Value), Convert.ToInt32(exhibitItem["ExhibitID"].Text), Convert.ToInt32(exhibitItem["CriteriaID"].Text));
                                    if (articulationExists == 0)
                                    {
                                        var signature = string.Empty;   // assign this once available

                                        int? unit_id_selected = null;

                                        unit_id_selected = GetUnitID(hfUnits.Value);

                                        try
                                        {
                                            int selectedCourse = Convert.ToInt32(hfSelectedCourse?.Value ?? "0");
                                            string aceID = exhibitItem["AceID"]?.Text ?? "NULL";
                                            string teamRevd = exhibitItem["TeamRevd"]?.Text ?? "NULL";
                                            string title = exhibitItem["Title"]?.Text ?? "NULL";
                                            string notes = rtbNotes?.Text ?? "NULL";
                                            int aceType = Convert.ToInt32(exhibitItem["AceType"]?.Text ?? "0");
                                            int userID = Convert.ToInt32(Session["UserID"] ?? "0");
                                            int collegeID = Convert.ToInt32(Session["CollegeID"] ?? "0");
                                            int sourceID = Convert.ToInt32(Request["SourceID"]?.ToString() ?? "0");
                                            int exhibitID = Convert.ToInt32(exhibitItem["ExhibitID"]?.Text ?? "0");
                                            int criteriaID = Convert.ToInt32(exhibitItem["CriteriaID"]?.Text ?? "0");
                                            string criteria = exhibitItem["Criteria"]?.Text ?? "NULL";
                                            int roleID = Convert.ToInt32(Session["RoleID"] ?? "0");
                                            int combinedCourse = 0;

                                            // Debug Log to Output Window
                                            Debug.WriteLine($"hfSelectedCourse={selectedCourse}, aceID={aceID}, teamRevd={teamRevd}, title={title}, aceType={aceType}, userID={userID}, collegeID={collegeID}, sourceID={sourceID}, exhibitID={exhibitID}, criteriaID={criteriaID}, criteria={criteria}, roleID={roleID}, combinedCourse={combinedCourse}");

                                            // Now safely call AddNewArticulation
                                            articulation_id = Controllers.Articulation.AddNewArticulation(
                                                package_id, selectedCourse, aceID, Convert.ToDateTime(teamRevd), title, notes, "", "", "",
                                                aceType, userID, collegeID, false, sourceID, false, exhibitID, criteriaID, criteria,
                                                file_name, file_description, bytes, roleID, signature, combinedCourse, unit_id_selected
                                            );


                                            Controllers.Articulation.CreateArticulationLog(articulation_id, userID, "Articulation created by [name] ([role])", "", roleID, false);
                                        }
                                        catch (Exception ex)
                                        {
                                            Debug.WriteLine($"Error: {ex.Message}");
                                        }



                                        articulations.Add(articulation_id, 0);
                                        // Add articulation to Criteria Pckage
                                        Criteria.AddCriteriaPackageArticulation(package_id, articulation_id, Convert.ToInt32(Session["UserID"]), criteria_package_id);
                                    }
                                }
                            }
                        }
                    }
                    ResetForm();
                    rnMessage.Text = "<p>All articulations for these credit recommendations have been created.</p>";
                    if (CheckAutoAdoptArticulations(Convert.ToInt32(Session["CollegeID"])) && articulations != null && total_courses > 1)
                    {
                        auto_adopt = true;
                        rnMessage.Height = Unit.Pixel(200);
                        rnMessage.Text += "<p>The sister colleges have been notified.</p>";
                    }
                    rnMessage.Show();
                    Session["articulationList"] = articulations;
                    //todo: show course description fater package id
                    var selectedCondition = string.Empty;
                    if (Session["SelectedConditionText"] != null)
                    {
                        selectedCondition = Session["SelectedConditionText"].ToString();
                    }
                    NotifyPopup("CriteriaPackage", Convert.ToInt32(Session["UserStageID"]), Session["UserName"].ToString(), Convert.ToInt32(Session["UserID"]), Convert.ToInt32(Session["CollegeID"]), 1000, 700, package_id, Session["SelectedCourseText"].ToString(), Session["SelectedCriteria"].ToString(), auto_adopt, total_courses);
                    if (package_id != 0)
                    {
                        AutoAdoptCriteriaPackage(package_id, Convert.ToInt32(Session["UserID"]), Convert.ToInt32(Session["RoleID"]), Convert.ToInt32(Request["CombinedCourse"]));
                    }
                } // End have selected rows
                else
                {
                    rnMessage.Text = "Please select at least one Exhibit";
                    rnMessage.Show();
                }
            }
        }

        private string GetCourseNumberForOutline(int outlineId)
        {
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT course_number FROM Course_IssuedForm WHERE outline_id = @id";
                cmd.Parameters.AddWithValue("@id", outlineId);
                cn.Open();
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? null : o.ToString();
            }
        }

        private int GetSubjectIdFromOutlineId_Local(int outlineId)
        {
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT subject_id FROM Course_IssuedForm WHERE outline_id=@id";
                cmd.Parameters.AddWithValue("@id", outlineId);
                cn.Open();
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        // Fallback if your existing GetUnitID(string unitsText) doesn’t resolve it
        private int? GetUnitIdByUnitsValue(string unitsText, int collegeId)
        {
            decimal units;
            if (!decimal.TryParse(unitsText, System.Globalization.NumberStyles.Any,
                                  System.Globalization.CultureInfo.InvariantCulture, out units))
                return null;

            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT TOP (1) unit_id
FROM tblLookupUnits
WHERE college_id = @college_id
  AND TRY_CONVERT(decimal(10,2), unit) = @units
ORDER BY unit_id";
                cmd.Parameters.AddWithValue("@college_id", collegeId);
                cmd.Parameters.AddWithValue("@units", units);
                cn.Open();
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? (int?)null : Convert.ToInt32(o);
            }
        }

        private int GetOutlineIdForSubjectUnit(int baseOutlineId, int unitId, int collegeId)
        {
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT TOP (1) c.outline_id
FROM dbo.course_issuedform c
WHERE c.college_id   = @college_id
  AND c.subject_id   = (SELECT subject_id     FROM dbo.course_issuedform WHERE outline_id = @baseOutline)
  AND c.course_number= (SELECT course_number  FROM dbo.course_issuedform WHERE outline_id = @baseOutline)
  AND c.unit_id      = @unit_id
ORDER BY c.outline_id DESC;";
                cmd.Parameters.AddWithValue("@college_id", collegeId);
                cmd.Parameters.AddWithValue("@baseOutline", baseOutlineId);
                cmd.Parameters.AddWithValue("@unit_id", unitId);
                cn.Open();
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }


        public static void AutoAdoptCriteriaPackage(int package_id, int userID, int roleID, int CombinedCourse)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("AutoAdoptCriteriaPackage", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("PackageId", package_id);
            cmd.Parameters.AddWithValue("UserID", userID);
            cmd.Parameters.AddWithValue("RoleID", roleID);
            cmd.Parameters.AddWithValue("CombinedCourse", CombinedCourse);
            cmd.ExecuteReader();
            conn.Close();
        }

        public void NotifyPopup(string action, int user_stage_id, string user_name, int user_id, int college_id, int width, int height, int criteriaPackageID, string criteriaPackageCourses, string criteria, bool auto_adopt, int total_courses_district)
        {
            if (!string.IsNullOrEmpty(hfUnits.Value))
            {
                string unitsValue = hfUnits.Value;
                string[] courseText = criteriaPackageCourses.Split('-');

                // If articulating as Area or elective
                if (courseText.Length == 1)
                {
                    courseText[0] = courseText[0] + " - Units : " + unitsValue;
                }
                else
                {
                    courseText[courseText.Length - 2] = " Units : " + unitsValue;
                }

                criteriaPackageCourses = string.Join("-", courseText);
            }
            string url = $"/modules/popups/Notify.aspx?Action={action}&UserStageID={user_stage_id}&UserName={user_name}&UserID={user_id}&CollegeID={college_id}&CriteriaPackageID={criteriaPackageID}&CriteriaPackageCourses={criteriaPackageCourses}&Criteria={criteria}&AutoAdopt={auto_adopt}&TotalCoursesInDistrict={total_courses_district}&CreatePackage=true&callback={Server.UrlEncode(Request.QueryString["callback"])}";
            if (Request["AreaCredit"] != null)
            {
                url += "&AreaCredit=true";
            }
            RadWindowManager2.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }

        public void AdoptPopup(string action, int user_stage_id, string user_name, int user_id, int college_id, int width, int height, int criteriaPackageID, string criteriaPackageCourses, string criteria)
        {
            string units = hfUnits.Value;
            string url = String.Format("/modules/popups/Notify.aspx?Action={0}&UserStageID={1}&UserName={2}&UserID={3}&CollegeID={4}&CriteriaPackageID={5}&CriteriaPackageCourses={6}&Criteria={7}", action, user_stage_id, user_name, user_id, college_id, criteriaPackageID, criteriaPackageCourses, criteria);
            RadWindowManager2.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }

        protected void rbClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModal();", true);
        }

        private int UploadDocuments(int articulation_id, int user_id)
        {
            var uploadResult = 0;
            foreach (UploadedFile file in AsyncUpload1.UploadedFiles)
            {
                byte[] bytes = new byte[file.ContentLength];
                file.InputStream.Read(bytes, 0, bytes.Length);
                try
                {
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        using (SqlCommand comm = new SqlCommand("INSERT INTO [ArticulationDocuments] ([FileName], [FileDescription],  [BinaryData], [ArticulationID], [CreatedBy]) VALUES (@FileName, @FileDescription, @BinaryData, @ArticulationID, @UserID)", conn))
                        {
                            comm.Parameters.Add(new SqlParameter("FileName", file.GetName()));
                            comm.Parameters.Add(new SqlParameter("FileDescription", file.GetName()));
                            comm.Parameters.Add(new SqlParameter("BinaryData", bytes));
                            comm.Parameters.Add(new SqlParameter("ArticulationID", articulation_id));
                            comm.Parameters.Add(new SqlParameter("UserID", user_id));
                            conn.Open();
                            comm.ExecuteNonQuery();
                        }
                    }
                    uploadResult = 1;
                }
                catch (Exception x)
                {
                    uploadResult = 0;
                }
            }
            return uploadResult;
        }

        protected void rgCreditRecommendations_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Session["SelectedAceID"] != null || Session["SelectedCriteriaID"] != null)
            {
                List<string> aceIDs = new List<string>(Session["SelectedAceID"].ToString().Split(','));
                if (e.Item is GridDataItem && e.Item.OwnerTableView.Name == "ChildGridDetails")
                {
                    GridDataItem item = e.Item as GridDataItem;
                    if (!IsPostBack)
                    {
                        item.Selected = true;
                        tbSelectedItems.Text = "1";
                    }
                    HyperLink hp = (HyperLink)item.FindControl("hlExhibit");
                    hp.NavigateUrl = $"javascript:showExhibitInfo('{item["ExhibitID"].Text}','{item["SelectedCriteria"].Text}', '{item["CriteriaID"].Text}', 'noshow')";
                    hp.Text = item["Title"].Text;

                    if (Session["SelectedCriteriaID"] != null && Session["SelectedCriteriaID"].ToString() != string.Empty)
                    {
                        if (item["CriteriaID"].Text == Session["SelectedCriteriaID"].ToString() && aceIDs.Count == 1)
                        {
                            item.BackColor = System.Drawing.Color.LightSkyBlue;
                            return;
                        }
                    }
                    else
                    {
                        // the selected ace id session variable can contain either the aceID (student) or a list of exhibitIDs (homepage)
                        if (Session["SelectedAceID"] != null && Session["SelectedAceID"].ToString() != string.Empty)
                        {
                            foreach (var aceID in aceIDs)
                            {
                                if (Request["AreaCredit"] != null)
                                {
                                    if (item["AceID"].Text == aceID || item["ExhibitID"].Text == aceID)
                                    {
                                        item.BackColor = System.Drawing.Color.LightSkyBlue;
                                    }
                                    else
                                    {
                                        item.Display = false;
                                    }
                                }
                                else
                                {
                                    if (item["AceID"].Text == aceID || item["ExhibitID"].Text == aceID)
                                    {
                                        item.BackColor = System.Drawing.Color.LightSkyBlue;
                                    }
                                }

                            }
                        }
                    }
                }
            }
            else
            {
                if (e.Item is GridDataItem && e.Item.OwnerTableView.Name == "ChildGridDetails")
                {
                    GridDataItem item = e.Item as GridDataItem;
                    // 1683 Bug Fix - Only selects all if it is the first load
                    if (!IsPostBack)
                    {
                        item.Selected = true;
                        tbSelectedItems.Text = "1";
                    }
                    HyperLink hp = (HyperLink)item.FindControl("hlExhibit");
                    hp.NavigateUrl = $"javascript:showExhibitInfo('{item["ExhibitID"].Text}','{item["SelectedCriteria"].Text}', '{item["CriteriaID"].Text}', 'noshow')";
                    hp.Text = item["Title"].Text;
                }
            }
        }

        public void EditCreditRecommendationPopup(string outline_id, string criteria, int width, int height)
        {
            string url = String.Format("/modules/popups/CriteriaPackage.aspx?outline_id={0}&criteria={1}", outline_id, criteria);
            RadWindowManager2.Windows.Clear();
            RadWindowManager2.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height));
        }
        protected void rbEditCriteriaPackage_Click(object sender, EventArgs e)
        {
            EditCreditRecommendationPopup(hfSelectedCourse.Value, hfSelectedCriteria.Value, 1000, 600);
        }

        public class Articulation
        {
            public string AceID { get; set; }
            public string Subject { get; set; }
            public string CourseNumber { get; set; }
            public DateTime TeamRevd { get; set; }
        }

        protected void rsExclude_CheckedChanged(object sender, EventArgs e)
        {
            if (rsExclude.Checked == true)
            {
                hfExcludeArticulationOverYears.Value = GlobalUtil.ReadSetting("ExcludeArticulationOverYears");
            }
            else
            {
                hfExcludeArticulationOverYears.Value = "200";
            }
        }

        protected void rsInclude_CheckedChanged(object sender, EventArgs e)
        {
            //Session["FirstTime"] = false;
            if (rsInclude.Checked == true)
            {
                sqlCriteriaDetails.SelectParameters["Source"].DefaultValue = null;
            }
            else
            {
                sqlCriteriaDetails.SelectParameters["Source"].DefaultValue = "1";  // Only ACE exhibits
                Session["FirstTime"] = false;
            }
            if (SourceVal == 4)
            {
                sqlCriteriaDetails.SelectParameters["Source"].DefaultValue = SourceVal.ToString();
            }

            // Rebind the RadGrid to update the displayed exhibits
            rgCreditRecommendations.Rebind();
        }

        protected void rcbCourses_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hfSelectedCourse.Value = rcbCourses.SelectedValue;
            Session["SelectedCourseText"] = rcbCourses.SelectedItem.Text;
            // for the case where user creating articulation from student (course is manually selected)
            // get subject id from course outline id to be passed in

            string selectedCourseText = Session["SelectedCourseText"] != null ? Session["SelectedCourseText"].ToString() : string.Empty;
            string[] courseTitleArr = selectedCourseText.Split(':');
            if (!courseTitleArr[courseTitleArr.Length - 1].Contains(" - "))
                CheckCriteriaHaveArticulations();
            else
                CheckCriteriaHaveArticulationsVariableUnits();

            int subject_id = GetSubjectIdFromOutlineId(Convert.ToInt32(rcbCourses.SelectedValue));
            rwArticulationPresubmission.NavigateUrl = $"ArticulationPresubmission.aspx?subjectIDs={subject_id}&outlineIDs={rcbCourses.SelectedValue}";
        }

        private bool CheckAutoAdoptArticulations(int college_id)
        {
            var adopt = false;
            try
            {

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@CollegeId", college_id)
                };
                var sql = "SELECT ISNULL(AutoAdoptArticulations, 0) AS AutoAdoptArticulations, ISNULL(AllowFacultyNotifications, 0) AS AllowFacultyNotifications FROM LookupColleges WHERE CollegeID = @CollegeId";
                var dt = GetDataTable(sql, CommandType.Text, parameters);
                if (dt.Rows.Count > 0)
                {
                    adopt = (bool)dt.Rows[0]["AutoAdoptArticulations"];
                }
            }
            catch (Exception ex)
            {

            }
            return adopt;
        }

        private DataTable GetDataTable(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            ConvertNullToDbNull(parameters);
            DataTable dataTable = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandType = commandType;
                    cmd.CommandText = commandText;
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }

        private static void ConvertNullToDbNull(SqlParameter[] parameters)
        {
            if (parameters == null)
            {
                return;
            }
            foreach (SqlParameter p in parameters)
            {
                if (p.Value == null)
                {
                    p.Value = DBNull.Value;
                }
            }
        }

        protected void rgCreditRecommendations_PreRender(object sender, EventArgs e)
        {
            if (Request["AreaCredit"] != null)
            {
                rgCreditRecommendations.MasterTableView.GetColumn("Occurances").Visible = false;
                rgCreditRecommendations.Rebind();
            }
        }
        public static int GetTotalCoursesInDistrict(int collegeId, string subject, string courseNumber)
        {
            const string connectionString = "NORCOConnectionString";
            int total = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "select [dbo].[GetTotalCourseInDistrict] (@collegeId, @subject, @course_number);";
                    cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                    cmd.Parameters.AddWithValue("@subject", subject);
                    cmd.Parameters.AddWithValue("@course_number", courseNumber);
                    total = (int)cmd.ExecuteScalar();
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
            return total;
        }
        protected void rptCourseDetails_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            bool isArea = string.Equals(Request["AreaCredit"], "true", StringComparison.OrdinalIgnoreCase);

            var rowStepper = (HtmlGenericControl)e.Item.FindControl("rowUnitStepper");
            var rowStatic = (HtmlGenericControl)e.Item.FindControl("rowUnitStatic");
            var lblStatic = (Label)e.Item.FindControl("lblUnitsStatic");
            var lblMinMaxMessage = (Label)e.Item.FindControl("lblMinMaxUnitsMessage");
            var txtStepper = (TextBox)e.Item.FindControl("txtStepperUnits");

            if (isArea)
            {
                // show stepper for Area, hide static; the opposite for Course
                rowStepper.Visible = isArea;
                rowStatic.Visible = !isArea;
                lblMinMaxMessage.Visible = true;

                // put the current value into both controls
                var val = string.IsNullOrWhiteSpace(hfUnits.Value)
                    ? "3.00"
                    : Convert
                        .ToDouble(hfUnits.Value, CultureInfo.InvariantCulture)
                        .ToString("0.00", CultureInfo.InvariantCulture);
                if (lblStatic != null) lblStatic.Text = val;
                if (txtStepper != null) txtStepper.Text = val;
            }
            else
            {
                // Set up college course data
                DataRowView drv = e.Item.DataItem as DataRowView;
                string units = drv.Row["_Units"].ToString();

                if (units.Contains("-"))
                {
                    hfUnits.Value = units.Split(new[] { " - " }, StringSplitOptions.None)[0].ToString();
                    hfUnitsMin.Value = units.Split(new[] { " - " }, StringSplitOptions.None)[0].ToString();
                    hfUnitsMax.Value = units.Split(new[] { " - " }, StringSplitOptions.None)[1].ToString();
                    rowStepper.Visible = true;
                    rowStepper.Visible = false;
                    lblMinMaxMessage.Visible = false;
                }
                else
                {
                    // normal course don't display buttons
                    hfUnits.Value = units;
                    rowStepper.Visible = false;
                    rowStepper.Visible = true;
                }
            }
        }


        private int GetSubjectIdFromOutlineId(int outlineId)
        {
            int subjectId = -1;
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("GetSubjectIdFromOutlineId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@OutlineID", outlineId));

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        subjectId = Convert.ToInt32(result);
                    }
                }
            }

            return subjectId;
        }

        private int GetUnitID(string unit)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            // Get selected unit ID based on the provided unit string
            string query = "SELECT TOP 1 unit_id FROM tblLookupUnits WHERE CASE WHEN RIGHT(@unit, 2) = '00' THEN REPLACE(@unit, '00', '0') WHEN RIGHT(@unit, 2) = '.0' THEN @unit WHEN RIGHT(@unit, 1) = '0' THEN LEFT(@unit, LEN(@unit) - 1) ELSE @unit END = unit";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@unit", unit);
                    connection.Open();
                    object result = command.ExecuteScalar();

                    return result != null ? Int32.Parse(result.ToString()) : 0;
                }
            }
        }

        public static string[] GetVariableCourseOutline(string outline_id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            string query = @"SELECT CONCAT(cif1.outline_id, '-', u.unit) AS outline_id
                FROM Course_IssuedForm AS cif1
	                INNER JOIN Course_IssuedForm AS cif2 ON cif2.outline_id = @outline_id
	                INNER JOIN tblLookupUnits AS u ON u.unit_id = cif1.unit_id
                WHERE cif1.outline_id IN (SELECT cif3.outline_id FROM Course_IssuedForm AS cif3 WHERE cif3.subject_id = cif2.subject_id AND cif3.course_number = cif2.course_number)
                ORDER BY cif1.outline_id";

            var results = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@outline_id", outline_id);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(reader["outline_id"].ToString());
                        }
                    }
                }
            }

            return results.ToArray();
        }

        protected void rbFinish_Click(object sender, EventArgs e)
        {
            string unitsValue = hfUnits.Value;
            string[] courseText = Session["SelectedCourseText"].ToString().Split('-');
            courseText[courseText.Length - 1] = " Units : " + unitsValue;

            Session["Units"] = string.Join("-", courseText);
        }

        private static double ParseUnitsFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            var m = Regex.Match(text, @"Units\s*:\s*([0-9]+(?:\.[0-9]+)?)", RegexOptions.IgnoreCase);
            return m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        }

        private int ResolveOutlineIdForUnits(int collegeId, int subjectId, double units)
        {
            using (var cn = new SqlConnection(
                   ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT TOP (1) c.outline_id
FROM dbo.course_issuedform c
JOIN dbo.tblLookupUnits u ON u.unit_id = c.unit_id
WHERE c.college_id = @college_id
  AND c.subject_id = @subject_id
  AND TRY_CONVERT(decimal(10,2), u.unit) = @units
ORDER BY c.outline_id DESC;";
                cmd.Parameters.AddWithValue("@college_id", collegeId);
                cmd.Parameters.AddWithValue("@subject_id", subjectId);
                cmd.Parameters.AddWithValue("@units", units);
                cn.Open();
                var r = cmd.ExecuteScalar();
                return r == null ? 0 : Convert.ToInt32(r);
            }
        }

        private string GetCourseDescription(int outlineId)
        {
            var course = db.GetCourseInformation(outlineId).FirstOrDefault();
            if (course == null)
            {
                return "";
            }
            
            var courseDescription = $"{course.subject} {course.course_number} - {course.course_title} - Units: {course.Units}";
            return courseDescription;
        }
    }
}