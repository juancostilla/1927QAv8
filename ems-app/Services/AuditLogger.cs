using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ems_app.Utility.Logging
{
    public static class AuditLogger
    {
        // Log an audit event with optional grantingRole
        public static void Log(int userId, string actionName, string additionalData = "", string grantingRole = "")
        {
            // TODO: Implement actual logging to DB or file
            // For now, just output to debug console
            string logEntry = $"UserId: {userId}, Action: {actionName}, GrantingRole: {grantingRole}, AdditionalData: {additionalData}";
            System.Diagnostics.Debug.WriteLine(logEntry);
        }

        public static void LogUserRoleSet(int userId, string assignedRoles)
        {
            // TODO: Implement actual logging to DB or file
            string logEntry = $"UserId: {userId}, Action: UserRoleSet, AssignedRoles: {assignedRoles}";
            System.Diagnostics.Debug.WriteLine(logEntry);
        }
    }
}
