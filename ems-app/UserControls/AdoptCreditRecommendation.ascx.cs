using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Reporting;
using Telerik.Web.UI;
using ems_app.Common.infrastructure;

namespace ems_app.UserControls
{
    public partial class AdoptCreditRecommendation : System.Web.UI.UserControl
    {
        NORCODataContext norco_db = new NORCODataContext();
        List<int> articulations = new List<int>();

        private int college_id = 0;
        private bool exclude_years = false;
        private int role_id = 0;
        private string user_name = "";
        private int user_id = 0;
        private bool only_implemented = false;
        private bool subjectcourse_cidnumber = false;
        private bool show_all = false;
        private string ace_id = "";
        public int RoleID
        {
            get { return role_id; }
            set { role_id = value; }
        }
        public int UserID
        {
            get { return user_id; }
            set { user_id = value; }
        }
        public string UserName
        {
            get { return user_name; }
            set { user_name = value; }
        }
        public int CollegeID
        {
            get { return college_id; }
            set { college_id = value; }
        }
        public bool ExcludeArticulationOverYears
        {
            get { return exclude_years; }
            set { exclude_years = value; }
        }

        public bool OnlyImplemented
        {
            get { return only_implemented; }
            set { only_implemented = value; }
        }

        public bool BySubjectCourseCIDNumber
        {
            get { return subjectcourse_cidnumber; }
            set { subjectcourse_cidnumber = value; }
        }
        public bool ShowAll
        {
            get { return show_all; }
            set { show_all = value; }
        }
        public string AceID
        {
            get { return ace_id; }
            set { ace_id = value; }
        }
        
        private bool read_only = false;
        public bool ReadOnly
        {
            get { return read_only; }
            set { read_only = value; }
        }
        public class GridFilters
        {
            public string GridID { get; set; }
            public string FilterExpression { get; set; }
            public List<ColumnFilter> ListOfColumnFilter { get; set; }
        }
        public class ColumnFilter
        {
            public string ColumnName { get; set; }
            public string CurrentFilterValue { get; set; }
            public GridKnownFunction CurrentFilterFunction { get; set; }
            public string AndCurrentFilterValue { get; set; }
            public GridKnownFunction AndCurrentFilterFunction { get; set; }
            public string[] ListOfFilterValues { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // SuperUser always has full access - no read-only restrictions
                bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
                if (isSuperUser)
                {
                    ReadOnly = false;
                }
                else
                {
                    // Only apply read-only for non-SuperUsers with Faculty/AO roles
                    ReadOnly = Session["RoleName"] != null && 
                              (Session["RoleName"].ToString() == "Faculty" || 
                               Session["RoleName"].ToString() == "Articulation Officer");
                }

                rchkExcludeOverYears.Checked = ExcludeArticulationOverYears;
                rchkShowAll.Checked = true;

                rchkOnlyImplemented.Checked = false;
                if (OnlyImplemented)
                {
                    rchkOnlyImplemented.Checked = true;
                }

                rchkOnlyImplemented.Checked = false;
                if (OnlyImplemented)
                {
                    rchkOnlyImplemented.Checked = true;
                }

                rchkSubjectCourseCIDNumber.Checked = false;
                if (BySubjectCourseCIDNumber)
                {
                    rchkSubjectCourseCIDNumber.Checked = true;
                }

                ToggleCID(true);
                //if (BySubjectCourseCIDNumber || (bool)rchkShowAll.Checked )
                //{

                //}
                //ToggleCID((bool)rchkSubjectCourseCIDNumber.Checked);

                hfOnlyImplemented.Value = OnlyImplemented.ToString();
                hfBySubjectCourseCIDNumber.Value = BySubjectCourseCIDNumber.ToString();

                rchkExcludeOverYears.Text += string.Format(" {0} years.", GlobalUtil.ReadSetting("ExcludeArticulationOverYears"));
                if (ExcludeArticulationOverYears)
                {
                    hfExcludeArticulationOverYears.Value = GlobalUtil.ReadSetting("ExcludeArticulationOverYears");
                } else
                {
                    hfExcludeArticulationOverYears.Value = "200";
                }

                sqlSubjects.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                sqlColleges.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();

                hvUserStage.Value = norco_db.GetStageIDByRoleId(Convert.ToInt32(CollegeID), Convert.ToInt32(RoleID)).ToString(); ;
                hvUserName.Value = UserName;
                hvUserID.Value = UserID.ToString();
                hvCollegeID.Value = CollegeID.ToString();

                if (AceID != null)
                {
                    //racbAdvancedSearch.Entries.Insert(0, new AutoCompleteBoxEntry(AceID));
                    hfAceID.Value = AceID;
                }

                // On first page load, track session variable with filter checkbox values
                if (Session["OnlyImplemented"] == null && Session["SubjectCourseCIDNumber"] == null && Session["ExcludeOverYears"] == null)
                {
                    Session["OnlyImplemented"] = rchkOnlyImplemented.Checked;
                    Session["SubjectCourseCIDNumber"] = rchkSubjectCourseCIDNumber.Checked;
                    Session["ExcludeOverYears"] = rchkExcludeOverYears.Checked;
                    SaveBaseFilters(rgOtherCollegeArticulations);
                    SaveFilters(rgOtherCollegeArticulations);
                }
                // Persist filter checkbox values 
                else
                {
                    rchkOnlyImplemented.Checked = (bool)Session["OnlyImplemented"];
                    rchkSubjectCourseCIDNumber.Checked = (bool)Session["SubjectCourseCIDNumber"];
                    rchkExcludeOverYears.Checked = (bool)Session["ExcludeOverYears"];
                    RestoreFilters(rgOtherCollegeArticulations);
                }

                // on first page load, track search bars
                if (Session["ExhibitIdAdoptionModuleSearchItems"] == null)
                {
                    Session["ExhibitIdAdoptionModuleSearchItems"] = "";
                }
                if (Session["CreditRecommendationSearchItems"] == null)
                {
                    Session["CreditRecommendationSearchItems"] = "";
                }

                setDataSource();
                setDataSourceSearch();
                setDataSourceACEID();

                // Apply read-only settings only for non-SuperUsers
                if (ReadOnly && !isSuperUser)
                {
                    ApplyReadOnlySettings();
                }
            }
        }

        private void ToggleCID(bool toggle)
        {
            rgOtherCollegeArticulations.MasterTableView.Columns.FindByUniqueName("CIDNumber").Display = toggle;
            rgOtherCollegeArticulations.MasterTableView.Columns.FindByUniqueName("Descriptor").Display = toggle;
            rgOtherCollegeArticulations.MasterTableView.Columns.FindByUniqueName("CourseCollege").Display = toggle;
        }

        private void ApplyReadOnlySettings()
        {
            // Hide adopt and view buttons in command item template for read-only users
            rgOtherCollegeArticulations.ItemCreated += (sender, e) =>
            {
                if (e.Item is GridCommandItem)
                {
                    var btnAdopt = e.Item.FindControl("btnAddOccupation");
                    if (btnAdopt != null)
                        btnAdopt.Visible = false;
                        
                    var btnView = e.Item.FindControl("btnView");
                    if (btnView != null)
                        btnView.Visible = false;
                }
            };
            
            // Hide checkboxes for read-only users
            var checkboxColumn = rgOtherCollegeArticulations.MasterTableView.GetColumn("CheckBoxTemplateColumn");
            if (checkboxColumn != null)
                checkboxColumn.Visible = false;
        }

        protected void rgOtherCollegeArticulations_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (ReadOnly)
                {
                    DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                    return;
                }
                if (e.CommandName == "View" || e.CommandName == "Adopt")
                {
                    ExecuteCommands(e.CommandName);
                }
                if (e.CommandName == "Clear")
                {
                    ClearAllFilters();
                }
            }
            catch (Exception ex)
            {
                DisplayMessagesControl.DisplayMessage(true, ex.ToString());
            }
        }

        protected void rgOtherCollegeArticulations_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.Item is GridGroupHeaderItem)
            {
                GridGroupHeaderItem groupHeader = (GridGroupHeaderItem)e.Item;
                {
                    groupHeader.DataCell.Text = groupHeader.DataCell.Text.Split(':')[1].ToString();
                }
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem gridItem = e.Item as GridDataItem;
                gridItem.ToolTip = "Click here to Adopt or View the Articulations for this Credit Recommendation";
            }
        }

        public void ConfirmAdopt(string articulation_list, int user_id, int college_id, int width, int height, string exclude, string subject_cid, string only_implemented)
        {
            string url;
            url = String.Format("/modules/popups/ConfirmAdoptCreditRecommendations.aspx?ArticulationList={0}&UserID={1}&CollegeID={2}&Exclude={3}&SubjectCID={4}&OnlyImplemented={5}", articulation_list, user_id, college_id, exclude, subject_cid, only_implemented);
            RadWindowManagerAdp.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, width, height, "OnClientShowHandler"));
        }

        protected void rcmAdoptArticulations_ItemClick(object sender, RadMenuEventArgs e)
        {
            try
            {
                if (ReadOnly)
                {
                    DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                    return;
                }
                ExecuteCommands(e.Item.Value);
            }
            catch (Exception ex)
            {
                DisplayMessagesControl.DisplayMessage(true, ex.ToString());
            }
        }

        public void ExecuteCommands(string command)
        {
            var user_id = Convert.ToInt32(hvUserID.Value);
            var college_id = Convert.ToInt32(hvCollegeID.Value);

            try
            {
                // Check for read-only access if attempting to adopt
                if (ReadOnly && command == "Adopt")
                {
                    DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                    return;
                }
                
                // go through each articulation group
                foreach (GridDataItem articulationGroup in rgOtherCollegeArticulations.Items)
                {
                    // go through the inner radgrid
                    GridNestedViewItem singleArticulations = articulationGroup.ChildItem as GridNestedViewItem;
                    if (singleArticulations != null)
                    {
                        // Find the inner RadGrid (rgArticulations)
                        RadGrid rgArticulations = singleArticulations.FindControl("rgArticulations") as RadGrid;
                        if (rgArticulations != null)
                        {
                            // Loop through the selected items of the inner RadGrid
                            foreach (GridDataItem articulation in rgArticulations.SelectedItems)
                            {
                                string articulationID = articulation["id"].Text;
                                articulations.Add(Convert.ToInt32(articulationID));
                            }
                        }
                    }
                }
                if (articulations.Count <= 0)
                {
                    DisplayMessagesControl.DisplayMessage(false, "Select an Articulation.");
                }
                else
                {
                    if (command == "Adopt")
                    {
                        ConfirmAdopt(string.Join(",", articulations), user_id, college_id, 1000, 700, hfExcludeArticulationOverYears.Value, rchkSubjectCourseCIDNumber.Checked.ToString(), rchkOnlyImplemented.Checked.ToString());
                        rgOtherCollegeArticulations.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayMessagesControl.DisplayMessage(true, ex.ToString());
            }
        }
        // Lines 267-289 Commented on 3/16/22 per Beto's latest version ***
        //public static DataTable GetSelectedArticulations(int college_id, int outline_id, string selected_criteria, bool only_implemented, bool subject_course_cidnumber, int exclude_years)
        //{
        //    DataTable myDataTable = new DataTable();
        //    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
        //    conn.Open();
        //    try
        //    {
        //        SqlCommand cmd = new SqlCommand("GetAdoptCreditRecommendationArticulations", conn);
        //        cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = college_id;
        //        cmd.Parameters.Add("@outline_id", SqlDbType.Int).Value = outline_id;
        //        cmd.Parameters.Add("@selected_criteria", SqlDbType.VarChar).Value = selected_criteria;
        //        cmd.Parameters.Add("@OnlyImplemented", SqlDbType.Bit).Value = only_implemented;
        //        cmd.Parameters.Add("@BySubjectCourseNumberorCIDNumber", SqlDbType.Bit).Value = subject_course_cidnumber;
        //       cmd.Parameters.Add("@ExcludeArticulationOverYears", SqlDbType.Int).Value = exclude_years;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        SqlDataAdapter adp = new SqlDataAdapter(cmd);
        //        adp.Fill(myDataTable);
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //    return myDataTable;
        //}

        //public void showArticulations(string selected_criteria, int outline_id, int width, int height)
        //{
        //    var urlPage = "/modules/popups/AdoptCreditRecommendationArticulations.aspx";
        //    var url = String.Format("{0}?selected_criteria={1}&outline_id={2}", urlPage, selected_criteria.ToString(), outline_id.ToString());
        //    RadWindowManagerAdopt.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, width, height));
        //}

        public void showArticulations(string selected_criteria, int outline_id, int width, int height)
        {
            var urlPage = "/modules/popups/AdoptCreditRecommendationArticulations.aspx";
            var url = String.Format("{0}?selected_criteria={1}&outline_id={2}&exclude={3}&subject_cid={4}&only_implemented={5}", urlPage, selected_criteria.ToString(), outline_id.ToString(), hfExcludeArticulationOverYears.Value, rchkSubjectCourseCIDNumber.Checked.ToString(), rchkOnlyImplemented.Checked.ToString());
            RadWindowManagerAdopt.Windows.Add(GlobalUtil.CreateRadWindow(url, true, false, false, width, height));
        }

        private void setDataSource()
        {
            sqlOtherCollegeArticulations.SelectParameters["CollegeID"].DefaultValue = hvCollegeID.Value;
            sqlOtherCollegeArticulations.SelectParameters["ExcludeArticulationOverYears"].DefaultValue = hfExcludeArticulationOverYears.Value;
            sqlOtherCollegeArticulations.SelectParameters["OnlyImplemented"].DefaultValue = rchkOnlyImplemented.Checked.ToString();
            sqlOtherCollegeArticulations.SelectParameters["BySubjectCourseNumberorCIDNumber"].DefaultValue = rchkSubjectCourseCIDNumber.Checked.ToString();
            sqlOtherCollegeArticulations.SelectParameters["ShowAll"].DefaultValue = rchkShowAll.Checked.ToString();
            sqlOtherCollegeArticulations.SelectParameters["CreditRecommendation"].DefaultValue = Session["CreditRecommendationSearchItems"] as string;
            sqlOtherCollegeArticulations.SelectParameters["AceIDs"].DefaultValue = Session["ExhibitIdAdoptionModuleSearchItems"] as string;
            sqlOtherCollegeArticulations.DataBind();
            rgOtherCollegeArticulations.DataBind();
        }

        private void setDataSourceSearch()
        {
            sqlCriteria.SelectParameters["CollegeID"].DefaultValue = hvCollegeID.Value;
            sqlCriteria.SelectParameters["ExcludeArticulationOverYears"].DefaultValue = hfExcludeArticulationOverYears.Value;
            sqlCriteria.SelectParameters["OnlyImplemented"].DefaultValue = rchkOnlyImplemented.Checked.ToString();
            sqlCriteria.SelectParameters["BySubjectCourseNumberorCIDNumber"].DefaultValue = rchkSubjectCourseCIDNumber.Checked.ToString();
            sqlCriteria.SelectParameters["ShowAll"].DefaultValue = rchkShowAll.Checked.ToString();
            sqlCriteria.SelectParameters["CreditRecommendation"].DefaultValue = hfCreditRecommendation.Value;
            sqlCriteria.SelectParameters["AceIDs"].DefaultValue = hfAceID.Value;
            sqlCriteria.DataBind();
        }
        private void setDataSourceACEID()
        {
            sqlAdvancedSearch.SelectParameters["CollegeID"].DefaultValue = hvCollegeID.Value;
            sqlAdvancedSearch.SelectParameters["ExcludeArticulationOverYears"].DefaultValue = hfExcludeArticulationOverYears.Value;
            sqlAdvancedSearch.SelectParameters["OnlyImplemented"].DefaultValue = rchkOnlyImplemented.Checked.ToString();
            sqlAdvancedSearch.SelectParameters["BySubjectCourseNumberorCIDNumber"].DefaultValue = rchkSubjectCourseCIDNumber.Checked.ToString();
            sqlAdvancedSearch.SelectParameters["ShowAll"].DefaultValue = rchkShowAll.Checked.ToString();
            sqlAdvancedSearch.DataBind();
        }

        protected void rchkOnlyImplemented_CheckedChanged(object sender, EventArgs e)
        {
            Session["OnlyImplemented"] = rchkOnlyImplemented.Checked;
            setDataSource();
            setDataSourceSearch();
            setDataSourceACEID();
        }

        protected void rchkSubjectCourseCIDNumber_CheckedChanged(object sender, EventArgs e)
        {
            Session["SubjectCourseCIDNumber"] = rchkSubjectCourseCIDNumber.Checked;
            setDataSource();
            setDataSourceSearch();
            setDataSourceACEID();
            //ToggleCID((bool)rchkSubjectCourseCIDNumber.Checked);
        }

        protected void rchkExcludeOverYears_CheckedChanged(object sender, EventArgs e)
        {
            Session["ExcludeOverYears"] = rchkExcludeOverYears.Checked;
            if ((bool)rchkExcludeOverYears.Checked)
            {
                hfExcludeArticulationOverYears.Value = GlobalUtil.ReadSetting("ExcludeArticulationOverYears");
            }
            else
            {
                hfExcludeArticulationOverYears.Value = "200";
            }
        }
        protected void rchkShowAll_CheckedChanged(object sender, EventArgs e)
        {
            setDataSource();
            setDataSourceSearch();
            setDataSourceACEID();
            //ToggleCID(true);
        }

        protected void rbSearch_Click(object sender, EventArgs e)
        {
            List<string> creditRecommendations = new List<string>();
            List<string> aceIDs = new List<string>();
            hfCreditRecommendation.Value = "";
            hfAceID.Value = "";
            if (cboAdvancedSearch.CheckedItems.Count > 0)
            {
                foreach (RadComboBoxItem item in cboAdvancedSearch.CheckedItems)
                {
                    aceIDs.Add(item.Value.Trim());
                }
                aceIDs.Distinct().ToList();
                hfAceID.Value = string.Join("|", aceIDs);
                Session["ExhibitIdAdoptionModuleSearchItems"] = string.Join("|", aceIDs);
            }
            else
            {
                Session["ExhibitIdAdoptionModuleSearchItems"] = "";
            }
            if (cboCriteria.CheckedItems.Count > 0)
            {
                foreach (RadComboBoxItem item in cboCriteria.CheckedItems)
                {
                    creditRecommendations.Add(item.Value.Trim());
                }
                creditRecommendations.Distinct().ToList();
                hfCreditRecommendation.Value = string.Join("|", creditRecommendations);
                Session["CreditRecommendationSearchItems"] = string.Join("|", creditRecommendations);
            }
            else
            {
                Session["CreditRecommendationSearchItems"] = "";
            }
            setDataSource();
        }

        protected void rcbCboCriteria_OnPreRender(object sender, EventArgs e)
        {
            if (Session["CreditRecommendationSearchItems"] != null)
            {
                string[] creditRecommendations = Session["CreditRecommendationSearchItems"].ToString().Split('|');
                foreach (RadComboBoxItem item in cboCriteria.Items)
                {
                    if (creditRecommendations.Contains(item.Value))
                    {
                        item.Checked = true;
                    }
                }
            }
        }

        protected void rcbCboAdvancedSearch_OnPreRender(object sender, EventArgs e)
        {
            if (Session["ExhibitIdAdoptionModuleSearchItems"] != null)
            {
                string[] aceIDs = Session["ExhibitIdAdoptionModuleSearchItems"].ToString().Split('|');
                foreach (RadComboBoxItem item in cboAdvancedSearch.Items)
                {
                    if (aceIDs.Contains(item.Value))
                    {
                        item.Checked = true;
                    }
                }
            }
        }

        protected void rbClear_Click(object sender, EventArgs e)
        {
            hfAceID.Value = "";
            hfCreditRecommendation.Value = "";
            cboAdvancedSearch.ClearCheckedItems();
            cboAdvancedSearch.Text = String.Empty;
            cboCriteria.ClearCheckedItems();
            cboCriteria.Text = String.Empty;
            // set to default checkbox filter values (when first page loads)
            Session["OnlyImplemented"] = true;
            Session["SubjectCourseCIDNumber"] = false;
            Session["ExcludeOverYears"] = false;
            Session["CreditRecommendationSearchItems"] = "";
            Session["ExhibitIdAdoptionModuleSearchItems"] = "";
            rchkOnlyImplemented.Checked = (bool)Session["OnlyImplemented"];
            rchkSubjectCourseCIDNumber.Checked = (bool)Session["SubjectCourseCIDNumber"];
            rchkExcludeOverYears.Checked = (bool)Session["ExcludeOverYears"];
            // set to default table filter values (when first page loads)
            RestoreBaseFilters(rgOtherCollegeArticulations);
            SaveFilters(rgOtherCollegeArticulations);
            setDataSource();
            setDataSourceSearch();
            setDataSourceACEID();
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            //setup properties for the data export
            rgOtherCollegeArticulations.ExportSettings.ExportOnlyData = true;
            rgOtherCollegeArticulations.ExportSettings.OpenInNewWindow = true;
            rgOtherCollegeArticulations.ExportSettings.IgnorePaging = true;
            rgOtherCollegeArticulations.ExportSettings.HideNonDataBoundColumns = true;
            rgOtherCollegeArticulations.ExportSettings.UseItemStyles = false;
            foreach (GridGroupHeaderItem groupItem in rgOtherCollegeArticulations.MasterTableView.GetItems(GridItemType.GroupHeader))
            {
                groupItem.Visible = false;
            }
            rgOtherCollegeArticulations.MasterTableView.ExportToExcel();
        }

        protected void rgArticulations_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem )
            {
                GridDataItem item = e.Item as GridDataItem;
                HyperLink hp = (HyperLink)item.FindControl("hlExhibit");
                HyperLink hpAceID = (HyperLink)item.FindControl("hlAceExhibit");
                
                bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
                
                if (ReadOnly && !isSuperUser)
                {
                    // Make links non-clickable for read-only users (but not SuperUser)
                    hp.NavigateUrl = "#";
                    hp.Text = item["Title"].Text + " (View Only)";
                    hp.CssClass = "text-muted";
                    hp.ToolTip = "View only access - link disabled";
                    
                    hpAceID.NavigateUrl = "#";
                    hpAceID.Text = item["AceID"].Text + " (View Only)";
                    hpAceID.CssClass = "text-muted";
                    hpAceID.ToolTip = "View only access - link disabled";
                }
                else
                {
                    // SuperUser and non-read-only users get full functionality
                    hp.NavigateUrl = $"javascript:showExhibitInfo('{item["ExhibitID"].Text}','{item["SelectedCriteria"].Text}')";
                    hp.Text = item["Title"].Text;
                    hpAceID.NavigateUrl = $"javascript:showExhibitInfo('{item["ExhibitID"].Text}','{item["SelectedCriteria"].Text}')";
                    hpAceID.Text = item["AceID"].Text;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            hfAceID.Value = "";
            hfCreditRecommendation.Value = "";
            cboAdvancedSearch.ClearCheckedItems();
            cboAdvancedSearch.Text = String.Empty;
            cboCriteria.ClearCheckedItems();
            cboCriteria.Text = String.Empty;
            // set to default checkbox filter values (when first page loads)
            Session["OnlyImplemented"] = true;
            Session["SubjectCourseCIDNumber"] = false;
            Session["ExcludeOverYears"] = false;
            rchkOnlyImplemented.Checked = (bool)Session["OnlyImplemented"];
            rchkSubjectCourseCIDNumber.Checked = (bool)Session["SubjectCourseCIDNumber"];
            rchkExcludeOverYears.Checked = (bool)Session["ExcludeOverYears"];
            // set to default table filter values (when first page loads)
            RestoreBaseFilters(rgOtherCollegeArticulations);
            SaveFilters(rgOtherCollegeArticulations);
            setDataSource();
            setDataSourceSearch();
            setDataSourceACEID();
            ClearAllFilters();
        }
        private void ClearAllFilters()
        {
            rgOtherCollegeArticulations.MasterTableView.SortExpressions.Clear();
            rgOtherCollegeArticulations.DataBind();
            rgOtherCollegeArticulations.MasterTableView.ClearSelectedItems();

        }

        protected void rgOtherCollegeArticulations_SaveFilters(object sender, EventArgs e)
        {
            foreach (GridDataItem articulationGroup in rgOtherCollegeArticulations.MasterTableView.Items)
            {
                // change checkbox and selected status of each single articulation in the articulation group 
                GridNestedViewItem singleArticulations = articulationGroup.ChildItem as GridNestedViewItem;
                if (singleArticulations != null)
                {
                    // Find the inner RadGrid (rgArticulations)
                    RadGrid rgArticulations = singleArticulations.FindControl("rgArticulations") as RadGrid;
                    if (rgArticulations != null)
                    {
                        articulationGroup["ArticulationsCount"].Text = rgArticulations.Items.Count.ToString();
                    }
                }

            }
            SaveFilters(rgOtherCollegeArticulations);
        }

        private void SaveFilters(RadGrid grid)
        {
            GridFilters storedFilters = new GridFilters();

            storedFilters.GridID = grid.ID;
            storedFilters.FilterExpression = grid.MasterTableView.FilterExpression;
            storedFilters.ListOfColumnFilter = new List<ColumnFilter>();
            foreach (GridColumn column in grid.MasterTableView.RenderColumns.Where(x => x.SupportsFiltering()))
            {
                ColumnFilter columnFilter = new ColumnFilter();

                columnFilter.ColumnName = column.UniqueName;
                columnFilter.CurrentFilterValue = column.CurrentFilterValue;
                columnFilter.CurrentFilterFunction = column.CurrentFilterFunction;
                columnFilter.AndCurrentFilterValue = column.AndCurrentFilterValue;
                columnFilter.AndCurrentFilterFunction = column.AndCurrentFilterFunction;
                columnFilter.ListOfFilterValues = column.ListOfFilterValues;

                storedFilters.ListOfColumnFilter.Add(columnFilter);
            }
            Session[grid.ID] = storedFilters;
        }

        private void SaveBaseFilters(RadGrid grid)
        {
            GridFilters storedFilters = new GridFilters();

            storedFilters.GridID = grid.ID;
            storedFilters.FilterExpression = grid.MasterTableView.FilterExpression;
            storedFilters.ListOfColumnFilter = new List<ColumnFilter>();
            foreach (GridColumn column in grid.MasterTableView.RenderColumns.Where(x => x.SupportsFiltering()))
            {
                ColumnFilter columnFilter = new ColumnFilter();

                columnFilter.ColumnName = column.UniqueName;
                columnFilter.CurrentFilterValue = column.CurrentFilterValue;
                columnFilter.CurrentFilterFunction = column.CurrentFilterFunction;
                columnFilter.AndCurrentFilterValue = column.AndCurrentFilterValue;
                columnFilter.AndCurrentFilterFunction = column.AndCurrentFilterFunction;
                columnFilter.ListOfFilterValues = column.ListOfFilterValues;

                storedFilters.ListOfColumnFilter.Add(columnFilter);
            }
            Session["base_" + grid.ID] = storedFilters;
        }

        private void RestoreFilters(RadGrid grid)
        {
            if (Session[grid.ID] == null) return;

            GridFilters storedFilters = Session[grid.ID] as GridFilters;

            if (storedFilters == null) return;

            grid.MasterTableView.FilterExpression = storedFilters.FilterExpression;

            foreach (ColumnFilter colFilter in storedFilters.ListOfColumnFilter)
            {
                GridColumn col = grid.MasterTableView.GetColumn(colFilter.ColumnName);

                col.CurrentFilterValue = colFilter.CurrentFilterValue;
                col.CurrentFilterFunction = colFilter.CurrentFilterFunction;
                col.AndCurrentFilterValue = colFilter.AndCurrentFilterValue;
                col.AndCurrentFilterFunction = colFilter.AndCurrentFilterFunction;
                col.ListOfFilterValues = colFilter.ListOfFilterValues;
            }
            //Session[grid.ID] = null; //Only clear the session if you're sure the filters are no longer needed.
            grid.Rebind();
        }

        private void RestoreBaseFilters(RadGrid grid)
        {
            if (Session["base_" + grid.ID] == null) return;

            GridFilters storedFilters = Session["base_" + grid.ID] as GridFilters;

            if (storedFilters == null) return;

            grid.MasterTableView.FilterExpression = storedFilters.FilterExpression;

            foreach (ColumnFilter colFilter in storedFilters.ListOfColumnFilter)
            {
                GridColumn col = grid.MasterTableView.GetColumn(colFilter.ColumnName);

                col.CurrentFilterValue = colFilter.CurrentFilterValue;
                col.CurrentFilterFunction = colFilter.CurrentFilterFunction;
                col.AndCurrentFilterValue = colFilter.AndCurrentFilterValue;
                col.AndCurrentFilterFunction = colFilter.AndCurrentFilterFunction;
                col.ListOfFilterValues = colFilter.ListOfFilterValues;
            }
            //Session[grid.ID] = null; //Only clear the session if you're sure the filters are no longer needed.
            grid.Rebind();
        }

        protected void selectSingleArticulationGroup_OnCheckedChanged(object sender, EventArgs e)
        {
            // Prevent selection in read-only mode (SuperUser always allowed)
            bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
            if (ReadOnly && !isSuperUser)
            {
                DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                return;
            }
            
            ((sender as System.Web.UI.WebControls.CheckBox).NamingContainer as GridItem).Selected = (sender as System.Web.UI.WebControls.CheckBox).Checked;
            bool checkHeader = true;
            // go through each articulation group
            foreach (GridDataItem articulationGroup in rgOtherCollegeArticulations.MasterTableView.Items)
            {
                // if an articulation group is unchecked, uncheck the selectAllArticulationGroups Header checkbox 
                // and deselect all singular articulations
                if (!(articulationGroup.FindControl("selectSingleArticulationGroup") as System.Web.UI.WebControls.CheckBox).Checked)
                {
                    // uncheck the selectAllArticulationGroups Header checkbox 
                    checkHeader = false;
                    // and deselect all singular articulations
                    // go through the inner radgrid
                    GridNestedViewItem singleArticulations = articulationGroup.ChildItem as GridNestedViewItem;
                    if (singleArticulations != null)
                    {
                        // Find the inner RadGrid (rgArticulations)
                        RadGrid rgArticulations = singleArticulations.FindControl("rgArticulations") as RadGrid;
                        if (rgArticulations != null)
                        {
                            // Loop through the selected items of the inner RadGrid
                            foreach (GridDataItem articulation in rgArticulations.SelectedItems)
                            {
                                (articulation.FindControl("selectSingleArticulation") as System.Web.UI.WebControls.CheckBox).Checked = false;
                                articulation.Selected = false;
                            }
                        }
                    }
                }
                else
                {
                    GridNestedViewItem singleArticulations = articulationGroup.ChildItem as GridNestedViewItem;
                    if (singleArticulations != null)
                    {
                        // Find the inner RadGrid (rgArticulations)
                        RadGrid rgArticulations = singleArticulations.FindControl("rgArticulations") as RadGrid;
                        if (rgArticulations != null)
                        {
                            // Loop through the selected items of the inner RadGrid
                            foreach (GridDataItem articulation in rgArticulations.Items)
                            {
                                (articulation.FindControl("selectSingleArticulation") as System.Web.UI.WebControls.CheckBox).Checked = true;
                                articulation.Selected = true;
                            }
                        }
                    }
                }
            }
            GridHeaderItem headerItem = rgOtherCollegeArticulations.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            (headerItem.FindControl("selectAllArticulationGroups") as System.Web.UI.WebControls.CheckBox).Checked = checkHeader;
        }

        protected void selectAllArticulationGroups_OnCheckedChanged(object sender, EventArgs e)
        {
            // Prevent selection in read-only mode (SuperUser always allowed)
            bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
            if (ReadOnly && !isSuperUser)
            {
                DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                return;
            }
            
            System.Web.UI.WebControls.CheckBox selectAllArticulationGroupsCheckbox = sender as System.Web.UI.WebControls.CheckBox;
            // go through each articulation group
            foreach (GridDataItem articulationGroup in rgOtherCollegeArticulations.MasterTableView.Items)
            {
                // change checkbox and selected status of articulation group
                (articulationGroup.FindControl("selectSingleArticulationGroup") as System.Web.UI.WebControls.CheckBox).Checked = selectAllArticulationGroupsCheckbox.Checked;
                articulationGroup.Selected = selectAllArticulationGroupsCheckbox.Checked;
                // change checkbox and selected status of each single articulation in the articulation group 
                GridNestedViewItem singleArticulations = articulationGroup.ChildItem as GridNestedViewItem;
                if (singleArticulations != null)
                {
                    // Find the inner RadGrid (rgArticulations)
                    RadGrid rgArticulations = singleArticulations.FindControl("rgArticulations") as RadGrid;
                    if (rgArticulations != null)
                    {
                        // Loop through the selected items of the inner RadGrid
                        foreach (GridDataItem articulation in rgArticulations.Items)
                        {
                            // udpate checkbox and selected status of single articulation
                            (articulation.FindControl("selectSingleArticulation") as System.Web.UI.WebControls.CheckBox).Checked = selectAllArticulationGroupsCheckbox.Checked;
                            articulation.Selected = selectAllArticulationGroupsCheckbox.Checked;
                        }
                    }
                }
            }
        }

        protected void selectSingleArticulation_OnCheckedChanged(object sender, EventArgs e)
        {
            // Prevent selection in read-only mode (SuperUser always allowed)
            bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
            if (ReadOnly && !isSuperUser)
            {
                DisplayMessagesControl.DisplayMessage(false, "You have view-only access to this module.");
                return;
            }
            
            System.Web.UI.WebControls.CheckBox singleArticulationCheckbox = sender as System.Web.UI.WebControls.CheckBox;
            // Find the corresponding GridDataItem
            GridDataItem singleArticulation = singleArticulationCheckbox.NamingContainer as GridDataItem;
            if (singleArticulation != null)
            {
                // Set the selected status of the row based on the CheckBox state
                singleArticulation.Selected = singleArticulationCheckbox.Checked;
            }
            // check if the whole articulation group it is in is all checked (if so, checkbox the articulation group checkbox and selected)
            RadGrid articulationGroup = singleArticulation.OwnerTableView.OwnerGrid;
            if (articulationGroup.Items.Count == articulationGroup.SelectedItems.Count)
            {
                // Find the parent GridDataItem that contains the nested grid
                GridNestedViewItem parentItem = articulationGroup.NamingContainer as GridNestedViewItem;
                if (parentItem != null)
                {
                    // find the specific row the articulation group is in within the WHOLE table
                    GridDataItem parentDataItem = parentItem.ParentItem as GridDataItem;
                    if (parentDataItem != null)
                    {
                        (parentDataItem.FindControl("selectSingleArticulationGroup") as System.Web.UI.WebControls.CheckBox).Checked = true;
                        parentDataItem.Selected = true;
                    }
                }
            }
            else
            {
                // Find the parent GridDataItem that contains the nested grid
                GridNestedViewItem parentItem = articulationGroup.NamingContainer as GridNestedViewItem;
                if (parentItem != null)
                {
                    // find the specific row the articulation group is in within the WHOLE table
                    GridDataItem parentDataItem = parentItem.ParentItem as GridDataItem;
                    if (parentDataItem != null)
                    {
                        (parentDataItem.FindControl("selectSingleArticulationGroup") as System.Web.UI.WebControls.CheckBox).Checked = false;
                        parentDataItem.Selected = false;
                    }
                }
            }
            // check if all articulation groups are checked (if so, checkbox the selectAllArticulationGroups checkbox)
            bool checkHeader = true;
            // go through each articulation group
            foreach (GridDataItem articGroup in rgOtherCollegeArticulations.MasterTableView.Items)
            {
                // if an articulation group is unchecked, uncheck the selectAllArticulationGroups Header checkbox 
                // and deselect all singular articulations
                if (!(articGroup.FindControl("selectSingleArticulationGroup") as System.Web.UI.WebControls.CheckBox).Checked)
                {
                    // uncheck the selectAllArticulationGroups Header checkbox 
                    checkHeader = false;
                }
            }
            GridHeaderItem headerItem = rgOtherCollegeArticulations.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            (headerItem.FindControl("selectAllArticulationGroups") as System.Web.UI.WebControls.CheckBox).Checked = checkHeader;
        }
    }
}