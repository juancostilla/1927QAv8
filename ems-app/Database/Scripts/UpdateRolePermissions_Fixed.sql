USE NORCO
GO

-- Update ROLES table to ensure all permission columns exist
IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = 'SendArticulations' AND Object_ID = Object_ID('ROLES'))
BEGIN
    ALTER TABLE ROLES ADD SendArticulations bit NOT NULL DEFAULT(0)
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = 'VRCStaff' AND Object_ID = Object_ID('ROLES'))
BEGIN
    ALTER TABLE ROLES ADD VRCStaff bit NOT NULL DEFAULT(0)
END
GO

-- Create function to get combined permissions for a user
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetUserCombinedPermissions]') AND type in (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[GetUserCombinedPermissions]
GO

CREATE FUNCTION [dbo].[GetUserCombinedPermissions]
(
    @UserID int
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        CAST(MAX(CAST(R.isAdministrator AS INT)) AS BIT) AS IsAdministrator,
        CAST(MAX(CAST(R.ReviewArticulations AS INT)) AS BIT) AS ReviewArticulations,
        CAST(MAX(CAST(R.isArticulationOfficer AS INT)) AS BIT) AS IsArticulationOfficer,
        CAST(MAX(CAST(R.SendArticulations AS INT)) AS BIT) AS SendArticulations,
        CAST(MAX(CAST(R.VRCStaff AS INT)) AS BIT) AS VRCStaff
    FROM ROLES_USER RU
    JOIN ROLES R ON RU.RoleID = R.RoleID
    WHERE RU.UserID = @UserID
)
GO

-- Create function to get most permissive role
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetMostPermissiveRole]') AND type in (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[GetMostPermissiveRole]
GO

CREATE FUNCTION [dbo].[GetMostPermissiveRole]
(
    @UserID int,
    @PageContext varchar(100)
)
RETURNS varchar(50)
AS
BEGIN
    DECLARE @RoleName varchar(50)

    IF @PageContext LIKE '%articulation%'
    BEGIN
        SELECT TOP 1 @RoleName = R.RoleName
        FROM ROLES_USER RU
        JOIN ROLES R ON RU.RoleID = R.RoleID
        WHERE RU.UserID = @UserID AND R.RoleName = 'Initiator'
        
        IF @RoleName IS NOT NULL
            RETURN @RoleName
    END

    IF @PageContext LIKE '%ambassador%'
    BEGIN
        SELECT TOP 1 @RoleName = R.RoleName
        FROM ROLES_USER RU
        JOIN ROLES R ON RU.RoleID = R.RoleID
        WHERE RU.UserID = @UserID AND R.RoleName = 'Ambassador'
        
        IF @RoleName IS NOT NULL
            RETURN @RoleName
    END

    SELECT TOP 1 @RoleName = R.RoleName
    FROM ROLES_USER RU
    JOIN ROLES R ON RU.RoleID = R.RoleID
    WHERE RU.UserID = @UserID
    ORDER BY 
        CAST(R.isAdministrator AS INT) +
        CAST(R.isArticulationOfficer AS INT) +
        CAST(R.ReviewArticulations AS INT) +
        CAST(R.SendArticulations AS INT) +
        CAST(R.VRCStaff AS INT) DESC

    RETURN @RoleName
END
GO

-- Create stored procedure to get user roles with permissions
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetUserRolesWithPermissions]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[GetUserRolesWithPermissions]
GO

CREATE PROCEDURE [dbo].[GetUserRolesWithPermissions]
    @UserID int
AS
BEGIN
    SELECT 
        R.RoleID,
        R.RoleName,
        R.isAdministrator,
        R.ReviewArticulations,
        R.isArticulationOfficer,
        R.SendArticulations,
        R.VRCStaff
    FROM ROLES_USER RU
    JOIN ROLES R ON RU.RoleID = R.RoleID
    WHERE RU.UserID = @UserID
END
GO
