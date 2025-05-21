using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Controllers;
using System.Web.UI.HtmlControls;

namespace ems_app.UserControls
{
    public partial class CreateArticulationRecommendation : System.Web.UI.UserControl
    {
        int collegeID = 0;
        // Removed NORCODataContext db = new NORCODataContext();
        List<string> criteria = new List<string>();
        List<string> criteriaBadges = new List<string>();
        List<string> aceIDs = new List<string>();
        public int CollegeID
        {
            get
            {
                if (ViewState["collegeID"] != null)
                { collegeID = Int32.Parse(ViewState["collegeID"].ToString()); };
                return collegeID;
            }
            set { ViewState["collegeID"] = value; }
            
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            divAdvancedSearch.Visible = true;
            // Removed modalPopup.Modal = true;
            if (!IsPostBack)
            {
                sqlCourses.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                sqlCriteria.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                sqlCourses.DataBind();
                validationMessages(false);
            }
        }
        protected void rbClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void validationMessages(bool show)
        {
            lblCourse.Visible = show;
            lblCreditRecommendation.Visible = show;
            lblAdvancedSearch.Visible = show;
        }

        public void updateCriteriaList()
        {
            criteria.Clear();
            criteriaBadges.Clear();
            // Removed Telerik RadAutoCompleteBox usage
            // This method will need to be updated to use alternative controls or logic
        }

        protected void rbCreate_Click(object sender, EventArgs e)
        {
            Session["VeteranEligibleCredits"] = null;
            // Removed db.GetStageOrderByRoleId check due to removal of NORCODataContext
            validationMessages(false);
            // Simplified logic due to removal of Telerik controls
            modalPopup.NavigateUrl = "~/modules/popups/CreditRecommendations.aspx?SourceID=3";
            string script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        private void ResetForm()
        {
            // Removed Telerik RadComboBox and RadAutoCompleteBox usage
            rchkkAdvancedSearch.Checked = false;
        }

        protected void rcbCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlCreditRecommendations.Enabled = false;
            pnlSelectedCourseInfo.Visible = false;
            if (rcbCourses.SelectedValue != "")
            {
                pnlCreditRecommendations.Enabled = true;
                DataTable selectedCourse = GlobalUtil.GetCourseInformation(Convert.ToInt32(rcbCourses.SelectedValue));
                if (selectedCourse != null)
                {
                    if (selectedCourse.Rows.Count > 0)
                    {
                        foreach (DataRow row in selectedCourse.Rows)
                        {
                            var top_code = row["_TopsCode"].ToString() != "" ? row["_TopsCode"].ToString() : "N/A";
                            var cid_number = row["_CIDNumber"].ToString() != "" ? string.Format("{0} {1}", row["_CIDNumber"].ToString(), row["_CIDTitle"].ToString() ) : "N/A";
                            rlSelectedCourse.Text = string.Format("<b>Taxonomy of Programs (TOP) Code :</b> {0}  &nbsp;&nbsp;-&nbsp;&nbsp;  <b>C-ID Number :</b> {1}", top_code, cid_number);
                        }
                        pnlSelectedCourseInfo.Visible = true;
                    }
                }            
            }
            lblCourse.Visible = false;
        }

        protected void rchkkAdvancedSearch_CheckedChanged(object sender, EventArgs e)
        {
            divAdvancedSearch.Visible = rchkkAdvancedSearch.Checked;
        }

        protected void racb_DataSourceSelect(object sender, SqlDataSourceSelectingEventArgs e)
        {
            var source = (SqlDataSource)e.DataSource;
            var filterText = e.Command.Parameters["FilterText"].Value.ToString();
            source.SelectParameters["FilterText"].DefaultValue = filterText;
        }
    }
}
