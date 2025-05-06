using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using ems_app;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Drawing;
using System.IO;
using DocumentFormat.OpenXml.ExtendedProperties;
using System.Data.SqlClient;
using System.Diagnostics;

namespace ems_app.modules.security
{
    public partial class TOSAdmin : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var TOSVersionNumber = ConfigurationManager.AppSettings["TOSVersionNumber"];

                if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + TOSVersionNumber + ".pdf"))
                {
                    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        connection.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT Document FROM TOSVersions WHERE VersionID = @id", connection))
                        {
                            cmd.Parameters.AddWithValue("@id", TOSVersionNumber);

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var filedata = (byte[])reader["Document"];
                                    File.WriteAllBytes(AppDomain.CurrentDomain.BaseDirectory + TOSVersionNumber + ".pdf", filedata);
                                }
                                reader.Close();
                            }
                        }
                    }
                }

                RadPdfViewer1.PdfjsProcessingSettings.File = @"../../" + TOSVersionNumber + ".pdf";
            }
        }
    }
}
