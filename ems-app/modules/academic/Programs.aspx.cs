using ems_app.Common.infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.modules.academic
{
    public partial class Programs : System.Web.UI.Page
    {
        static int _MenuID = 35;
        private bool _readOnly = false;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user role should have read-only access, but allow superusers full access
            _readOnly = Session["RoleName"] != null && 
                       (Session["RoleName"].ToString() == "Faculty" || 
                        Session["RoleName"].ToString() == "Articulation Officer") &&
                       !(Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]));
            
            Logger.LogException(null,
                        "Access detected",
                        "",
                        4,
                        _MenuID,
                        Int32.Parse(Session["UserID"].ToString()),
                        null);
                        
            // Show read-only banner if applicable
            var banner = FindControlRecursive(Page, "readOnlyBanner") as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (banner != null)
            {
                banner.Visible = _readOnly;
            }

            // Apply read-only settings if needed
            if (_readOnly)
            {
                ApplyReadOnlySettings();
            }
        }
        
        private void ApplyReadOnlySettings()
        {
            // Hide edit buttons in command item template for read-only users
            rgPrograms.ItemCreated += (sender, e) =>
            {
                if (e.Item is GridCommandItem)
                {
                    var btnEditProgram = e.Item.FindControl("btnEditProgram");
                    var btnRequirements = e.Item.FindControl("btnRequirements");
                    
                    if (btnEditProgram != null)
                        btnEditProgram.Visible = false;
                    if (btnRequirements != null)
                        btnRequirements.Visible = false;
                }
            };
        }

        private void DisplayMessage(bool isError, string text)
        {
            Label label = (isError) ? this.Label1 : this.Label2;
            label.Text = text;
            RadToolTip1.Show();
        }

        protected void rgPrograms_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                grid.ExportToExcel();
            }
            if (e.CommandName == "PrintProgramAll")
            {
                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../reports/ProgramReport.aspx?print_type=all&college_id={0}", Session["CollegeID"].ToString() ), true, true, false, 1000, 600));
            }
            if (e.CommandName == "Clear")
            {
                ClearAllFilters();
            }
            if (e.CommandName == "EditProgram" || e.CommandName == "PrintProgram" || e.CommandName == "PrintProgramShort" || e.CommandName == "EditRequirements")
            {
                // Block edit commands for read-only users
                if (_readOnly && (e.CommandName == "EditProgram" || e.CommandName == "EditRequirements"))
                {
                    DisplayMessage(false, "You have view-only access to this module.");
                    return;
                }
                
                if (grid.SelectedItems.Count <= 0)
                {
                    DisplayMessage(false, Resources.Messages.SelectProgram);
                }
                else
                {
                    foreach (GridDataItem itemDetail in grid.Items)
                    {
                        if (itemDetail.Selected)
                        {
                            if (e.CommandName == "EditProgram")
                            {
                                // Add read-only parameter for Faculty and AO roles
                                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../popups/Program.aspx?program_id={0}&program={1}&ReadOnly={2}", 
                                    itemDetail["program_id"].Text, 
                                    itemDetail["program"].Text,
                                    _readOnly.ToString()), true, true, false, 1200, 600));
                            }
                            if (e.CommandName == "EditRequirements")
                            {
                                // Add read-only parameter for Faculty and AO roles
                                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../popups/Requirements.aspx?program_id={0}&program={1}&ReadOnly={2}", 
                                    itemDetail["program_id"].Text, 
                                    itemDetail["program"].Text + " - " + itemDetail["description"].Text,
                                    _readOnly.ToString()), true, true, false, 1200, 600));
                            }
                            if (e.CommandName == "PrintProgram")
                            {
                                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../reports/ProgramReport.aspx?program_id={0}&print_type=full", itemDetail["program_id"].Text), true, true, false, 1000, 600));
                            }
                            if (e.CommandName == "PrintProgramShort")
                            {
                                RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(String.Format("../reports/ProgramReport.aspx?program_id={0}&print_type=short", itemDetail["program_id"].Text), true, true, false, 1000, 600));
                            }
                        }
                    }
                }
            }
        }

        private void ClearAllFilters()
        {
            rgPrograms.MasterTableView.SortExpressions.Clear();
            rgPrograms.DataBind();
            rgPrograms.MasterTableView.ClearSelectedItems();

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
    }
}