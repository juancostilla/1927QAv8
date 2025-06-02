-- Migration script to add attributing_role column to audit log tables

IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'attributing_role' AND Object_ID = Object_ID(N'UserActionAuditLog')
)
BEGIN
    ALTER TABLE UserActionAuditLog
    ADD attributing_role NVARCHAR(100) NULL;
END

-- Note: Coordinate deployment order as follows:
-- 1. Run this migration to update the database schema.
-- 2. Deploy backend code that computes union-of-roles and logs attributing_role.
-- 3. Deploy updated frontend that hides role-switch UI.
-- 4. Perform smoke tests with users having multiple roles to verify permission flows.
