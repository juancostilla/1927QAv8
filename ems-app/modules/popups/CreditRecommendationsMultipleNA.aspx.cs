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
                    if (dataBoundItem["ID"].Text == hfVeteranCreditRecommendationID.Value.Trim() )
                    {
                        CheckBox checkBox = dataBoundItem.FindControl("chkBoolean") as CheckBox;
                        checkBox.Checked = true;
                        dataBoundItem.BackColor = System.Drawing.Color.LightSkyBlue;
                        dataBoundItem.Selected = true;
                    } else if ( dataBoundItem["AceID"].Text == hfAceID.Value.Trim() && dataBoundItem["CreditRecommendation"].Text.ToUpper() == hfCreditRecommendation.Value.ToUpper() )
                    {
                        dataBoundItem.BackColor = System.Drawing.Color.LightSkyBlue;
                        dataBoundItem.Selected = true;
                    }
                }
                else if (dataBoundItem["AceID"].Text == hfAceID.Value.Trim() && dataBoundItem["CreditRecommendation"].Text == hfCreditRecommendation.Value)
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
    }
}