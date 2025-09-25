using DocumentFormat.OpenXml.Office2010.Excel;
using ems_app.Common.infrastructure;
using ems_app.modules.military;
using ems_app.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO.Packaging;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using static QRCoder.PayloadGenerator;

namespace ems_app.modules.cpl
{
    public partial class ExhibitList : System.Web.UI.Page
    {
        static int _MenuID = 67;
        private bool _readOnly = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // SuperUser always has full access - no read-only restrictions
                bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);

                // SuperUser overrides all read-only restrictions
                if (isSuperUser)
                {
                    _readOnly = false;
                }
                else
                {
                    // Only apply read-only for non-SuperUsers with Faculty/AO roles
                    _readOnly = Session["RoleName"] != null &&
                                (Session["RoleName"].ToString() == "Faculty" ||
                                 Session["RoleName"].ToString() == "Articulation Officer");
                }

                if (!IsPostBack)
                {
                    if (Session["CollegeID"] != null)
                    {
                        hfCollegeID.Value = Session["CollegeID"].ToString();

                        BindColleges(Session["CollegeID"].ToString());
                        BindExhibits(false);
                        if (rgCPLExhibits.MasterTableView.Items.Count > 0)
                        {
                            rcbColleges.SelectedValue = Session["CollegeID"].ToString();
                        }
                        else
                        {
                            rcbColleges.SelectedValue = "";
                        }

                        // Restore filter if exists
                        if (Session["ExhibitFilter"] != null)
                        {
                            rtbKeyword.Text = Session["ExhibitFilter"].ToString();
                        }

                        BindExhibits(true);

                        int userId = 0;
                        if (Session["UserID"] != null && int.TryParse(Session["UserID"].ToString(), out userId))
                        {
                            Logger.LogException(null,
                                      "Access detected",
                                      "",
                                      4,
                                      _MenuID,
                                      userId,
                                      null);
                        }
                        else
                        {
                            Logger.LogException(null,
                                      "Access detected but UserID session is null or invalid",
                                      "",
                                      4,
                                      _MenuID,
                                      0,
                                      null);
                        }

                        // Apply read-only settings only for non-SuperUsers
                        // SuperUser always bypasses read-only restrictions
                        if (_readOnly && !isSuperUser)
                        {
                            ApplyReadOnlySettings();
                        }
                    }
                    else
                    {
                        // Handle the case where CollegeID is not set
                        Logger.LogException(null, "Session CollegeID is null", "", 4, _MenuID, 0, null);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading ExibitList Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void BindColleges(string selectedValue)
        {
            rcbColleges.SelectedValue = selectedValue;
            sqlColleges.DataBind();
            rcbColleges.DataBind();
        }
        private void BindExhibits(bool enablePaging)
        {
            rgCPLExhibits.MasterTableView.AllowPaging = enablePaging;
            sqlExhibits.DataBind();
            rgCPLExhibits.Rebind();
        }

        private void ApplyReadOnlySettings()
        {
            // Show read-only banner
            var banner = FindControlRecursive(Page, "readOnlyBanner") as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (banner != null)
            {
                banner.Visible = true;
            }
        }

        protected void rgCPLExhibits_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                // SuperUser has unrestricted access to all commands
                bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);

                // Block restricted commands only for read-only users (SuperUser always allowed)
                if (_readOnly && !isSuperUser && (e.CommandName == "Delete" || e.CommandName == "Clone" || e.CommandName == "EditExhibit"))
                {
                    rnMessage.Text = "You have view-only access to this module.";
                    rnMessage.Title = "Access Denied";
                    rnMessage.Show();
                    return;
                }

                RadGrid grid = (RadGrid)sender;
                GridDataItem itemDetail = e.Item as GridDataItem;

                if (e.CommandName == "EditExhibit")
                {
                    var url = $"Exhibits.aspx?ID={itemDetail["ID"].Text}";
                    hfSelectedExhibitID.Value = itemDetail["ID"].Text;
                    hfSelectedAceID.Value = itemDetail["AceID"].Text;

                    rbViewExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}&ReadOnly=False");

                    //if (Convert.ToBoolean(Session["SuperUser"]))
                    //{
                    //    rbViewExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}&ReadOnly=False");
                    //}
                    //else
                    //{
                    //    rbViewExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}&ReadOnly=True");
                    //}

                    if (CheckExhibitHaveArticulations(itemDetail["ID"].Text, Session["CollegeID"].ToString()) == 0)
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", $"window.open('{TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}")}','_blank')", true);
                    }
                    else
                    {
                        string status = String.IsNullOrWhiteSpace(itemDetail["StatusDesc"].Text) ? String.Empty : itemDetail["StatusDesc"].Text;
                        bool editExhibitDraft_AmbInitiator = (Session["RoleName"].ToString() == "Ambassador" || Session["RoleName"].ToString() == "Initiator") && (status == "Draft" || status == "Active") ;
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", $"window.open('{TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}")}','_blank')", true);

                        //if ((Convert.ToBoolean(Session["SuperUser"]) == true && Session["RoleName"].ToString() == "Ambassador") || editExhibitDraft_AmbInitiator)
                        //{
                        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", $"window.open('{TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}")}','_blank')", true);
                        //}
                        //else
                        //{
                        //    string script = "function f(){$find(\"" + rw_customConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        //}
                    }
                }
                if (e.CommandName == "Clear")
                {
                    ClearAllFilters();
                }
                //if (e.CommandName == RadGrid.ExpandCollapseCommandName)
                //{
                //    ExhibitArticulations uc = (ExhibitArticulations)((GridDataItem)e.Item).ChildItem.FindControl("ExhibitArticulations");
                //    uc.ExhibitID = Convert.ToInt32(itemDetail["ID"].Text);
                //    uc.DataBind();
                //    uc.RefreshData();
                //}
                if (e.CommandName == "View")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "close", "CloseModal();", true);
                    var url = $"Exhibits.aspx?ID={itemDetail["ID"].Text}&ReadOnly=True";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", $"window.open('{TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}")}','_blank')", true);
                }
                if (e.CommandName == "Delete")
                {
                    rbDelete.Visible = false;
                    confirmText.Text = "This exhibit has existing articulations. If you wish to delete this exhibit, please first delete the associated articulations on the Homepage.";
                    if (CheckExhibitHaveArticulations(itemDetail["ID"].Text, Session["CollegeID"].ToString()) == 0)
                    {
                        confirmText.Text = "Are you sure you want to delete this exhibit ?";
                        hfSelectedExhibitID.Value = itemDetail["ID"].Text;
                        hfSelectedAceID.Value = itemDetail["AceID"].Text;
                        rbDelete.Visible = true;
                    }
                    string script = "function f(){$find(\"" + rwConfirmDelete.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                if (e.CommandName == "Clone")
                {
                    hfSelectedExhibitID.Value = itemDetail["ID"].Text;
                    hfSelectedAceID.Value = itemDetail["AceID"].Text;
                    string script = "function f(){$find(\"" + rwConfirmClone.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                if (e.CommandName == "ExportToExcel")
                {
                    grid.ExportToExcel();
                }

                if (e.CommandName == RadGrid.FilterCommandName)
                {
                    try
                    {
                        string filterValue = string.Empty;
                        bool hasFilter = false;

                        GridBoundColumn titleCol = (GridBoundColumn)rgCPLExhibits.MasterTableView.GetColumnSafe("Title");
                        GridBoundColumn AceIDCol = (GridBoundColumn)rgCPLExhibits.MasterTableView.GetColumnSafe("AceID");

                        // Handle Title filter
                        if (titleCol != null && !string.IsNullOrEmpty(titleCol.CurrentFilterValue))
                        {
                            filterValue = titleCol.CurrentFilterValue;
                            hasFilter = true;
                        }

                        // Handle AceID filter
                        if (AceIDCol != null && !string.IsNullOrEmpty(AceIDCol.CurrentFilterValue))
                        {
                            filterValue = AceIDCol.CurrentFilterValue;
                            hasFilter = true;
                        }

                        // Store filter state
                        if (hasFilter)
                        {
                            rtbKeyword.Text = filterValue;
                            Session["ExhibitFilter"] = filterValue;

                            // Let the default filter behavior work
                            e.Canceled = false;
                        }
                        else
                        {
                            // Clear filters if no value
                            ClearAllFilters();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException_Page(ex, "Filter command", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                        e.Canceled = true;
                    }
                }
            }
            catch (Exception msg)
            {
                Logger.LogException_Page(msg, "CPLExhibits Item Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnMessage.Text = msg.Message;
                rnMessage.Title = "Error";
                rnMessage.Show();
            }

        }

        protected void rgCPLExhibits_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            var btnMoveForward = e.Item.FindControl("btnMoveForward") as Telerik.Web.UI.RadButton;
            if (btnMoveForward != null)
            {
                btnMoveForward.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + "Exhibits.aspx");
                // Hide Add Exhibit button for read-only users
                btnMoveForward.Visible = !_readOnly;
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                LinkButton btnView = e.Item.FindControl("btnView") as LinkButton;
                LinkButton btnEdit = e.Item.FindControl("btnEdit") as LinkButton;
                LinkButton btnDelete = e.Item.FindControl("btnDelete") as LinkButton;
                LinkButton btnPrint = e.Item.FindControl("btnPrint") as LinkButton;
                btnView.Visible = false;
                if (dataBoundItem["CollegeID"].Text != Session["CollegeID"].ToString())
                {
                    btnView.Visible = true;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                }
                else
                {
                    btnEdit.Visible = !_readOnly;
                    btnDelete.Visible = !_readOnly;
                }

                int id = Convert.ToInt32(dataBoundItem["ID"].Text);
                var url = $"'../reports/CPLExhibits.aspx?ExhibitID={id}&CollegeID={hfCollegeID.Value}'";
                btnPrint.OnClientClick = $"javascript:OpenPopupWindow({url},1000,600,false)";
                GridNestedViewItem nestedViewItem = (GridNestedViewItem)dataBoundItem.ChildItem;
                if (nestedViewItem != null)
                {
                    ExhibitArticulations uc = (ExhibitArticulations)nestedViewItem.FindControl("ExhibitArticulations");
                    if (uc != null)
                    {
                        uc.ExhibitID = Convert.ToInt32(id);
                    }
                }
            }
            //if (e.Item is GridNestedViewItem)
            //{
            //    Label id = (Label)((GridNestedViewItem)e.Item).FindControl("lblID");
            //    ExhibitArticulations uc = (ExhibitArticulations)((GridNestedViewItem)e.Item).FindControl("ExhibitArticulations");
            //    uc.ExhibitID = Convert.ToInt32(id.Text);
            //    uc.DataBind();
            //}
        }

        protected void rbConfirmNewVersion_OK_Click(object sender, EventArgs e)
        {
            try
            {
                var id = CreateCPLExhibitNewVersion(hfSelectedExhibitID.Value, Session["UserID"].ToString());
                rnMessage.Title = "Exhibit New Version";
                if (id == 0)
                {
                    rnLiteral.Text = $"Exhibit already exists.";
                }
                else
                {
                    rnLiteral.Text = $"A New Version for Exhibit {hfSelectedAceID.Value} successfully created.";
                    HyperLink lnkExhibit = new HyperLink();
                    lnkExhibit.Text = $"Click here to view New Version Exhibit";
                    var url = $"Exhibits.aspx?ID={id}";
                    lnkExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}");
                    lnkExhibit.Target = "_blank";
                    rnMessage.ContentContainer.Controls.Add(lnkExhibit);
                    rgCPLExhibits.DataBind();
                }
                rnMessage.Show();
            }
            catch (Exception msg)
            {
                Logger.LogException_Page(msg, "Create a New Version button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnMessage.Text = msg.Message;
                rnMessage.Title = "Error";
                rnMessage.Show();
            }

        }

        protected void rbConfirmRevision_OK_Click(object sender, EventArgs e)
        {
            try
            {
                var id = CreateCPLExhibitRevision(hfSelectedExhibitID.Value, Session["UserID"].ToString());
                rnMessage.Title = "Exhibit Revision";
                if (id == 0)
                {
                    rnLiteral.Text = $"Exhibit already exists.";
                }
                else
                {
                    rnLiteral.Text = $"A revision for Exhibit {hfSelectedAceID.Value} successfully created.";
                    HyperLink lnkExhibit = new HyperLink();
                    lnkExhibit.Text = $"Click here to view revised Exhibit";
                    var url = $"Exhibits.aspx?ID={id}";
                    lnkExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}");
                    lnkExhibit.Target = "_blank";
                    rnMessage.ContentContainer.Controls.Add(lnkExhibit);
                    rgCPLExhibits.DataBind();
                }
                rnMessage.Show();
            }
            catch (Exception msg)
            {
                Logger.LogException_Page(msg, "Create a Revision button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnMessage.Text = msg.Message;
                rnMessage.Title = "Error";
                rnMessage.Show();
            }
        }

        public static int CheckExhibitHaveArticulations(string ExhibitID, string CollegeID)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select isnull(count(*),0) from Articulation where ExhibitID = {ExhibitID} and CollegeID = {CollegeID};";
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        private static int CloneCPLExhibit(string exhibit_id, string user_id, string college_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CloneCPLExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@UserID", user_id);
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        private void DeleteCPLExhibit(string exhibit_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("DeleteExhibit", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", exhibit_id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static int CreateCPLExhibitRevision(string exhibit_id, string user_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CreateCPLExhibitRevision", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@UserID", user_id);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        private static int CreateCPLExhibitNewVersion(string exhibit_id, string user_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("CreateCPLExhibitNewVersion", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExhibitID", exhibit_id);
                    cmd.Parameters.AddWithValue("@UserID", user_id);
                    var outParm = new SqlParameter("@ID", SqlDbType.Int);
                    outParm.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParm);
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParm.Value);
                }
            }
        }

        protected void rbDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteCPLExhibit(hfSelectedExhibitID.Value);
                rgCPLExhibits.DataBind();
                rnLiteral.Text = $"Exhibit {hfSelectedAceID.Value} successfully deleted.";
                rnMessage.Title = "Delete Exhibit";
                rnMessage.Show();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Delete button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rbClone_Click(object sender, EventArgs e)
        {
            try
            {
                var id = CloneCPLExhibit(hfSelectedExhibitID.Value, Session["UserID"].ToString(), Session["CollegeID"].ToString());
                rnMessage.Title = "Clone Exhibit";
                if (id == 0)
                {
                    rnLiteral.Text = $"Exhibit already exists.";
                }
                else
                {
                    rnLiteral.Text = $"Exhibit {hfSelectedAceID.Value} successfully cloned.";
                    HyperLink lnkClonedExhibit = new HyperLink();
                    lnkClonedExhibit.Text = $"Click here to view cloned Exhibit";
                    var url = $"Exhibits.aspx?ID={id}";
                    lnkClonedExhibit.NavigateUrl = TamperProofUrl.CreateTamperProofUrl(TamperProofUrl.GetBaseUrl() + $"{url}");
                    lnkClonedExhibit.Target = "_blank";
                    rnMessage.ContentContainer.Controls.Add(lnkClonedExhibit);
                    rgCPLExhibits.DataBind();
                }
                rnMessage.Show();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Clone button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rgCreditRecommendations_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "StudentIntake")
            {
                // Block credit recommendation access for read-only users
                if (_readOnly)
                {
                    string userRole = Session["RoleName"]?.ToString() ?? "Unknown";
                    ShowAccessRestrictedMessage(
                        "Credit Recommendations - Access Restricted",
                        $"<div style='text-align: center; padding: 20px;'>" +
                        $"<i class='fa fa-exclamation-triangle' style='font-size: 48px; color: #f39c12; margin-bottom: 15px;'></i>" +
                        $"<h3 style='color: #e74c3c; margin-bottom: 15px;'>Access Restricted</h3>" +
                        $"<p style='font-size: 16px; margin-bottom: 10px;'><strong>User Role:</strong> {userRole}</p>" +
                        $"<p style='font-size: 14px; line-height: 1.5; margin-bottom: 15px;'>" +
                        $"You have <strong>view-only access</strong> to this module. Credit recommendation functionality " +
                        $"is restricted to prevent unauthorized modifications.</p>" +
                        $"<p style='font-size: 14px; color: #7f8c8d;'>" +
                        $"Please contact your administrator if you need full access to this functionality.</p>" +
                        $"</div>"
                    );
                    return;
                }

                Session["SelectedCreditRecommendation"] = itemDetail["Criteria"].Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../military/StudentList.aspx") + "');", true);
            }
        }

        protected void sqlExhibits_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            e.Command.CommandTimeout = 720;
        }

        protected void rcbCollaborative_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hvCollaborative.Value = SetSelectedIndexChange("rcbCollaborative").ToString();
            sqlExhibits.DataBind();
            rgCPLExhibits.DataBind();
        }
        private Control FindControlRecursive(Control rootControl, string controlID)
        {
            if (rootControl.ID == controlID) return rootControl;

            foreach (Control controlToSearch in rootControl.Controls)
            {
                Control controlToReturn = FindControlRecursive(controlToSearch, controlID);
                if (controlToReturn != null) return controlToReturn;
            }
            return null;
        }

        public String SetSelectedIndexChange(string controlID)
        {
            RadComboBox listBox = (RadComboBox)FindControlRecursive(Page, controlID);
            int itemschecked = listBox.CheckedItems.Count;
            String[] DataFieldsArray = new String[itemschecked];
            var collection = listBox.CheckedItems;
            int i = 0;
            foreach (var item in collection)
            {
                String value = item.Value;
                DataFieldsArray[i] = value;
                i++;
            }
            return String.Join(",", DataFieldsArray);
        }

        protected void rgCoursesArticulated_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            if (e.CommandName == "View")
            {
                // Block view status access for read-only users
                if (_readOnly)
                {
                    string userRole = Session["RoleName"]?.ToString() ?? "Unknown";
                    ShowAccessRestrictedMessage(
                        "View Status - Access Restricted",
                        $"<div style='text-align: center; padding: 20px;'>" +
                        $"<i class='fa fa-lock' style='font-size: 48px; color: #e74c3c; margin-bottom: 15px;'></i>" +
                        $"<h3 style='color: #e74c3c; margin-bottom: 15px;'>Access Restricted</h3>" +
                        $"<p style='font-size: 16px; margin-bottom: 10px;'><strong>User Role:</strong> {userRole}</p>" +
                        $"<p style='font-size: 14px; line-height: 1.5; margin-bottom: 15px;'>" +
                        $"You have <strong>view-only access</strong> to this module. Articulation status viewing " +
                        $"functionality is restricted to prevent unauthorized access to detailed course information.</p>" +
                        $"<p style='font-size: 14px; color: #7f8c8d;'>" +
                        $"Please contact your administrator if you need full access to this functionality.</p>" +
                        $"</div>"
                    );
                    return;
                }

                showArticulation(Convert.ToInt32(itemDetail["ID"].Text), Convert.ToInt32(itemDetail["outline_id"].Text), itemDetail["AceID"].Text, itemDetail["Title"].Text, Convert.ToDateTime(itemDetail["TeamRevd"].Text), Convert.ToInt32(itemDetail["ExhibitID"].Text));
            }
        }

        protected void rgCoursesArticulated_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;

            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;

                LinkButton lbView = e.Item.FindControl("btnView") as LinkButton;
                lbView.Visible = false;
                if (dataBoundItem["ID"].Text != "0")
                {
                    // Hide view button for read-only users
                    lbView.Visible = !_readOnly;
                }

            }
        }

        public void showArticulation(int id, Int32 outline_id, String AceID, String Title, DateTime TeamRevd, int ExhibitID)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly=true&ExhibitID={5}", id.ToString(), outline_id.ToString(), AceID, Title.Replace("'", ""), TeamRevd.ToString(), ExhibitID) + "');", true);
        }

        private void ClearAllFilters()
        {
            try
            {
                // Clear session storage
                Session["ExhibitFilter"] = null;

                // Clear UI elements
                rtbKeyword.Text = string.Empty;

                // Clear grid filters
                foreach (GridColumn column in rgCPLExhibits.MasterTableView.RenderColumns)
                {
                    if (column is GridBoundColumn)
                    {
                        ((GridBoundColumn)column).CurrentFilterValue = string.Empty;
                        ((GridBoundColumn)column).CurrentFilterFunction = GridKnownFunction.NoFilter;
                    }
                }

                // Clear filter expression and sorting
                rgCPLExhibits.MasterTableView.FilterExpression = string.Empty;
                rgCPLExhibits.MasterTableView.SortExpressions.Clear();
                rgCPLExhibits.MasterTableView.ClearSelectedItems();

                // Rebind grid with paging enabled
                BindExhibits(true);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Clear filters", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        /// <summary>
        /// Helper method to display formatted access restricted messages
        /// </summary>
        /// <param name="title">The title of the notification</param>
        /// <param name="htmlContent">The HTML content to display</param>
        private void ShowAccessRestrictedMessage(string title, string htmlContent)
        {
            try
            {
                string userRole = Session["RoleName"]?.ToString() ?? "Faculty";

                // Create fitted popup design that uses existing text to fill the box properly
                string cleanPopup = $@"
                <div style='width: 100%; height: 100%; font-family: -apple-system, BlinkMacSystemFont, ""Segoe UI"", Roboto, sans-serif; color: #333; text-align: center; display: flex; flex-direction: column; justify-content: center; padding: 25px 20px; box-sizing: border-box; background: transparent;'>
                    
                    <h3 style='color: #dc3545; margin: 0 0 20px 0; font-size: 22px; font-weight: 600; line-height: 1.1;'>Access Restricted</h3>
                    
                    <div style='margin-bottom: 20px;'>
                        <span style='background: #e3f2fd; border-radius: 12px; padding: 6px 12px; font-size: 14px; font-weight: 500; color: #1976d2; display: inline-flex; align-items: center;'>
                            <svg width='14' height='14' viewBox='0 0 24 24' fill='currentColor' style='margin-right: 6px;'>
                                <path d='M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z'/>
                            </svg>
                            Current Role: {userRole}
                        </span>
                    </div>
                    
                    <p style='margin: 0 0 15px 0; font-size: 18px; line-height: 1.3; color: #333; font-weight: 500;'>You have view-only access to this module.</p>
                    
                    <p style='margin: 0 0 20px 0; font-size: 16px; line-height: 1.4; color: #666; padding: 0 10px;'>This functionality is restricted to prevent unauthorized modifications. You can view content but cannot make changes or access advanced features.</p>
                    
                    <p style='margin: 0; font-size: 14px; line-height: 1.3; color: #6c757d; font-style: italic;'>Please contact your administrator if you need full access to this functionality.</p>
                </div>";

                rnMessage.Title = "";  // Hide default title since we have custom header
                rnLiteral.Text = cleanPopup;
                rnMessage.Show();
            }
            catch (Exception ex)
            {
                // Fallback to simple text message if HTML rendering fails
                rnMessage.Title = "Access Restricted";
                rnMessage.Text = "You have view-only access to this module. Please contact your administrator for full access.";
                rnMessage.Show();
                Logger.LogException_Page(ex, "ShowAccessRestrictedMessage", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

    }
}
