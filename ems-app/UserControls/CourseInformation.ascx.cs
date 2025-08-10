using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls
{
    public partial class CourseInformation : System.Web.UI.UserControl
    {
        private int outline_id = 0;
        private int college_id = 0;

        public int OutlineID
        {
            get { return outline_id; }
            set { outline_id = value; }
        }

        public int CollegeID
        {
            get { return college_id; }
            set { college_id = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                sqlCoursesDetails.SelectParameters["outline_id"].DefaultValue = OutlineID.ToString();
                sqlStudentLearningOutcome.SelectParameters["outline_id"].DefaultValue = OutlineID.ToString();
                sqlPrograms.SelectParameters["outline_id"].DefaultValue = OutlineID.ToString();
                sqlPrograms.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();
                sqlCrossListingCourses.SelectParameters["outline_id"].DefaultValue = OutlineID.ToString();
            }
        }

        protected void rptCourseDetails_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var drv = (DataRowView)e.Item.DataItem;
                var label16 = (Label)e.Item.FindControl("Label16");
                if (label16 != null)
                {
                    label16.Text = drv["_Units"].ToString().Split('-')[0].Trim();
                }
            }
        }
    }
}