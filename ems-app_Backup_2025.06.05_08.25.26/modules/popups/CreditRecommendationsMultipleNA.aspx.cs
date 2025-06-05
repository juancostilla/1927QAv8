using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;
using System.Diagnostics;
using System.Web.Configuration;
using System.Web.Security;
using ems_app.Controllers;

namespace ems_app.modules.popups
{
    public partial class ShowCreditRecomendation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hfVeteranID.Value = Request["VeteranID"].ToString();
                hfVeteranCreditRecommendationID.Value = Request["VeteranCreditRecommendationID"].ToString();
                hfAceID.Value = Request["AceID"].ToString().Trim() == "" ? " " : Request["AceID"].ToString().Trim();
                hfCreditRecommendation.Value = Request["CreditRecommendation"].ToString().Trim() == "" ? " " : Request["CreditRecommendation"].ToString().Trim();
                hfCriteriaID.Value = getCriteriaID(hfVeteranID.Value, hfVeteranCreditRecommendationID.Value);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }

        protected void btnAddNA_Click(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                foreach (GridDataItem item in radGroupNA.MasterTableView.Items)
                {
                    System.Web.UI.WebControls.CheckBox chkBoolean = item.FindControl("chkBoolean") as System.Web.UI.WebControls.CheckBox;

                    // Split the ID values correctly
                    string[] idValues = item["ID"].Text.Split(',');
                    List<string> paramNames = new List<string>();
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    for (int i = 0; i < idValues.Length; i++)
                    {
                        string paramName = "@id" + i;
                        paramNames.Add(paramName);
                        parameters.Add(new SqlParameter(paramName, SqlDbType.Int) { Value = int.Parse(idValues[i].Trim()) });
                    }

                    string inClause = string.Join(",", paramNames);
                    string query = $"UPDATE [dbo].[VeteranCreditRecommendations] SET [DNA] = CAST(@NaValue AS BIT) WHERE [VeteranId] = @VeteranId AND [Id] IN ({inClause})";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@NaValue", chkBoolean.Checked ? 1 : 0);

                        // Add each ID parameter to the command
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.Add(param);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            RadWindowManager3.RadAlert("Not Applicable Credit Recommendations have been updated.", 330, 180, "", "onRadAlertClose");
        }


        protected void radGroupNA_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;

                if (hfVeteranCreditRecommendationID.Value.Trim() != "")
                {
                    if (dataBoundItem["ID"].Text.Split(',').Contains(hfVeteranCreditRecommendationID.Value.Trim()))
                    {
                        CheckBox checkBox = dataBoundItem.FindControl("chkBoolean") as CheckBox;
                        checkBox.Checked = true;
                        dataBoundItem.BackColor = System.Drawing.Color.LightSkyBlue;
                        dataBoundItem.Selected = true;
                    }
                    else if (dataBoundItem["CriteriaID"].Text == hfCriteriaID.Value.Trim())
                    {
                        CheckBox checkBox = dataBoundItem.FindControl("chkBoolean") as CheckBox;
                        checkBox.Checked = true;
                        dataBoundItem.BackColor = System.Drawing.Color.LightSkyBlue;
                        dataBoundItem.Selected = true;
                    }
                }
                else if (dataBoundItem["CriteriaID"].Text == hfCriteriaID.Value.Trim())
                {
                    CheckBox checkBox = dataBoundItem.FindControl("chkBoolean") as CheckBox;
                    checkBox.Checked = true;
                    dataBoundItem.BackColor = System.Drawing.Color.LightSkyBlue;
                    dataBoundItem.Selected = true;
                }

                if (dataBoundItem["CourseType"].Text.Contains("Default Area") && dataBoundItem["DNA"].Text == "True")
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (divImplementation != null)
                        divImplementation.Style.Add("Display", "none");
                    if (divOther != null)
                        divOther.Style.Add("Display", "none");
                    if (divNull != null)
                        divNull.Style.Add("Display", "none");
                }

                if (dataBoundItem["DNA"].Text == "True")
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (divImplementation != null)
                        divImplementation.Style.Add("Display", "none");
                    if (divOther != null)
                        divOther.Style.Add("Display", "none");
                    if (divNull != null)
                        divNull.Style.Add("Display", "none");
                }
                else
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (dataBoundItem["RoleName"].Text == "Implementation" || dataBoundItem["CourseType"].Text == "Elective credit" || dataBoundItem["CourseType"].Text.Contains("Default Area"))
                    {
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                    else if (dataBoundItem["RoleName"].Text == "DO NOT ARTICULATE")
                    {
                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                    }
                    else if (dataBoundItem["RoleName"].Text == "&nbsp;")
                    {

                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                    else
                    {
                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                }

                if (dataBoundItem["CourseType"].Text.Contains("Default Area") && dataBoundItem["DNA"].Text == "True")
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (divImplementation != null)
                        divImplementation.Style.Add("Display", "none");
                    if (divOther != null)
                        divOther.Style.Add("Display", "none");
                    if (divNull != null)
                        divNull.Style.Add("Display", "none");
                }

                if (dataBoundItem["DNA"].Text == "True")
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (divImplementation != null)
                        divImplementation.Style.Add("Display", "none");
                    if (divOther != null)
                        divOther.Style.Add("Display", "none");
                    if (divNull != null)
                        divNull.Style.Add("Display", "none");
                }
                else
                {

                    HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                    HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                    HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                    HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                    if (dataBoundItem["RoleName"].Text == "Implementation" || dataBoundItem["CourseType"].Text.Contains("Elective") || dataBoundItem["CourseType"].Text.Contains("Default Area"))
                    {
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                    else if (dataBoundItem["RoleName"].Text == "DO NOT ARTICULATE")
                    {
                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                    }
                    else if (dataBoundItem["RoleName"].Text == "&nbsp;")
                    {

                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                    else
                    {
                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                        if (divNA != null)
                            divNA.Style.Add("Display", "none");
                    }
                }
            }
        }

        protected string getCriteriaID(string veteranID, string creditRecommendationID)
        {
            string criteriaID = string.Empty;

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                //Program Study
                using (SqlCommand command = new SqlCommand("SELECT CriteriaID FROM VeteranCreditRecommendations WHERE VeteranId = '" + veteranID + "' and id = '" + creditRecommendationID + "'", connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        criteriaID = dt.Rows[0]["CriteriaID"].ToString();
                    }
                }
            }

                return criteriaID;
        }

    }


}