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
                LoadUIConfig(CollegeID);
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

        protected void rgLinks_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;
                ElasticButton btnEdit = (ElasticButton)item["EditCommandColumn"].Controls[0];
                ImageButton btnDelete = (ImageButton)item["DeleteColumn"].Controls[0];
                if (item["Default"].Text == "True")
                {
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                }
            }
        }
    }
}