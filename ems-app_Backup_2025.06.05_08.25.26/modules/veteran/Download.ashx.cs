using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using Telerik.Windows.Zip;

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
                // initialize key value that holds all jst files (key is file name, value is byte)
                Dictionary<int, string> jstFileIDToName = new Dictionary<int, string>();
                Dictionary<int, byte[]> jstFileIDToBinary = new Dictionary<int, byte[]>();
                foreach (int jstID in (List<int>)context.Session["batchJSTDownload"])
                {
                    // with user's ID, get the ID of each user's JST file
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        string selectQuery = $"SELECT id, Filename, BinaryData, FileDescription FROM VeteranDocuments WHERE id={jstID};";
                        conn.Open();
                        using (SqlCommand command = new SqlCommand(selectQuery, conn))
                        {
                            // Execute the command and obtain a reader
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                // Iterate through the results
                                while (reader.Read())
                                {
                                    // Access the column values by column name or index
                                    // store attributes of user's JST file
                                    string jstFileName = reader["Filename"].ToString();
                                    byte[] jstFileBinaryData = (byte[])reader["BinaryData"];
                                    jstFileIDToName[jstID] = jstFileName;
                                    jstFileIDToBinary[jstID] = jstFileBinaryData;
                                }
                            }
                        }
                    }
                }
                // Zip and download all JST files
                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = ZipArchive.Create(memoryStream, null))
                    {
                        foreach (var file in jstFileIDToName)
                        {
                            DeflateSettings compressionSettings = new DeflateSettings();
                            compressionSettings.CompressionLevel = CompressionLevel.Best;
                            using (ZipArchiveEntry entry = archive.CreateEntry(Path.GetFileName(file.Value) + file.Key + Path.GetExtension(file.Value)))
                            {
                                Stream entryStream = entry.Open();
                                StreamWriter writer = new StreamWriter(entryStream);
                                writer.BaseStream.Write(jstFileIDToBinary[file.Key], 0, jstFileIDToBinary[file.Key].Length);
                                writer.Flush();
                            }
                        }
                    }
                    // Set the response headers to download the file
                    context.Response.Clear();
                    context.Response.ContentType = "application/zip";
                    context.Response.AddHeader("Content-Disposition", "attachment; filename=batchJSTFileDownload.zip");
                    context.Response.AddHeader("Content-Length", memoryStream.Length.ToString());
                    // Write the zip file to the response
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    memoryStream.CopyTo(context.Response.OutputStream);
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