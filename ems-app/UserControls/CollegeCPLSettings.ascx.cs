using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace ems_app.UserControls
{
    public partial class CollegeCPLSettings : System.Web.UI.UserControl
    {
        int collegeID = 0;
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
            if (!IsPostBack)
            {
                hfCollegeID.Value = CollegeID.ToString();
                hfUserID.Value = Session["UserID"].ToString();
                LoadUIConfig(CollegeID);
            }
            if (Session["SelectedTabIndex"] != null)
            {
                int selectedIndex = (int)Session["SelectedTabIndex"];
                rtCollegeUI.SelectedIndex = selectedIndex;
                RadMultiPage1.SelectedIndex = selectedIndex;
            }
        }

        public class UIConfig
        {
            public int CollegeID { get; set; }
            public string LogoUrl { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Website { get; set; }
            public string HeaderBackgroundColor { get; set; } = "#F3F4F6";
            public string HeaderFontColor { get; set; } = "#FFFFFF";
            public string CompBackgroundColor { get; set; } = "#F3F4F6";
            public string CompFontColor { get; set; } = "#000000";
            public string PanelBackgroundColor { get; set; }
            public string PanelFontColor { get; set; }
            public string CompHoverFontColor { get; set; }
            public string TableRowFontColor { get; set; } = "#000000";
            public string TableRowBackgroundColor { get; set; }
            public string CompHoverBackgroundColor { get; set; }
            public string TableHeaderBackgroundColor { get; set; } = "#F3F4F6";
            public string TableHeaderFontColor { get; set; } = "#FFFFFF";
            public string LinkColor { get; set; } = "#000000";
            public string LinkHoverColor { get; set; } = "#F3F4F6";
            public string BodyBackground { get; set; } = "#FFFFFF";
            public string BodyFontColor { get; set; } = "#000000";
            public bool? HideCollegeName { get; set; }
            public string Slug { get; set; }
            public string WebsiteText { get; set; }
            public bool? HideLogo { get; set; }
            public UIConfig() { }
        }
        public class DatabaseHandler
        {
            private string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            public UIConfig GetUIConfig(int collegeID)
            {
                UIConfig config = new UIConfig();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("GetUIConfigByCollegeID", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CollegeID", collegeID);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        config = new UIConfig
                        {
                            CollegeID = (int)reader["CollegeID"],
                            LogoUrl = reader["LogoUrl"] as string,
                            Email = reader["Email"] as string,
                            PhoneNumber = reader["PhoneNumber"] as string,
                            Website = reader["Website"] as string,
                            HeaderBackgroundColor = reader["HeaderBackgroundColor"] as string ?? config.HeaderBackgroundColor,
                            HeaderFontColor = reader["HeaderFontColor"] as string ?? config.HeaderFontColor,
                            CompBackgroundColor = reader["CompBackgroundColor"] as string ?? config.CompBackgroundColor,
                            CompFontColor = reader["CompFontColor"] as string ?? config.CompFontColor,
                            PanelBackgroundColor = reader["PanelBackgroundColor"] as string ?? config.PanelBackgroundColor,
                            PanelFontColor = reader["PanelFontColor"] as string ?? config.PanelFontColor,
                            CompHoverFontColor = reader["CompHoverFontColor"] as string,
                            TableRowFontColor = reader["TableRowFontColor"] as string ?? config.TableRowFontColor,
                            TableRowBackgroundColor = reader["TableRowBackgroundColor"] as string ?? config.TableRowBackgroundColor,
                            CompHoverBackgroundColor = reader["CompHoverBackgroundColor"] as string,
                            TableHeaderBackgroundColor = reader["TableHeaderBackgroundColor"] as string ?? config.TableHeaderBackgroundColor,
                            TableHeaderFontColor = reader["TableHeaderFontColor"] as string ?? config.TableHeaderFontColor,
                            LinkColor = reader["LinkColor"] as string ?? config.LinkColor,
                            LinkHoverColor = reader["LinkHoverColor"] as string ?? config.LinkHoverColor,
                            BodyBackground = reader["BodyBackground"] as string ?? config.BodyBackground,
                            BodyFontColor = reader["BodyFontColor"] as string ?? config.BodyFontColor,
                            HideCollegeName = reader["HideCollegeName"] != DBNull.Value ? (bool?)reader["HideCollegeName"] : null,
                            Slug = reader["Slug"] as string,
                            WebsiteText = reader["WebsiteText"] as string,
                            HideLogo = reader["HideLogo"] != DBNull.Value ? (bool?)reader["HideLogo"] : null
                        };
                    }
                }

                return config;
            }

            public bool IsSlugUnique(string slug, int collegeID)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM CollegeUIConfig WHERE Slug = @Slug AND CollegeID != @CollegeID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Slug", slug);
                    command.Parameters.AddWithValue("@CollegeID", collegeID);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count == 0;
                }
            }

            public bool UpsertUIConfig(UIConfig config)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("UpsertUIConfig", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CollegeID", config.CollegeID);
                    cmd.Parameters.AddWithValue("@LogoUrl", config.LogoUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", config.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", config.PhoneNumber ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Website", config.Website ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HeaderBackgroundColor", config.HeaderBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HeaderFontColor", config.HeaderFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompBackgroundColor", config.CompBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompFontColor", config.CompFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PanelBackgroundColor", config.PanelBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PanelFontColor", config.PanelFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompHoverFontColor", config.CompHoverFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TableRowFontColor", config.TableRowFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TableRowBackgroundColor", config.TableRowBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompHoverBackgroundColor", config.CompHoverBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TableHeaderBackgroundColor", config.TableHeaderBackgroundColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TableHeaderFontColor", config.TableHeaderFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@LinkColor", config.LinkColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@LinkHoverColor", config.LinkHoverColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@BodyBackground", config.BodyBackground ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@BodyFontColor", config.BodyFontColor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HideCollegeName", (object)config.HideCollegeName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Slug", config.Slug ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@WebsiteText", config.WebsiteText ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HideLogo", (object)config.HideLogo ?? DBNull.Value);
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
        }

        private System.Drawing.Color ParseColor(string colorHex)
        {
            if (string.IsNullOrEmpty(colorHex))
                return System.Drawing.Color.Transparent; 
            return System.Drawing.ColorTranslator.FromHtml(colorHex);
        }
        private string ColorToString(System.Drawing.Color color)
        {
            if (color.IsEmpty)
                return null;  
            return System.Drawing.ColorTranslator.ToHtml(color);
        }

        private void LoadUIConfig(int collegeID)
        {
            UIConfig config = new DatabaseHandler().GetUIConfig(collegeID);

            rtbEmail.Text = config.Email;
            rtbPhoneNumber.Text = config.PhoneNumber;
            rtbWebsite.Text = config.Website;
            if (!string.IsNullOrEmpty(config.LogoUrl))
            {
                hfFilePath.Value = config.LogoUrl;
            }
            else
            {
                hfFilePath.Value = string.Empty;
            }
            rcbHideCollegeNme.Checked = config.HideCollegeName ?? false;
            rchkHideLogo.Checked = config.HideLogo ?? false;
            rtbSlug.Text = config.Slug;
            reWebsiteText.Content = config.WebsiteText;
            rcpCompBackgroundColor.SelectedColor = ParseColor(config.CompBackgroundColor);
            rcpCompFontColor.SelectedColor = ParseColor(config.CompFontColor);
            rcpCompHoverFontColor.SelectedColor = ParseColor(config.CompHoverFontColor);
            rcpCompHoverBackgroundColor.SelectedColor = ParseColor(config.CompHoverBackgroundColor);
            rcpPanelBackgroundColor.SelectedColor = ParseColor(config.PanelBackgroundColor);
            rcpPanelFontColor.SelectedColor = ParseColor(config.PanelFontColor);
            inlineFramePreview.Attributes["src"] = $"{ConfigurationManager.AppSettings["CPLLandingPageURL"]}/not-found";
            if (!string.IsNullOrEmpty(config.Slug))
            {
                inlineFramePreview.Attributes["src"] = $"{ConfigurationManager.AppSettings["CPLLandingPageURL"]}/{config.Slug}"; 
            }
            rtbSlug.EmptyMessage = ConfigurationManager.AppSettings["CPLLandingPageURL"] + "[Custom URL Name]";
            if (config.Slug != null)
            {
                hlCustomUrl.Text = $"{ConfigurationManager.AppSettings["CPLLandingPageURL"]}{config.Slug}";
                hlCustomUrl.NavigateUrl = $"{ConfigurationManager.AppSettings["CPLLandingPageURL"]}{config.Slug}";
            }
            UpdateTemplateColors(config);
        }
        private void UpdateTemplateColors(UIConfig config)
        {
            StringBuilder styles = new StringBuilder();
            styles.AppendLine("<style>");

            styles.AppendLine($".template-header {{ background-color: {config.HeaderBackgroundColor ?? "#C1C1C1"}; }}");
            styles.AppendLine($".template-header {{ color: {config.HeaderFontColor ?? "#FFFFFF"} !important; }}");
            styles.AppendLine($".template-content {{ background-color: {config.BodyBackground ?? "#FFFFFF"}; }}");
            styles.AppendLine($".template-content {{ color: {config.BodyFontColor ?? "#FFFFFF"} !important; }}");
            styles.AppendLine($".btn {{ background-color: {config.CompBackgroundColor ?? "#C1C1C1"} !important; }}");
            styles.AppendLine($".btn {{ color: {config.CompFontColor ?? "#000000"} !important; }}");
            //styles.AppendLine($".search-panel {{ background-color: {config.CompBackgroundColor ?? "#C1C1C1"} !important; }}");
            //styles.AppendLine($".search-panel {{ color: {config.CompFontColor ?? "#000000"} !important; }}");
            //styles.AppendLine($".card-header {{ background-color: {config.CompBackgroundColor ?? "#C1C1C1"} !important; }}");
            //styles.AppendLine($".card-header {{ color: {config.CompFontColor ?? "#000000"} !important; }}");
            //styles.AppendLine($".table th {{ background-color: {config.TableHeaderBackgroundColor ?? "#C1C1C1"} !important; }}");
            //styles.AppendLine($".table th {{ color: {config.TableHeaderFontColor ?? "#FFFFFF"} !important; }}");
            //styles.AppendLine($".table td {{ background-color: {config.TableRowBackgroundColor ?? "#FFFFFF"} !important; }}");
            //styles.AppendLine($".table td {{ color: {config.TableRowFontColor ?? "#000000"} !important; }}");
            styles.AppendLine($".link {{ color: {config.LinkColor ?? "#000000"} !important; }}");
            styles.AppendLine($".link:hover{{ color: {config.LinkHoverColor ?? "#C1C1C1"} !important; }}");
            styles.AppendLine("</style>");

            CustomStyles.Text = styles.ToString();
        }

        private void UpdateUIConfig()
        {
            UIConfig config = new UIConfig
            {
                CollegeID = System.Convert.ToInt32(Session["CollegeID"]),
                LogoUrl = hfFilePath.Value,
                Email = rtbEmail.Text,
                PhoneNumber = rtbPhoneNumber.Text,
                Website = rtbWebsite.Text,
                HideCollegeName = rcbHideCollegeNme.Checked,
                HideLogo = rchkHideLogo.Checked,
                Slug = rtbSlug.Text,
                WebsiteText = reWebsiteText.Content,
                BodyBackground = ColorToString(rcpBodyBackgroundColor.SelectedColor),
                BodyFontColor = ColorToString(rcpBodyFontColor.SelectedColor),
                HeaderBackgroundColor = ColorToString(rcpHeaderBackgroundColor.SelectedColor),
                HeaderFontColor = ColorToString(rcpHeaderFontColor.SelectedColor),
                CompBackgroundColor = ColorToString(rcpCompBackgroundColor.SelectedColor),
                CompFontColor = ColorToString(rcpCompFontColor.SelectedColor),
                PanelBackgroundColor = ColorToString(rcpPanelBackgroundColor.SelectedColor),
                PanelFontColor = ColorToString(rcpPanelFontColor.SelectedColor),
                CompHoverFontColor = ColorToString(rcpCompHoverFontColor.SelectedColor),
                TableRowFontColor = ColorToString(rcpTableRowFontColor.SelectedColor),
                TableRowBackgroundColor = ColorToString(rcpTableRowBackgroundColor.SelectedColor),
                CompHoverBackgroundColor = ColorToString(rcpCompHoverBackgroundColor.SelectedColor),
                TableHeaderBackgroundColor = ColorToString(rcpTableHeaderBackgroundColor.SelectedColor),
                TableHeaderFontColor = ColorToString(rcpTableHeaderFontColor.SelectedColor),
                LinkColor = ColorToString(rcpLinkColor.SelectedColor),
                LinkHoverColor = ColorToString(rcpLinkHoverColor.SelectedColor)
            };

            DatabaseHandler dbHandler = new DatabaseHandler();

            rlMessage.Visible = false;
            if (!dbHandler.IsSlugUnique(config.Slug, config.CollegeID))
            {
                rlMessage.Text = "The custom URL name (Slug) already exists. Please choose a different one.";
                rlMessage.CssClass = "alert alert-danger";
                rlMessage.Visible = true;
                return;
            }

            bool isSaved = new DatabaseHandler().UpsertUIConfig(config);
            if (isSaved)
            {
                LoadUIConfig(System.Convert.ToInt32(Session["CollegeID"]));
            }
            else
            {

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            UpdateUIConfig();
            rgCPLLinks.Rebind();
            rgCPLContacts.DataBind();
        }

        private string GetRelativePath(string absolutePath)
        {
            string rootPath = Server.MapPath("~/");
            int rootIndex = absolutePath.IndexOf(rootPath, StringComparison.OrdinalIgnoreCase);
            if (rootIndex != -1)
            {
                return absolutePath.Substring(rootIndex + rootPath.Length).Replace('\\', '/');
            }
            return null; 
        }

        protected void RadUpload_FileUploaded(object sender, FileUploadedEventArgs e)
        {
            string targetFolder = Server.MapPath(RadUpload.TargetFolder);
            string filePath = Path.Combine(targetFolder, e.File.GetName());
            string relativePath = GetRelativePath(filePath);
            ManageExistingFile(filePath);
            hfFilePath.Value = $"/{relativePath}";
            UpdateUIConfig();
        }

        private void ManageExistingFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        protected void rgCPLContacts_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int collegeID = Convert.ToInt32(hfCollegeID.Value);
                // After the delete, reorder all contacts
                ReorderAllContacts(collegeID);
                rgCPLContacts.Rebind();
            }
            if (e.CommandName == "UpdateOrder")
            {
                // Parse the indexes from the command argument
                string[] indexes = e.CommandArgument.ToString().Split(';');
                int sourceIndex = int.Parse(indexes[0]);
                int destinationIndex = int.Parse(indexes[1]);

                UpdateContactOrder(sourceIndex, destinationIndex);

                // Rebind the grid
                rgCPLContacts.Rebind();
            }
        }

        protected void rgCPLContacts_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;
                // Add a CSS class to make the row draggable
                item.CssClass += " rgDrag";
            }
        }

        private void UpdateContactOrder(int sourceIndex, int destinationIndex)
        {
            int collegeID = Convert.ToInt32(hfCollegeID.Value);
            int userID = Convert.ToInt32(hfUserID.Value);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();

                // Get all contacts for the college, ordered by ContactOrder
                SqlCommand cmdGetContacts = new SqlCommand(
                    "SELECT Id, ContactOrder FROM [dbo].[CPLContact] WHERE CollegeID = @CollegeID ORDER BY ContactOrder",
                    conn);
                cmdGetContacts.Parameters.AddWithValue("@CollegeID", collegeID);

                // Store all contact IDs and their current order
                List<KeyValuePair<int, int>> contacts = new List<KeyValuePair<int, int>>();

                using (SqlDataReader reader = cmdGetContacts.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        contacts.Add(new KeyValuePair<int, int>(
                            reader.GetInt32(0), // Id
                            reader.GetInt32(1)  // ContactOrder
                        ));
                    }
                }

                // If source index is less than destination index, move down
                if (sourceIndex < destinationIndex)
                {
                    // Get the contact that was moved
                    var movedContact = contacts[sourceIndex];

                    // Remove it from its current position
                    contacts.RemoveAt(sourceIndex);

                    // Insert it at the destination position
                    contacts.Insert(destinationIndex, movedContact);
                }
                else // Move up
                {
                    // Get the contact that was moved
                    var movedContact = contacts[sourceIndex];

                    // Remove it from its current position
                    contacts.RemoveAt(sourceIndex);

                    // Insert it at the destination position
                    contacts.Insert(destinationIndex, movedContact);
                }

                // Update all contact orders based on their new positions
                using (SqlCommand cmdUpdateOrder = new SqlCommand(
                    "UPDATE [dbo].[CPLContact] SET ContactOrder = @ContactOrder, UpdatedBy = @UserID, UpdatedOn = GETDATE() WHERE Id = @Id",
                    conn))
                {
                    cmdUpdateOrder.Parameters.Add("@ContactOrder", SqlDbType.Int);
                    cmdUpdateOrder.Parameters.Add("@UserID", SqlDbType.Int);
                    cmdUpdateOrder.Parameters.Add("@Id", SqlDbType.Int);

                    for (int i = 0; i < contacts.Count; i++)
                    {
                        cmdUpdateOrder.Parameters["@ContactOrder"].Value = i + 1;
                        cmdUpdateOrder.Parameters["@UserID"].Value = userID;
                        cmdUpdateOrder.Parameters["@Id"].Value = contacts[i].Key;
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }
            }
        }

        protected void rgCPLLinks_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;
                ImageButton btnEdit = (ImageButton)item["EditCommandColumn"].Controls[0];
                btnEdit.Visible = false;
                if (item["isCCC"].Text == "True")
                {
                    btnEdit.Visible = true;
                }
            }
        }

        protected void rgCPLContacts_RowDrop(object sender, GridDragDropEventArgs e)
        {
            int sourceIndex = e.DraggedItems[0].ItemIndex;
            int destinationIndex = e.DestDataItem.ItemIndex;

            // Get the source and destination data items
            GridDataItem sourceItem = rgCPLContacts.Items[sourceIndex];
            GridDataItem destinationItem = rgCPLContacts.Items[destinationIndex];

            // Retrieve the ContactOrder values
            int sourceContactOrder = Convert.ToInt32(sourceItem["ContactOrder"].Text);
            int destinationContactOrder = Convert.ToInt32(destinationItem["ContactOrder"].Text);

            //UpdateContactOrder(sourceIndex, destinationIndex);
            UpdateContactOrder(sourceIndex, destinationIndex);

            // Rebind the grid
            rgCPLContacts.Rebind();

        }

        protected void rtCollegeUI_TabClick(object sender, RadTabStripEventArgs e)
        {
            int tabIndex = e.Tab.Index;
            Session["SelectedTabIndex"] = tabIndex;
            rtCollegeUI.SelectedIndex = tabIndex;
            RadMultiPage1.SelectedIndex = tabIndex;
        }

        protected void rgCPLLinks_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int collegeID = Convert.ToInt32(hfCollegeID.Value);
                // After the delete, reorder all links
                ReorderAllLinks(collegeID);
                rgCPLLinks.Rebind();
            }
            if (e.CommandName == "UpdateOrder")
            {
                string[] indexes = e.CommandArgument.ToString().Split(';');
                int sourceIndex = int.Parse(indexes[0]);
                int destinationIndex = int.Parse(indexes[1]);
                UpdateLinkOrder(sourceIndex, destinationIndex);
                rgCPLLinks.Rebind();
            }
        }

        protected void rgCPLLinks_RowDrop(object sender, GridDragDropEventArgs e)
        {
            int sourceIndex = e.DraggedItems[0].ItemIndex;
            int destinationIndex = e.DestDataItem.ItemIndex;

            // Get the source and destination data items
            GridDataItem sourceItem = rgCPLLinks.Items[sourceIndex];
            GridDataItem destinationItem = rgCPLLinks.Items[destinationIndex];

            // Retrieve the LinkOrder values
            int sourceLinkOrder = Convert.ToInt32(sourceItem["LinkOrder"].Text);
            int destinationLinkOrder = Convert.ToInt32(destinationItem["LinkOrder"].Text);

            //UpdateContactOrder(sourceIndex, destinationIndex);
            UpdateLinkOrder(sourceIndex, destinationIndex);

            // Rebind the grid
            rgCPLLinks.Rebind();
        }

        private void UpdateLinkOrder(int sourceIndex, int destinationIndex)
        {
            int collegeID = Convert.ToInt32(hfCollegeID.Value);
            int userID = Convert.ToInt32(hfUserID.Value);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();

                // Get all links for the college, ordered by LinkOrder
                SqlCommand cmdGetLinks = new SqlCommand(
                    "SELECT Id, LinkOrder FROM [dbo].[CollegeUILinks] WHERE CollegeID = @CollegeID ORDER BY LinkOrder",
                    conn);
                cmdGetLinks.Parameters.AddWithValue("@CollegeID", collegeID);

                List<KeyValuePair<int, int>> links = new List<KeyValuePair<int, int>>();
                using (SqlDataReader reader = cmdGetLinks.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        links.Add(new KeyValuePair<int, int>(
                            reader.GetInt32(0), // Id
                            reader.GetInt32(1)  // LinkOrder
                        ));
                    }
                }

                // Move the link in the list
                var movedLink = links[sourceIndex];
                links.RemoveAt(sourceIndex);
                links.Insert(destinationIndex, movedLink);

                // Update all link orders
                using (SqlCommand cmdUpdateOrder = new SqlCommand(
                    "UPDATE [dbo].[CollegeUILinks] SET LinkOrder = @LinkOrder WHERE Id = @Id",
                    conn))
                {
                    cmdUpdateOrder.Parameters.Add("@LinkOrder", SqlDbType.Int);
                    cmdUpdateOrder.Parameters.Add("@Id", SqlDbType.Int);

                    for (int i = 0; i < links.Count; i++)
                    {
                        cmdUpdateOrder.Parameters["@LinkOrder"].Value = i + 1;
                        cmdUpdateOrder.Parameters["@Id"].Value = links[i].Key;
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ReorderAllLinks(int collegeID)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();

                // Get all links for the college, ordered by LinkOrder
                SqlCommand cmdGetLinks = new SqlCommand(
                    "SELECT Id FROM [dbo].[CollegeUILinks] WHERE CollegeID = @CollegeID ORDER BY LinkOrder",
                    conn);
                cmdGetLinks.Parameters.AddWithValue("@CollegeID", collegeID);

                List<int> linkIds = new List<int>();
                using (SqlDataReader reader = cmdGetLinks.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        linkIds.Add(reader.GetInt32(0));
                    }
                }

                // Update all link orders to be sequential
                using (SqlCommand cmdUpdateOrder = new SqlCommand(
                    "UPDATE [dbo].[CollegeUILinks] SET LinkOrder = @LinkOrder WHERE Id = @Id",
                    conn))
                {
                    cmdUpdateOrder.Parameters.Add("@LinkOrder", SqlDbType.Int);
                    cmdUpdateOrder.Parameters.Add("@Id", SqlDbType.Int);

                    for (int i = 0; i < linkIds.Count; i++)
                    {
                        cmdUpdateOrder.Parameters["@LinkOrder"].Value = i + 1;
                        cmdUpdateOrder.Parameters["@Id"].Value = linkIds[i];
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ReorderAllContacts(int collegeID)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();

                // Get all contacts for the college, ordered by ContactOrder
                SqlCommand cmdGetContacts = new SqlCommand(
                    "SELECT Id FROM [dbo].[CPLContact] WHERE CollegeID = @CollegeID ORDER BY ContactOrder",
                    conn);
                cmdGetContacts.Parameters.AddWithValue("@CollegeID", collegeID);

                List<int> contactIds = new List<int>();
                using (SqlDataReader reader = cmdGetContacts.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        contactIds.Add(reader.GetInt32(0));
                    }
                }

                // Update all contact orders to be sequential
                using (SqlCommand cmdUpdateOrder = new SqlCommand(
                    "UPDATE [dbo].[CPLContact] SET ContactOrder = @ContactOrder WHERE Id = @Id",
                    conn))
                {
                    cmdUpdateOrder.Parameters.Add("@ContactOrder", SqlDbType.Int);
                    cmdUpdateOrder.Parameters.Add("@Id", SqlDbType.Int);

                    for (int i = 0; i < contactIds.Count; i++)
                    {
                        cmdUpdateOrder.Parameters["@ContactOrder"].Value = i + 1;
                        cmdUpdateOrder.Parameters["@Id"].Value = contactIds[i];
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }
            }
        }



    }
}