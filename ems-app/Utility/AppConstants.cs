using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ems_app.Utility
{
    public class AppConstants
    {
        public static class ApplicationLogType
        {
            public const int Error = 1;
            public const int Login = 2;
            public const int UploadedDocument = 3;
            public const int AccessToModule = 4;
            public const int EmailSent = 5;
            public const int UpdateOrDeleteStudent = 6;
            public const int UpdateUserPassword = 7;
            public const int ViewDetailsArticulation = 8;
            public const int PrintArticulation = 9;
            public const int DeleteArticulation = 10;
            public const int ApproveArticulation = 11;
            public const int DenyArticulation = 12;
            public const int UploadMultipleStudents = 13;
            public const int InsertManuallyStudent = 14;
        }
    }
}