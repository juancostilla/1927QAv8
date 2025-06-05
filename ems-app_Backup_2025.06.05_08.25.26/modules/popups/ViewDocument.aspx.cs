using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.modules.popups
{
    public partial class ViewDocument : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string veteranID = Request.QueryString["VeteranID"];

                byte[] pdfBytes = GeneratePdfData(veteranID);

                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    var parameters = new SqlParameter[]
                            {
                        new SqlParameter("@ID", veteranID)
                            };
                    var dt = GlobalUtil.GetDataTableWithParameters("SELECT *, RIGHT(FileName, CHARINDEX('.', REVERSE(FileName)) - 1) AS Extension FROM VeteranDocuments WHERE id = @ID", CommandType.Text, parameters);
                    if (dt.Rows.Count > 0)
                    {
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.Cache.SetCacheability(HttpCacheability.NoCache);
                        Response.ContentType = $"application/{dt.Rows[0]["Extension"].ToString()}";
                        string fileName = dt.Rows[0]["FileName"].ToString();
                        string encodedFileName = HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8);
                        Response.AddHeader("Content-Disposition", $"inline; filename=\"{encodedFileName}\"");
                        Response.BinaryWrite(pdfBytes);
                        Response.Flush();
                        Response.End();
                        if (dt.Rows[0]["Extension"].ToString()!="pdf")
                        {
                            Response.Write($"File with {dt.Rows[0]["Extension"].ToString()} will be downloaded. Please Check your Downloads folder");
                        }
                    }
                }
                else
                {
                    Response.Write("No file found for the given parameters.");
                }
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
        private byte[] GeneratePdfData(string veteranID)
        {
            var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ID", veteranID)
                    };
            var dt = GlobalUtil.GetDataTableWithParameters("SELECT *, RIGHT(FileName, CHARINDEX('.', REVERSE(FileName)) - 1) AS Extension FROM VeteranDocuments WHERE id = @ID", CommandType.Text, parameters);
            Byte[] bytes = null;
            if (dt.Rows.Count > 0)
            {
                bytes = (Byte[])dt.Rows[0]["BinaryData"];
            }
            return bytes;
        }

        protected void rbDontShow_Click(object sender, EventArgs e)
        {
            RadAjaxManager1.ResponseScripts.Add("CloseModal();");
        }

        private void DisplayMessage(bool isError, string text)
        {
            Label label = (isError) ? this.Label1 : this.Label2;
            label.Text = text;
            RadToolTip1.Show();
        }

    }
}