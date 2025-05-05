using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ems_app.Utility
{
    public class AppConstants
    {
        public enum ApplicationLogType
        {
            Error = 1,
            Login = 2,
            UploadedDocument = 3,
            AccessToModule = 4,
            EmailSent = 5,
            UpdateOrDeleteStudent = 6,
            UpdateUserPassword = 7,
            ViewDetailsArticulation = 8,
            PrintArticulation = 9,
            DeleteArticulation = 10,
            ApproveArticulation = 11,
            DenyArticulation = 12,
            UploadMultipleStudents = 13,
            InsertManuallyStudent = 14
        }
    }
}