using System;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Reflection;

namespace ems_app
{
    [Table(Name = "RoleResult")]
    public class RoleResult
    {
        [Column(Name = "RoleID", IsPrimaryKey = true)]
        public int RoleID { get; set; }

        [Column(Name = "RoleName")]
        public string RoleName { get; set; }
    }

    public partial class NORCODataContext
    {
        public NORCODataContext() :
        base(global::System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString, mappingSource)
        {
            OnCreated();
        }

        [Function(Name = "dbo.spROLES_USER_GetRolesByUserID")]
        public ISingleResult<RoleResult> spROLES_USER_GetRolesByUserID([Parameter(Name = "UserID", DbType = "Int")] int userID)
        {
            IExecuteResult result = this.ExecuteMethodCall(this, ((MethodInfo)(MethodInfo.GetCurrentMethod())), userID);
            return ((ISingleResult<RoleResult>)(result.ReturnValue));
        }
    }
}
