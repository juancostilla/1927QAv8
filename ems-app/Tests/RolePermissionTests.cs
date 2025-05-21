using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ems_app.Controllers;
using ems_app.Common.infrastructure;

namespace ems_app.Tests
{
    [TestClass]
    public class RolePermissionTests
    {
        private const int TEST_USER_ID = 1; // Update with a valid test user ID

        [TestMethod]
        public void TestGetCombinedPermissions()
        {
            // Arrange & Act
            var combinedPermissions = UserRoles.GetCombinedPermissions(TEST_USER_ID);

            // Assert
            Assert.IsNotNull(combinedPermissions, "Combined permissions should not be null");
            // Add specific permission assertions based on test user's roles
        }

        [TestMethod]
        public void TestGetMostPermissiveRole()
        {
            // Arrange
            string[] testPages = new string[] 
            { 
                "/modules/articulation/review.aspx",
                "/modules/ambassador/dashboard.aspx",
                "/modules/default.aspx"
            };

            foreach (var page in testPages)
            {
                // Act
                var activeRole = UserRoles.GetMostPermissiveRole(TEST_USER_ID, page);

                // Assert
                Assert.IsNotNull(activeRole, $"Active role should not be null for page {page}");
                Console.WriteLine($"Page: {page}, Active Role: {activeRole}");
            }
        }

        [TestMethod]
        public void TestHasPermission()
        {
            // Arrange
            string[] permissions = new string[]
            {
                "administrator",
                "reviewarticulations",
                "articulationofficer",
                "sendarticulations",
                "vrcstaff"
            };

            foreach (var permission in permissions)
            {
                // Act
                var hasPermission = UserRoles.HasPermission(TEST_USER_ID, permission);

                // Assert
                Console.WriteLine($"Permission {permission}: {hasPermission}");
            }
        }

        [TestMethod]
        public void TestRoleAuditLogging()
        {
            // Arrange
            var testAction = "TestAction";
            var testActiveRole = "TestRole";
            var testAllRoles = "Role1, Role2";
            var testPageContext = "/test/page.aspx";

            // Act & Assert - Should not throw exception
            RoleAuditLogger.LogUserAction(
                TEST_USER_ID,
                testAction,
                testActiveRole,
                testAllRoles,
                testPageContext
            );

            // Test permission source
            var source = RoleAuditLogger.GetPermissionSource(TEST_USER_ID, "Administrator");
            Assert.IsNotNull(source, "Permission source should not be null");
        }
    }
}
