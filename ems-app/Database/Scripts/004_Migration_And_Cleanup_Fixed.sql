-- 004_Migration_And_Cleanup_Fixed.sql
-- Migration and cleanup scripts for union-of-roles model

-- Add indexes to ROLES_USER for performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ROLES_USER_UserID')
BEGIN
    CREATE NONCLUSTERED INDEX IX_ROLES_USER_UserID ON ROLES_USER(UserID);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ROLES_USER_RoleID')
BEGIN
    CREATE NONCLUSTERED INDEX IX_ROLES_USER_RoleID ON ROLES_USER(RoleID);
END

-- Add constraints to prevent redundant role assignments
ALTER TABLE ROLES_USER
ADD CONSTRAINT CHK_NoDuplicateDefaultRole CHECK (
    (SELECT COUNT(*) FROM ROLES_USER WHERE UserID = ROLES_USER.UserID AND DefaultRole = 1) <= 1
);

-- Remove manual role switching prompts from articulation workflow (example)
-- This would be implemented in application code, but a placeholder comment is here for reference

-- Additional cleanup or migration steps can be added here as needed
