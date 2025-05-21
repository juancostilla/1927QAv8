using System;
using System.Web.UI;

namespace ems_app.UserControls
{
    public partial class AdoptArticulations : System.Web.UI.UserControl
    {
        public string AceID { get; set; }
        public string TeamRevd { get; set; }
        public int CollegeID { get; set; }
        public string Subject { get; set; }
        public string CourseNumber { get; set; }
        public bool ByACEID { get; set; }
        public bool ByCourseSubject { get; set; }
        public bool ExcludeAdopted { get; set; }
        public bool ExcludeDenied { get; set; }
        public int ExcludeArticulationOverYears { get; set; }
        public int RoleID { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
        public bool OnlyImplemented { get; set; }
        public bool BySubjectCourseCIDNumber { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Initialization logic if needed
        }
    }
}