namespace ems_app.UserControls.students
{
    public partial class AdoptArticulations
    {
        protected global::System.Web.UI.WebControls.HiddenField hvUserName;
        protected global::System.Web.UI.WebControls.HiddenField hvUserID;
        protected global::System.Web.UI.WebControls.HiddenField hvCollegeID;
        protected global::System.Web.UI.WebControls.HiddenField hvAppID;
        protected global::System.Web.UI.WebControls.HiddenField hvUserStage;
        protected global::System.Web.UI.WebControls.HiddenField hvUserStageOrder;
        protected global::System.Web.UI.WebControls.HiddenField hvExcludeArticulationOverYears;
        protected global::System.Web.UI.WebControls.HiddenField hvFirstStage;
        protected global::System.Web.UI.WebControls.HiddenField hvLastStage;

        protected global::System.Web.UI.WebControls.HiddenField hfAceID;
        protected global::System.Web.UI.WebControls.HiddenField hfTeamRevd;
        protected global::System.Web.UI.WebControls.HiddenField hfCourseNumber;
        protected global::System.Web.UI.WebControls.HiddenField hfSubject;
        protected global::System.Web.UI.WebControls.HiddenField hfByCourseSubject;
        protected global::System.Web.UI.WebControls.HiddenField hfByACEID;
        protected global::System.Web.UI.WebControls.HiddenField hfExcludeAdopted;
        protected global::System.Web.UI.WebControls.HiddenField hfExcludeDenied;
        protected global::System.Web.UI.WebControls.HiddenField hfExcludeArticulationOverYears;
        protected global::System.Web.UI.WebControls.HiddenField hfOnlyImplemented;
        protected global::System.Web.UI.WebControls.HiddenField hfBySubjectCourseCIDNumber;

        protected global::Telerik.Web.UI.RadWindowManager RadWindowManagerAdopt;
        protected global::Telerik.Web.UI.RadWindowManager RadWindowManagerAdp;
        // Corrected namespace for DisplayMessages
        protected global::ems_app.Common.DisplayMessages DisplayMessagesControl;
        protected global::System.Web.UI.WebControls.SqlDataSource sqlSubjects;
        protected global::System.Web.UI.WebControls.SqlDataSource sqlAllSubjects;
        protected global::System.Web.UI.WebControls.SqlDataSource sqlOtherCollegeArticulations;
        protected global::System.Web.UI.WebControls.SqlDataSource sqlRoles;

        protected global::Telerik.Web.UI.RadCheckBox rchkExcludeAdopted;
        protected global::Telerik.Web.UI.RadCheckBox rchkExcludeDenied;
        protected global::Telerik.Web.UI.RadCheckBox rchkOnlyImplemented;
        protected global::Telerik.Web.UI.RadCheckBox rchkSubjectCourseCIDNumber;

        protected global::Telerik.Web.UI.RadGrid rgOtherCollegeArticulations;
        protected global::Telerik.Web.UI.RadContextMenu rcmAdoptArticulations;
    }
}
