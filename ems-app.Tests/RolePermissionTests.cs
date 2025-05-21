using Microsoft.VisualStudio.TestTools.UnitTesting;
using ems_app.Controllers;
using ems_app.Common.infrastructure;
using System.Collections.Generic;

namespace ems_app.Tests
{
    [TestClass]
    public class RolePermissionTests
    {
        [TestMethod]
        public void GetCombinedPermissions_WithMultipleRoles_ReturnsCombinedPermissions()
        {
            // Arrange
            int userId = 1;
            var expectedPermissions = new UserRoles.RolePermissions
            {
                IsAdministrator = true,
                ReviewArticulations = true,
                IsArticulationOfficer = false,
                SendArticulations = true,
                VRCStaff = false
            };

            // Act
            var actualPermissions = UserRoles.GetCombinedPermissions(userId);

            // Assert
            Assert.AreEqual(expectedPermissions.IsAdministrator, actualPermissions.IsAdministrator);
            Assert.AreEqual(expectedPermissions.ReviewArticulations, actualPermissions.ReviewArticulations);
            Assert.AreEqual(expectedPermissions.IsArticulationOfficer, actualPermissions.IsArticulationOfficer);
            Assert.AreEqual(expectedPermissions.SendArticulations, actualPermissions.SendArticulations);
            Assert.AreEqual(expectedPermissions.VRCStaff, actualPermissions.VRCStaff);
        }

        [TestMethod]
        public void GetMostPermissiveRole_OnArticulationPage_PrioritizesInitiatorRole()
        {
            // Arrange
            int userId = 1;
            string currentPage = "/modules/faculty/ArticulationsPendingToReview.aspx";

            // Act
            string activeRole = UserRoles.GetMostPermissiveRole(userId, currentPage);

            // Assert
            Assert.AreEqual("Initiator", activeRole);
        }

        [TestMethod]
        public void GetMostPermissiveRole_OnAmbassadorPage_PrioritizesAmbassadorRole()
        {
            // Arrange
            int userId = 1;
            string currentPage = "/modules/ambassador/Dashboard.aspx";

            // Act
            string activeRole = UserRoles.GetMostPermissiveRole(userId, currentPage);

            // Assert
            Assert.AreEqual("Ambassador", activeRole);
        }

        [TestMethod]
        public void LogUserAction_WithMultipleRoles_LogsAllRoles()
        {
            // Arrange
            int userId = 1;
            string action = "ApproveArticulation";
            string activeRole = "Initiator";
            string allRoles = "Initiator, Ambassador";
            string pageContext = "/modules/faculty/ArticulationsPendingToReview.aspx";

            // Act & Assert (no exception should be thrown)
            RoleAuditLogger.LogUserAction(userId, action, activeRole, allRoles, pageContext);
        }

        [TestMethod]
        public void GetPermissionSource_ReturnsCorrectRole()
        {
            // Arrange
            int userId = 1;
            string permission = "ReviewArticulations";

            // Act
            string roleGrantingPermission = RoleAuditLogger.GetPermissionSource(userId, permission);

            // Assert
            Assert.IsNotNull(roleGrantingPermission);
            Assert.AreNotEqual("Unknown", roleGrantingPermission);
        }
    }
}
