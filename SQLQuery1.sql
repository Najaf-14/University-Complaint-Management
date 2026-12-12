
USE UniversityComplaintDB;
GO

-- 1. Departments
CREATE TABLE Departments
(
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
    DepartmentHead NVARCHAR(100),
    ContactEmail NVARCHAR(150),
    ContactNumber NVARCHAR(20),
    TotalStudents INT DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active'
);
GO

-- 2. Students
CREATE TABLE Students
(
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    RegistrationNumber NVARCHAR(30) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20),
    DepartmentID INT,
    Semester INT,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (DepartmentID)
    REFERENCES Departments(DepartmentID)
);
GO

-- 3. Admins
CREATE TABLE Admins
(
    AdminID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 4. Staff
CREATE TABLE Staff
(
    StaffID INT IDENTITY(1,1) PRIMARY KEY,
    StaffCode NVARCHAR(30) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    DepartmentID INT,
    Role NVARCHAR(50),
    Phone NVARCHAR(20),
    Status NVARCHAR(20) DEFAULT 'Active',

    FOREIGN KEY (DepartmentID)
    REFERENCES Departments(DepartmentID)
);
GO

-- 5. Complaints
CREATE TABLE Complaints
(
    ComplaintID INT IDENTITY(1,1) PRIMARY KEY,
    ComplaintCode NVARCHAR(30) NOT NULL UNIQUE,
    StudentID INT NOT NULL,
    DepartmentID INT,
    Title NVARCHAR(200) NOT NULL,
    Category NVARCHAR(100),
    Priority NVARCHAR(20) DEFAULT 'Medium',
    Location NVARCHAR(200),
    Description NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(30) DEFAULT 'Pending',
    SubmittedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentID)
    REFERENCES Students(StudentID),

    FOREIGN KEY (DepartmentID)
    REFERENCES Departments(DepartmentID),

    CHECK (Priority IN ('Low', 'Medium', 'High', 'Urgent')),

    CHECK (Status IN
    ('Pending', 'In Progress', 'Resolved', 'Rejected'))
);
GO

-- 6. Assignments
CREATE TABLE Assignments
(
    AssignmentID INT IDENTITY(1,1) PRIMARY KEY,
    ComplaintID INT NOT NULL,
    StaffID INT NOT NULL,
    AssignedByAdminID INT,
    AssignedAt DATETIME DEFAULT GETDATE(),
    Notes NVARCHAR(500),

    FOREIGN KEY (ComplaintID)
    REFERENCES Complaints(ComplaintID),

    FOREIGN KEY (StaffID)
    REFERENCES Staff(StaffID),

    FOREIGN KEY (AssignedByAdminID)
    REFERENCES Admins(AdminID)
);
GO

-- 7. Notifications
CREATE TABLE Notifications
(
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    NotificationType NVARCHAR(50),
    IsForAllStudents BIT DEFAULT 0,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentID)
    REFERENCES Students(StudentID)
);
GO

-- 8. Feedback
CREATE TABLE Feedback
(
    FeedbackID INT IDENTITY(1,1) PRIMARY KEY,
    ComplaintID INT NOT NULL UNIQUE,
    StudentID INT NOT NULL,
    Rating INT NOT NULL,
    Comment NVARCHAR(1000),
    SubmittedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ComplaintID)
    REFERENCES Complaints(ComplaintID),

    FOREIGN KEY (StudentID)
    REFERENCES Students(StudentID),

    CHECK (Rating BETWEEN 1 AND 5)
);
GO

-- 9. Complaint History
CREATE TABLE ComplaintHistory
(
    HistoryID INT IDENTITY(1,1) PRIMARY KEY,
    ComplaintID INT NOT NULL,
    Activity NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    UpdatedBy NVARCHAR(100),
    UpdatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ComplaintID)
    REFERENCES Complaints(ComplaintID)
);
GO

-- 10. Audit Logs
CREATE TABLE AuditLogs
(
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(100),
    UserRole NVARCHAR(50),
    Activity NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

PRINT 'UniversityComplaintDB tables created successfully.';
GO

