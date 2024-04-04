using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls
{
    public partial class ChangeAmbassadorRole : System.Web.UI.UserControl
    {
        private (int RolelID, string RoleName) GetRoleData()
        {
            NORCODataContext db = new NORCODataContext();
            var minStageID = db.GetMinimumStageId(Convert.ToInt32(Session["CollegeID"]));
            var stageData = db.GetStageDataByID(Convert.ToInt32(Session["CollegeID"]), minStageID).ToList();
            int roleID = 0;
            string roleName = "";
            foreach (GetStageDataByIDResult item in stageData)
            {
                roleName = item.RoleName;
                roleID = item.RoleId;
            }
            return (roleID, roleName);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (InitiatorRoleIsAvailable(Session["UserID"].ToString()) == 1)
                {
                    var roleData = GetRoleData();
                    lblMessage.InnerText = $"Articulations can only be made from the {roleData.RoleName.ToString()} role. Would you like to switch roles?";
                }
                else
                {
                    lblMessage.InnerText = "You are not authorized to make articulations.";
                    btnConfirm.Visible = false;
                }
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            var roleData = GetRoleData();
            Session["RoleName"] = roleData.RoleName.ToString();
            Session["RoleID"] = roleData.RolelID.ToString();
        }
        
        public int InitiatorRoleIsAvailable(string userID)
        {
            const string connectionString = "NORCOConnectionString";
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT CASE WHEN EXISTS ( SELECT * FROM ROLES_USER RU JOIN ROLES R ON RU.RoleID = R.RoleID JOIN Stages S ON R.RoleID = S.RoleId WHERE RU.UserID = @UserID AND S.[Order] = 1 ) THEN 1 ELSE 0 END ;";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    result = (int)cmd.ExecuteScalar();
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
            return result;
        }
    }
}