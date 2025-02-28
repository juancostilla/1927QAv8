using ems_app.Common.infrastructure;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Web.UI;
using Telerik.Web.UI;
using static ems_app.modules.military.StudentList;

namespace ems_app.UserControls
{
    public partial class UploadStudents : System.Web.UI.UserControl
    {
        static int _MenuID = 64;
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            pnlWarning.Visible = false;
            pnlSuccess.Visible = false;
            pnlUpload.Style["display"] = "block";
            //rauUploadFile.OnClientFileUploaded = "function(button, args){enableSubmitButton_" + this.ClientID + "(button, args, '" + btnSubmitUpload.ClientID + "');}";
            // set the async postback timeout to 60 minutes in case uploading the file takes a long time
            var rsm = (RadScriptManager)Page.Master.FindControl("RadScriptManager1");
            rsm.AsyncPostBackTimeout = 3600;
        }

        public event EventHandler FileUploaded;

        public string SampleFilePath
        {
            get
            {
                return lnkSampleFile.NavigateUrl;
            }
            set
            {
                lnkSampleFile.NavigateUrl = value;
            }
        }

        public string ErrorMessage
        {
            get
            {
                return lblErrorMessage.Text;
            }
            set
            {
                lblErrorMessage.Text = value;
                pnlError.Visible = true;
            }
        }

        public string WarningMessage
        {
            get
            {
                return lblWarningMessage.Text;
            }
            set
            {
                lblWarningMessage.Text = value;
                pnlWarning.Visible = true;
            }
        }

        public string SuccessMessage
        {
            get
            {
                return lblSuccessMessage.Text;
            }
            set
            {
                lblSuccessMessage.Text = value;
                pnlSuccess.Visible = true;
            }
        }


        public bool DeleteAndReplaceWarning
        {
            get
            {
                return pnlDeleteAndReplaceWarning.Visible;
            }
            set
            {
                pnlDeleteAndReplaceWarning.Visible = value;
            }
        }

        public bool ShowPanel
        {
            get
            {
                return pnlUpload.Visible;
            }
            set
            {
                pnlUpload.Visible = value;
            }
        }

        protected void radUpload_CheckedChanged(object sender, EventArgs e)
        {
            pnlEdit.Visible = false;
        }

        private bool ValidateHeaders(string[] headerCells, string[] headerColumnNames)
        {
            if (headerCells.Length < headerColumnNames.Length)
            {
                return false;
            }
            for (int i = 0; i < headerColumnNames.Length; i++)
            {
                if (!headerCells[i].Equals(headerColumnNames[i], StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }


        protected void rauUploadFile_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
        {

        }

        protected void btnSubmitUpload_Click(object sender, EventArgs e)
        {
            if (rauUploadFile.UploadedFiles.Count == 0)
            {
                this.ErrorMessage = "No file was uploaded, please try again";
                return;
            }

            foreach (UploadedFile files in rauUploadFile.UploadedFiles)
            {
                try
                {
                    string csvPath = Server.MapPath("~/UploadedFiles/") + files.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + files.GetExtension();

                    using (FileStream fileToSave = new FileStream(csvPath, FileMode.Create))
                    {
                        files.InputStream.CopyTo(fileToSave);
                    }

                    var veteran_id = 0;
                    int student_added = 0;
                    int student_found = 0;
                    int exhibit_added = 0;
                    int exhibit_not_found = 0;
                    var newStudents = new List<Dictionary<string, object>>();

                    Dictionary<string, int> columns = new Dictionary<string, int>
                    {
                        { "LastName", 0 },
                        { "FirstName", 1 },
                        { "StudentID", 2 },
                        { "Email", 3 },
                        { "Phone", 4 },
                        { "Service", 5 },
                        { "MAPID", 6 },
                        { "CPLType", 7 }
                    };

                    var notMatched = new StringBuilder();
                    var uniqueStudents = new HashSet<string>();

                    using (TextFieldParser parser = new TextFieldParser(csvPath))
                    {
                        parser.TextFieldType = FieldType.Delimited;
                        parser.SetDelimiters(",");
                        int i = 1;
                        while (!parser.EndOfData)
                        {
                            string[] cells = parser.ReadFields();
                            // validate header row
                            if (i == 1)
                            {
                                if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                                {
                                    ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                    return;
                                }
                                i++;
                                continue;
                            }
                            var map_id = cells[columns["MAPID"]];
                            var email = cells[columns["Email"]];
                            var last_name = cells[columns["LastName"]];
                            var first_name = cells[columns["FirstName"]];
                            var student_id = cells[columns["StudentID"]];
                            var phone = cells[columns["Phone"]];
                            var cpl_type = cells[columns["CPLType"]];
                            var service = cells[columns["Service"]];
                            var lookup = new Common.models.GenericLookup();
                            var serviceID = lookup.GetServiceIDByDescription(service);
                            var notes = string.Empty;
                            DateTime? start_date = null;
                            DateTime? end_date = null;
                            if (last_name.Length > 0)

                            {
                                string uniqueStudentKey = $"{first_name} {last_name} {student_id}";
                                if (!uniqueStudents.Contains(uniqueStudentKey))
                                {
                                    uniqueStudents.Add(uniqueStudentKey);







                                    var veteran_exists = CheckVeteranAndIDExists(first_name, last_name, Convert.ToInt32(Session["CollegeID"]), student_id);
                                    if (veteran_exists > 0)
                                    {
                                        notes = "Student updated by batch upload (Name/StudentID match)";
                                    }
                                    else
                                    {
                                        notes = "Student updated by batch upload (Name only match)";
                                        veteran_exists = CheckVeteranExists(first_name, last_name, Convert.ToInt32(Session["CollegeID"]));
                                    }

                                    if (veteran_exists == 0)
                                    {
                                        veteran_id = AddVeteran(first_name, string.Empty, last_name, student_id, phone, email, serviceID ?? 7, 1, cpl_type, null, Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["UserID"]), "Student created by batch upload.");
                                        student_added++;
                                        ExhibitInfo exhibitInfo = GetExhibitInfo(map_id, Convert.ToInt32(Session["CollegeID"]));

                                        if (exhibitInfo != null)


                                        {
                                            start_date = !string.IsNullOrEmpty(exhibitInfo.StartDate) ? Convert.ToDateTime(exhibitInfo.StartDate) : (DateTime?)null;
                                            end_date = !string.IsNullOrEmpty(exhibitInfo.EndDate) ? Convert.ToDateTime(exhibitInfo.EndDate) : (DateTime?)null;

                                            var veteran_exhibit_exists = CheckVeteranExhibitExists(exhibitInfo.ExhibitID, veteran_id);
                                            if (veteran_exhibit_exists == 0)
                                            {
                                                AddVeteranExhibit(map_id, exhibitInfo.TeamRevd, start_date, start_date, veteran_id, exhibitInfo.ExhibitID, Convert.ToInt32(Session["CollegeID"]));
                                                exhibit_added++;
                                            }
                                        }




                                        else
                                        {


                                            exhibit_not_found++;




                                        }
                                        Logger.LogException(null,
                                            "Batch Student Added",
                                            "VeteranID= " + veteran_id.ToString().Trim() + ", Full Name= " + first_name.Trim() + " " + last_name.Trim(),
                                            6,
                                            _MenuID,
                                            Int32.Parse(Session["UserID"].ToString()),
                                            null);
                                    }
                                    else
                                    {
                                        student_found++;
                                        // 2/11/2025 - 855 Duplicate Students Popup
                                        // get First Name, Last Name, Student ID, Email, Phone, Service, MAPID, CPLType
                                        var newStudentInfo = new Dictionary<string, object> {
                                            { "FirstName", first_name } ,
                                            { "LastName", last_name},
                                            { "Email", email },
                                            { "CPLIds", cpl_type},
                                            { "StudentID", student_id},
                                            { "Branch", service },
                                            { "BranchID", serviceID.ToString() },
                                            { "CollegeID", Session["CollegeID"].ToString() },
                                            { "ACEIDs", map_id },
                                            { "MobilePhone", phone},
                                            { "CatalogYear", string.Empty },
                                            { "TransferDestination", string.Empty },
                                            { "CreatedBy", Session["UserID"].ToString() },
                                            { "Notes", notes }
                                        };
                                        newStudents.Add(newStudentInfo);


                                        // 2/11/2025 - 855 Confirm that the user wants to update the veteran
                                        //UpdateVeteran(veteran_exists, phone, email, serviceID, student_id, notes, Convert.ToInt32(Session["UserID"]));
                                        //ExhibitInfo exhibitInfo = GetExhibitInfo(map_id, Convert.ToInt32(Session["CollegeID"]));

                                        //if (exhibitInfo != null)


                                        //{
                                        //    start_date = !string.IsNullOrEmpty(exhibitInfo.StartDate) ? Convert.ToDateTime(exhibitInfo.StartDate) : (DateTime?)null;



                                        //    end_date = !string.IsNullOrEmpty(exhibitInfo.EndDate) ? Convert.ToDateTime(exhibitInfo.EndDate) : (DateTime?)null;

                                        //    var veteran_exhibit_exists = CheckVeteranExhibitExists(exhibitInfo.ExhibitID, veteran_exists);
                                        //    if (veteran_exhibit_exists == 0)
                                        //    {
                                        //        AddVeteranExhibit(map_id, exhibitInfo.TeamRevd, start_date, start_date, veteran_exists, exhibitInfo.ExhibitID, Convert.ToInt32(Session["CollegeID"]));
                                        //        exhibit_added++;
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    exhibit_not_found++;
                                        //}
                                        Logger.LogException(null,
                                         "Batch Student Updated",
                                         "VeteranID= " + veteran_id.ToString().Trim() + ", Full Name= " + first_name.Trim() + " " + last_name.Trim(),
                                         6,
                                         _MenuID,
                                         Int32.Parse(Session["UserID"].ToString()),
                                         null);





                                    }




                                }
                                else
                                {
                                    student_found++;
                                    // get First Name, Last Name, Student ID, Email, Phone, Service, MAPID, CPLType

                                    var newStudentInfo = new Dictionary<string, object> {
                                        { "FirstName", first_name } ,
                                        { "LastName", last_name},
                                        { "Email", email },
                                        { "CPLIds", cpl_type},
                                        { "StudentID", student_id},
                                        { "Branch", service },
                                        { "BranchID", serviceID.ToString() },
                                        { "CollegeID", Session["CollegeID"].ToString() },
                                        { "ACEIDs", map_id },
                                        { "MobilePhone", phone},
                                        { "CatalogYear", string.Empty },
                                        { "TransferDestination", string.Empty },
                                        { "CreatedBy", Session["UserID"].ToString() },
                                        { "Notes", "Student created by batch upload." }
                                    };
                                    newStudents.Add(newStudentInfo);
                                }
                            }


                            i++;
                        }
                    }

                    if (student_found > 0)
                    {
                        Session["NewStudents"] = newStudents;
                        showDuplicateStudentPopup();
                    }

                    if (student_added > 0 || student_found > 0 || exhibit_added > 0 || exhibit_not_found > 0)
                    {
                        notMatched.AppendLine($"- {student_added} Students were added successfully");
                        notMatched.AppendLine($"- {student_found} Students already exists in MAP");
                        notMatched.AppendLine($"- {exhibit_added} Exhibits were added successfully");
                        notMatched.AppendLine($"- {exhibit_not_found} Exhibits were not added successfully");
                        WarningMessage = "<h3>Summary : </h3>" + notMatched.ToString();
                    }
                    SuccessMessage = "Your upload has completed.";
                    File.Delete(csvPath);
                    pnlUpload.Style["display"] = "none";
                }
                catch (Exception ex)
                {
                    ErrorMessage = "The following error occurred: " + ex.Message;
                }
            }
            FileUploaded(sender, e);
        }
        private void showDuplicateStudentPopup()
        {
            RadWindow duplicateStudentsPopup = GetParentControl<RadWindow>(this, "modalConfirmDuplicateStudentsPopup");
            var script = "function f(){$find(\"" + duplicateStudentsPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        private T GetParentControl<T>(System.Web.UI.Control control, string id) where T : System.Web.UI.Control
        {
            System.Web.UI.Control foundControl = null;
            System.Web.UI.Control parent = control.Parent;

            while (parent != null && foundControl == null)
            {
                foundControl = parent.FindControl(id);
                if (foundControl == null)
                    parent = parent.Parent;
            }

            return foundControl as T;
        }
    }
}