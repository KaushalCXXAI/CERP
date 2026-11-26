SET NOCOUNT ON;
GO

IF COL_LENGTH(N'dbo.Users', N'StudentId') IS NULL
    ALTER TABLE dbo.Users ADD StudentId INT NULL;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UQ_Users_Student' AND is_unique_constraint = 1)
    ALTER TABLE dbo.Users DROP CONSTRAINT UQ_Users_Student;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UQ_Users_Student')
    CREATE UNIQUE INDEX UQ_Users_Student ON dbo.Users (StudentId) WHERE StudentId IS NOT NULL;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UQ_Users_Faculty' AND is_unique_constraint = 1)
    ALTER TABLE dbo.Users DROP CONSTRAINT UQ_Users_Faculty;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UQ_Users_Faculty')
    CREATE UNIQUE INDEX UQ_Users_Faculty ON dbo.Users (FacultyId) WHERE FacultyId IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Users') AND name = N'FK_Users_Student')
    ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_Student
        FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId) ON DELETE NO ACTION;
GO

DECLARE @sql NVARCHAR(MAX);
SELECT @sql = N'ALTER TABLE dbo.Users DROP CONSTRAINT ' + QUOTENAME(name)
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.Users')
  AND definition LIKE N'%Role%';
IF @sql IS NOT NULL EXEC sp_executesql @sql;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'dbo.Users') AND name = N'CK_Users_Role')
    ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Faculty', N'Student'));
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'2023CSE001')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role, Email, StudentId, IsActive)
    SELECT N'2023CSE001',
           0x2CF09FDBBB1729DC01642215D9921357744B4557DC01676A094FF7EFFAE3246F,
           0x31415926535897932384626433832795,
           N'Aarav Sharma',
           N'Student',
           N'aarav.sharma@student.college.edu',
           s.StudentId,
           1
    FROM dbo.Students s
    WHERE s.EnrollmentNumber = N'2023CSE001'
      AND NOT EXISTS (SELECT 1 FROM dbo.Users u WHERE u.StudentId = s.StudentId);
END;
GO

SELECT UserId, Username, Role, IsActive, FacultyId, StudentId
FROM dbo.Users
ORDER BY UserId;
GO
