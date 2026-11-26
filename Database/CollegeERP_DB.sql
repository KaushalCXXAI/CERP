/*
    College ERP System - SQL Server database script
    Target: SQL Server 2012 or later (tested on SQL Server 2025 Express LocalDB)
    Execution: Open in SQL Server Management Studio and press F5, or run with sqlcmd.

    WARNING: This script drops and recreates CollegeERP_DB. Run it only when
    you want to reset the sample database.
*/

IF DB_ID(N'CollegeERP_DB') IS NOT NULL
BEGIN
    ALTER DATABASE [CollegeERP_DB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [CollegeERP_DB];
END
GO

CREATE DATABASE [CollegeERP_DB];
GO

USE [CollegeERP_DB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE dbo.Departments
(
    DepartmentId   INT IDENTITY(1,1) NOT NULL,
    DepartmentName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Departments PRIMARY KEY (DepartmentId),
    CONSTRAINT UQ_Departments_Name UNIQUE (DepartmentName)
);
GO

CREATE TABLE dbo.Faculty
(
    FacultyId    INT IDENTITY(1,1) NOT NULL,
    FacultyName  NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL,
    Phone        NVARCHAR(20) NOT NULL,
    DepartmentId INT NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Faculty_IsActive DEFAULT (1),
    CONSTRAINT PK_Faculty PRIMARY KEY (FacultyId),
    CONSTRAINT UQ_Faculty_Email UNIQUE (Email),
    CONSTRAINT FK_Faculty_Department FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId)
);
GO

CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     NVARCHAR(50) NOT NULL,
    PasswordHash VARBINARY(32) NOT NULL,
    PasswordSalt VARBINARY(16) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(20) NOT NULL,
    Email        NVARCHAR(150) NULL,
    FacultyId    INT NULL,
    StudentId    INT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedOn    DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Faculty', N'Student')),
    CONSTRAINT FK_Users_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Faculty (FacultyId) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Students
(
    StudentId        INT IDENTITY(1,1) NOT NULL,
    EnrollmentNumber NVARCHAR(50) NOT NULL,
    FullName         NVARCHAR(100) NOT NULL,
    Email            NVARCHAR(150) NOT NULL,
    Phone            NVARCHAR(20) NOT NULL,
    DepartmentId     INT NOT NULL,
    Semester         INT NOT NULL,
    AdmissionDate    DATE NOT NULL,
    IsActive         BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT (1),
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT UQ_Students_Enrollment UNIQUE (EnrollmentNumber),
    CONSTRAINT UQ_Students_Email UNIQUE (Email),
    CONSTRAINT CK_Students_Semester CHECK (Semester BETWEEN 1 AND 8),
    CONSTRAINT FK_Students_Department FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId)
);
GO

ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_Student
    FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId) ON DELETE NO ACTION;
GO

CREATE TABLE dbo.Subjects
(
    SubjectId    INT IDENTITY(1,1) NOT NULL,
    SubjectCode  NVARCHAR(50) NOT NULL,
    SubjectName  NVARCHAR(150) NOT NULL,
    DepartmentId INT NOT NULL,
    Semester     INT NOT NULL,
    FacultyId    INT NULL,
    CONSTRAINT PK_Subjects PRIMARY KEY (SubjectId),
    CONSTRAINT UQ_Subjects_Code UNIQUE (SubjectCode),
    CONSTRAINT CK_Subjects_Semester CHECK (Semester BETWEEN 1 AND 8),
    CONSTRAINT FK_Subjects_Department FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId),
    CONSTRAINT FK_Subjects_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Faculty (FacultyId) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Attendance
(
    AttendanceId   INT IDENTITY(1,1) NOT NULL,
    StudentId      INT NOT NULL,
    SubjectId      INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    Status         NVARCHAR(10) NOT NULL,
    MarkedByUserId INT NULL,
    CreatedOn      DATETIME2 NOT NULL CONSTRAINT DF_Attendance_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Attendance PRIMARY KEY (AttendanceId),
    CONSTRAINT UQ_Attendance_Student_Subject_Date UNIQUE (StudentId, SubjectId, AttendanceDate),
    CONSTRAINT CK_Attendance_Status CHECK (Status IN (N'Present', N'Absent')),
    CONSTRAINT FK_Attendance_Student FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_Attendance_Subject FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects (SubjectId) ON DELETE CASCADE,
    CONSTRAINT FK_Attendance_MarkedBy FOREIGN KEY (MarkedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Marks
(
    MarkId           INT IDENTITY(1,1) NOT NULL,
    StudentId        INT NOT NULL,
    SubjectId        INT NOT NULL,
    MaximumMarks     DECIMAL(6,2) NOT NULL,
    ObtainedMarks    DECIMAL(6,2) NOT NULL,
    UpdatedByUserId  INT NULL,
    UpdatedOn        DATETIME2 NOT NULL CONSTRAINT DF_Marks_UpdatedOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Marks PRIMARY KEY (MarkId),
    CONSTRAINT UQ_Marks_Student_Subject UNIQUE (StudentId, SubjectId),
    CONSTRAINT CK_Marks_Range CHECK (MaximumMarks > 0 AND ObtainedMarks >= 0 AND ObtainedMarks <= MaximumMarks),
    CONSTRAINT FK_Marks_Student FOREIGN KEY (StudentId) REFERENCES dbo.Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_Marks_Subject FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects (SubjectId) ON DELETE CASCADE,
    CONSTRAINT FK_Marks_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Notices
(
    NoticeId         INT IDENTITY(1,1) NOT NULL,
    Title            NVARCHAR(200) NOT NULL,
    [Description]    NVARCHAR(MAX) NOT NULL,
    PublishedDate    DATE NOT NULL,
    CreatedByUserId  INT NOT NULL,
    CreatedOn        DATETIME2 NOT NULL CONSTRAINT DF_Notices_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Notices PRIMARY KEY (NoticeId),
    CONSTRAINT FK_Notices_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (UserId)
);
GO

CREATE UNIQUE INDEX UQ_Users_Student ON dbo.Users (StudentId) WHERE StudentId IS NOT NULL;
CREATE UNIQUE INDEX UQ_Users_Faculty ON dbo.Users (FacultyId) WHERE FacultyId IS NOT NULL;
CREATE INDEX IX_Students_Department_Semester ON dbo.Students (DepartmentId, Semester);
CREATE INDEX IX_Faculty_Department ON dbo.Faculty (DepartmentId);
CREATE INDEX IX_Subjects_Department_Semester ON dbo.Subjects (DepartmentId, Semester);
CREATE INDEX IX_Subjects_Faculty ON dbo.Subjects (FacultyId);
CREATE INDEX IX_Attendance_Subject_Date ON dbo.Attendance (SubjectId, AttendanceDate);
CREATE INDEX IX_Attendance_Student_Subject ON dbo.Attendance (StudentId, SubjectId);
CREATE INDEX IX_Marks_Subject ON dbo.Marks (SubjectId);
CREATE INDEX IX_Notices_PublishedDate ON dbo.Notices (PublishedDate DESC);
GO

/* --------------------------------------------------------------------------
   Sample data. Explicit identity values keep the relationships easy to read.
   -------------------------------------------------------------------------- */

SET IDENTITY_INSERT dbo.Departments ON;
INSERT INTO dbo.Departments (DepartmentId, DepartmentName) VALUES
    (1, N'Computer Engineering'),
    (2, N'Electronics & Telecommunication'),
    (3, N'Mechanical Engineering'),
    (4, N'Civil Engineering'),
    (5, N'Electrical Engineering');
SET IDENTITY_INSERT dbo.Departments OFF;
GO

SET IDENTITY_INSERT dbo.Faculty ON;
INSERT INTO dbo.Faculty (FacultyId, FacultyName, Email, Phone, DepartmentId, IsActive) VALUES
    (1, N'Dr. Suresh Kumar', N'suresh.kumar@college.edu', N'9876501001', 1, 1),
    (2, N'Prof. Anita Desai', N'anita.desai@college.edu', N'9876501002', 1, 1),
    (3, N'Dr. Ramesh Iyer',   N'ramesh.iyer@college.edu',  N'9876501003', 2, 1),
    (4, N'Prof. Kavita Joshi',N'kavita.joshi@college.edu', N'9876501004', 3, 1);
SET IDENTITY_INSERT dbo.Faculty OFF;
GO

/*
    Password hashing: PBKDF2 with SHA-256, 16-byte random salt, 10,000 iterations,
    32-byte derived key. CRPTPGRAPHIC NOTE: the hashes below were generated with
    the same parameters used by BLL/PasswordHasher.cs in the application.
    Default passwords: admin / Admin@123, faculty1..faculty4 / Faculty@123,
    2023CSE001 / Student@123.
    Additional student logins are created by an administrator from the Student
    add/edit form; they are stored with the same hash parameters and N'Student' role.
*/
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, Username, PasswordHash, PasswordSalt, FullName, Role, Email, FacultyId, IsActive) VALUES
    (1, N'admin',
     0x0B4E58DE7B727B4B8DE01FFEC6F9CC014BD65915CB189081E243DAF375214832,
     0x2569A7F57EFBC9B72388418C9A8C8949,
     N'College Administrator', N'Admin', N'admin@college.edu', NULL, 1),
    (2, N'faculty1',
     0xB35582DE43A88B113822C2EF17B90C813ADE4334B3055B577A863056904389C9,
     0xC4DCC34EC17D8BE8264F7371361116BC,
     N'Dr. Suresh Kumar', N'Faculty', N'suresh.kumar@college.edu', 1, 1),
    (3, N'faculty2',
     0x7E908FC38484EF7578E200AE92465F7E1F546FD2D7DFD1BD75F4867E6DDAC618,
     0x6F983F71E5E1D8A67FC0D0E07B39722F,
     N'Prof. Anita Desai', N'Faculty', N'anita.desai@college.edu', 2, 1),
    (4, N'faculty3',
     0x2C790B0C3DF81BC39F66EB4A69A75561E14E9BACC67BCF818403416F97D5CB3D,
     0xD55994967D708A4462BF14C72D6BB4B1,
     N'Dr. Ramesh Iyer', N'Faculty', N'ramesh.iyer@college.edu', 3, 1),
    (5, N'faculty4',
     0xB38F09F73AC4AD363E3F70301AA9B4622CB54E272C7897D648ED045846E8EAC4,
     0x292C25031EA2A38BA54013818B8F90F3,
     N'Prof. Kavita Joshi', N'Faculty', N'kavita.joshi@college.edu', 4, 1);
SET IDENTITY_INSERT dbo.Users OFF;
GO

SET IDENTITY_INSERT dbo.Students ON;
INSERT INTO dbo.Students (StudentId, EnrollmentNumber, FullName, Email, Phone, DepartmentId, Semester, AdmissionDate, IsActive) VALUES
    (1,  N'2023CSE001', N'Aarav Sharma',  N'aarav.sharma@student.college.edu',  N'9876100001', 1, 3, N'2023-07-15', 1),
    (2,  N'2023CSE002', N'Diya Patel',    N'diya.patel@student.college.edu',    N'9876100002', 1, 3, N'2023-07-15', 1),
    (3,  N'2023CSE003', N'Kabir Mehta',   N'kabir.mehta@student.college.edu',   N'9876100003', 1, 3, N'2023-07-15', 1),
    (4,  N'2023CSE004', N'Ananya Rao',    N'ananya.rao@student.college.edu',    N'9876100004', 1, 3, N'2023-07-15', 1),
    (5,  N'2024CSE005', N'Rohan Verma',   N'rohan.verma@student.college.edu',   N'9876100005', 1, 1, N'2024-08-01', 1),
    (6,  N'2024CSE006', N'Sneha Iyer',    N'sneha.iyer@student.college.edu',    N'9876100006', 1, 1, N'2024-08-01', 1),
    (7,  N'2023ECE001', N'Vikram Singh',  N'vikram.singh@student.college.edu',  N'9876100007', 2, 3, N'2023-07-18', 1),
    (8,  N'2023ECE002', N'Meera Nair',    N'meera.nair@student.college.edu',    N'9876100008', 2, 3, N'2023-07-18', 1),
    (9,  N'2022MEC001', N'Arjun Kumar',   N'arjun.kumar@student.college.edu',   N'9876100009', 3, 5, N'2022-07-20', 1),
    (10, N'2022MEC002', N'Pooja Bansal',  N'pooja.bansal@student.college.edu',  N'9876100010', 3, 5, N'2022-07-20', 1),
    (11, N'2023CIV001', N'Neha Gupta',    N'neha.gupta@student.college.edu',    N'9876100011', 4, 3, N'2023-07-22', 1),
    (12, N'2023ELE001', N'Rahul Desai',   N'rahul.desai@student.college.edu',   N'9876100012', 5, 3, N'2023-07-22', 1);
SET IDENTITY_INSERT dbo.Students OFF;
GO

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role, Email, StudentId, IsActive)
VALUES (N'2023CSE001',
        0x2CF09FDBBB1729DC01642215D9921357744B4557DC01676A094FF7EFFAE3246F,
        0x31415926535897932384626433832795,
        N'Aarav Sharma', N'Student', N'aarav.sharma@student.college.edu', 1, 1);
GO

SET IDENTITY_INSERT dbo.Subjects ON;
INSERT INTO dbo.Subjects (SubjectId, SubjectCode, SubjectName, DepartmentId, Semester, FacultyId) VALUES
    (1, N'CS301', N'Data Structures',          1, 3, 1),
    (2, N'CS302', N'Database Management Systems', 1, 3, 2),
    (3, N'CS101', N'Programming Fundamentals', 1, 1, 2),
    (4, N'EC301', N'Digital Electronics',      2, 3, 3),
    (5, N'EC302', N'Signals and Systems',      2, 3, 3),
    (6, N'ME501', N'Machine Design',           3, 5, 4),
    (7, N'CE301', N'Structural Analysis',      4, 3, NULL),
    (8, N'EE301', N'Electrical Circuits',      5, 3, NULL);
SET IDENTITY_INSERT dbo.Subjects OFF;
GO

SET IDENTITY_INSERT dbo.Attendance ON;
INSERT INTO dbo.Attendance (AttendanceId, StudentId, SubjectId, AttendanceDate, Status, MarkedByUserId) VALUES
    (1,  1, 1, N'2026-10-05', N'Present', 2),
    (2,  2, 1, N'2026-10-05', N'Present', 2),
    (3,  3, 1, N'2026-10-05', N'Absent',  2),
    (4,  4, 1, N'2026-10-05', N'Present', 2),
    (5,  1, 1, N'2026-10-12', N'Present', 2),
    (6,  2, 1, N'2026-10-12', N'Absent',  2),
    (7,  3, 1, N'2026-10-12', N'Present', 2),
    (8,  4, 1, N'2026-10-12', N'Present', 2),
    (9,  1, 1, N'2026-10-19', N'Present', 2),
    (10, 2, 1, N'2026-10-19', N'Present', 2),
    (11, 3, 1, N'2026-10-19', N'Present', 2),
    (12, 4, 1, N'2026-10-19', N'Absent',  2),
    (13, 1, 2, N'2026-10-06', N'Present', 3),
    (14, 2, 2, N'2026-10-06', N'Present', 3),
    (15, 3, 2, N'2026-10-06', N'Absent',  3),
    (16, 4, 2, N'2026-10-06', N'Present', 3),
    (17, 1, 2, N'2026-10-13', N'Present', 3),
    (18, 2, 2, N'2026-10-13', N'Absent',  3),
    (19, 3, 2, N'2026-10-13', N'Present', 3),
    (20, 4, 2, N'2026-10-13', N'Present', 3),
    (21, 7, 4, N'2026-10-08', N'Present', 4),
    (22, 8, 4, N'2026-10-08', N'Absent',  4),
    (23, 9, 6, N'2026-10-09', N'Present', 5),
    (24, 10, 6, N'2026-10-09', N'Present', 5);
SET IDENTITY_INSERT dbo.Attendance OFF;
GO

SET IDENTITY_INSERT dbo.Marks ON;
INSERT INTO dbo.Marks (MarkId, StudentId, SubjectId, MaximumMarks, ObtainedMarks, UpdatedByUserId) VALUES
    (1, 1, 1, 100, 88, 2),
    (2, 2, 1, 100, 74, 2),
    (3, 3, 1, 100, 91, 2),
    (4, 4, 1, 100, 67, 2),
    (5, 1, 2, 100, 82, 3),
    (6, 2, 2, 100, 79, 3),
    (7, 7, 4, 100, 85, 4),
    (8, 9, 6, 100, 72, 5);
SET IDENTITY_INSERT dbo.Marks OFF;
GO

SET IDENTITY_INSERT dbo.Notices ON;
INSERT INTO dbo.Notices (NoticeId, Title, [Description], PublishedDate, CreatedByUserId) VALUES
    (1, N'Mid-Semester Examination Schedule',
        N'The mid-semester examinations will begin on 7 December 2026. The detailed timetable has been published on the college notice board. Students are advised to carry their identity cards.',
        N'2026-11-20', 1),
    (2, N'Library Timing Update',
        N'From 1 December 2026, the central library will remain open from 8:00 AM to 9:00 PM on all working days. Reference books can be issued for a maximum of seven days.',
        N'2026-11-18', 1),
    (3, N'Industry Guest Lecture',
        N'Mr. Rajat Bose, Senior Software Engineer, will deliver a guest lecture on modern software practices in the main auditorium at 11:00 AM on 28 November 2026. All interested students and faculty are welcome.',
        N'2026-11-15', 1),
    (4, N'Attendance Regularity Notice',
        N'Students with attendance below 75 percent in any subject are requested to meet the concerned faculty member and submitting a valid reason for absence where applicable.',
        N'2026-11-10', 1);
SET IDENTITY_INSERT dbo.Notices OFF;
GO

DBCC CHECKIDENT ('dbo.Departments', RESEED, 5);
DBCC CHECKIDENT ('dbo.Faculty', RESEED, 4);
DBCC CHECKIDENT ('dbo.Users', RESEED, 6);
DBCC CHECKIDENT ('dbo.Students', RESEED, 12);
DBCC CHECKIDENT ('dbo.Subjects', RESEED, 8);
DBCC CHECKIDENT ('dbo.Attendance', RESEED, 24);
DBCC CHECKIDENT ('dbo.Marks', RESEED, 8);
DBCC CHECKIDENT ('dbo.Notices', RESEED, 4);
GO

SELECT
    (SELECT COUNT(*) FROM dbo.Students)  AS Students,
    (SELECT COUNT(*) FROM dbo.Faculty)   AS Faculty,
    (SELECT COUNT(*) FROM dbo.Subjects)  AS Subjects,
    (SELECT COUNT(*) FROM dbo.Attendance) AS AttendanceRecords,
    (SELECT COUNT(*) FROM dbo.Marks)     AS MarksRecords,
    (SELECT COUNT(*) FROM dbo.Notices)   AS Notices;
GO
