using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace ems_app.modules.veteran
{
    /// <summary>
    /// Summary description for Download
    /// </summary>
    public class Download : IHttpHandler, IReadOnlySessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            if (context.Request.QueryString["batchDownload"] != null)
            {
                List<byte[]> batchJSTFileBytes = new List<byte[]>();
                foreach (int jstID in (List<int>)context.Session["batchJSTDownload"])
                {
                    context.Response.Buffer = true;
                    context.Response.Charset = "";
                    context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    var parameters = new SqlParameter[]
                            {
                            new SqlParameter("@ID", jstID)
                            };
                    var dt = GlobalUtil.GetDataTableWithParameters("SELECT *, RIGHT(FileName, CHARINDEX('.', REVERSE(FileName)) - 1) AS Extension FROM VeteranDocuments WHERE id = @ID", CommandType.Text, parameters);
                    Byte[] bytes = null;
                    if (dt.Rows.Count > 0)
                    {
                        context.Response.ContentType = $"application/{dt.Rows[0]["Extension"].ToString()}";
                        string fileName = dt.Rows[0]["FileName"].ToString();
                        string encodedFileName = HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8);
                        context.Response.AddHeader("Content-Disposition", $"attachment; filename=\"{encodedFileName}\"");
                        bytes = (Byte[])dt.Rows[0]["BinaryData"];
                    }
                    context.Response.BinaryWrite(bytes);
                    context.Response.Flush();
                    context.Response.End();
                }
            }
            else
            {
                context.Response.Buffer = true;
                context.Response.Charset = "";
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                var parameters = new SqlParameter[]
                        {
                            new SqlParameter("@ID", context.Request.QueryString["ID"])
                        };
                var dt = GlobalUtil.GetDataTableWithParameters("SELECT *, RIGHT(FileName, CHARINDEX('.', REVERSE(FileName)) - 1) AS Extension FROM VeteranDocuments WHERE id = @ID", CommandType.Text, parameters);
                Byte[] bytes = null;
                if (dt.Rows.Count > 0)
                {
                    context.Response.ContentType = $"application/{dt.Rows[0]["Extension"].ToString()}";
                    string fileName = dt.Rows[0]["FileName"].ToString();
                    string encodedFileName = HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8);
                    context.Response.AddHeader("Content-Disposition", $"attachment; filename=\"{encodedFileName}\"");
                    bytes = (Byte[])dt.Rows[0]["BinaryData"];
                }
                context.Response.BinaryWrite(bytes);
                context.Response.Flush();
                context.Response.End();
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}