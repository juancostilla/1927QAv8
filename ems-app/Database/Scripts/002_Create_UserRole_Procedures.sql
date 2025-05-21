-- 002_Create_UserRole_Procedures.sql
-- Stored procedures for managing user roles

-- Procedure to get roles with permissions for a user
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetUserRolesWithPermissions]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [dbo].[GetUserRolesWithPermissions];
GO

CREATE PROCEDURE [dbo].[GetUserRolesWithPermissions]
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT R.RoleID, R.RoleName, 
           R.isAdministrator, R.ReviewArticulations,
           R.isArticulationOfficer, R.SendArticulations,
           R.VRCStaff
    FROM ROLES_USER RU
    JOIN ROLES R ON RU.RoleID = R.RoleID
    WHERE RU.UserID = @UserID;
END
GO

-- Procedure to add a role to a user if not already assigned
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AddUserRole]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [dbo].[AddUserRole];
GO

CREATE PROCEDURE [dbo].[AddUserRole]
    @UserID INT,
    @RoleID INT,
    @DefaultRole BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM ROLES_USER WHERE UserID = @UserID AND RoleID = @RoleID)
    BEGIN
        INSERT INTO ROLES_USER (UserID, RoleID, DefaultRole)
        VALUES (@UserID, @RoleID, @DefaultRole);
    END
END
GO

-- Procedure to remove a role from a user
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RemoveUserRole]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [dbo].[RemoveUserRole];
GO

CREATE PROCEDURE [dbo].[RemoveUserRole]
    @UserID INT,
    @RoleID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM ROLES_USER WHERE UserID = @UserID AND RoleID = @RoleID;
END
GO
