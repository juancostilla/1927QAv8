-- Add PermissionContext column to UserActionLog table if it doesn't exist
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[UserActionLog]') 
    AND name = 'PermissionContext'
)
BEGIN
    ALTER TABLE [dbo].[UserActionLog]
    ADD [PermissionContext] NVARCHAR(MAX) NULL
END
GO

-- Create index on UserID for better query performance
IF NOT EXISTS (
    SELECT * FROM sys.indexes 
    WHERE name='IX_UserActionLog_UserID' 
    AND object_id = OBJECT_ID('UserActionLog')
)
BEGIN
    CREATE INDEX [IX_UserActionLog_UserID] ON [dbo].[UserActionLog]([UserID])
END
GO

-- Update existing records with empty PermissionContext
UPDATE [dbo].[UserActionLog]
SET [PermissionContext] = ''
WHERE [PermissionContext] IS NULL
GO

-- Create a view to analyze role-based actions
IF EXISTS (SELECT * FROM sys.views WHERE name = 'vw_UserRoleActions')
    DROP VIEW [dbo].[vw_UserRoleActions]
GO

CREATE VIEW [dbo].[vw_UserRoleActions]
AS
SELECT 
    ua.UserID,
    ua.Action,
    ua.ActiveRole,
    ua.AllRoles,
    ua.PageContext,
    ua.PermissionContext,
    ua.Timestamp
FROM 
    UserActionLog ua
GO

-- Create stored procedure for permission source analysis
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetPermissionSources')
    DROP PROCEDURE [dbo].[sp_GetPermissionSources]
GO

CREATE PROCEDURE [dbo].[sp_GetPermissionSources]
    @UserID int,
    @Permission nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        R.RoleName,
        CASE 
            WHEN @Permission = 'Administrator' THEN R.isAdministrator
            WHEN @Permission = 'ReviewArticulations' THEN R.ReviewArticulations
            WHEN @Permission = 'ArticulationOfficer' THEN R.isArticulationOfficer
            WHEN @Permission = 'SendArticulations' THEN R.SendArticulations
            WHEN @Permission = 'VRCStaff' THEN R.VRCStaff
        END as HasPermission
    FROM 
        ROLES R
        JOIN ROLES_USER RU ON R.RoleID = RU.RoleID
    WHERE 
        RU.UserID = @UserID
        AND (
            (@Permission = 'Administrator' AND R.isAdministrator = 1)
            OR (@Permission = 'ReviewArticulations' AND R.ReviewArticulations = 1)
            OR (@Permission = 'ArticulationOfficer' AND R.isArticulationOfficer = 1)
            OR (@Permission = 'SendArticulations' AND R.SendArticulations = 1)
            OR (@Permission = 'VRCStaff' AND R.VRCStaff = 1)
        )
END
GO
