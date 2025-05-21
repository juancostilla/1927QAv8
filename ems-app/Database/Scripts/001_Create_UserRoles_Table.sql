-- 001_Create_UserRoles_Table.sql
-- Create UserRoles table to support multiple role assignments

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ROLES_USER')
BEGIN
    CREATE TABLE ROLES_USER (
        RoleUserID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        RoleID INT NOT NULL,
        DefaultRole BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_ROLES_USER_User FOREIGN KEY (UserID) REFERENCES tblUsers(UserID),
        CONSTRAINT FK_ROLES_USER_Role FOREIGN KEY (RoleID) REFERENCES ROLES(RoleID),
        CONSTRAINT UQ_ROLES_USER_User_Role UNIQUE (UserID, RoleID)
    );
END
