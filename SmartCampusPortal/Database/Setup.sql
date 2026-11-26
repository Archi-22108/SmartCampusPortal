USE master;
GO
IF DB_ID(N'SmartCampusDb') IS NULL
    CREATE DATABASE SmartCampusDb;
GO
USE SmartCampusDb;
GO
IF OBJECT_ID(N'dbo.ServiceRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRequests (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        StudentName NVARCHAR(100) NOT NULL,
        Department NVARCHAR(40) NOT NULL,
        ServiceType NVARCHAR(50) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        RequestDate DATETIME2 NOT NULL DEFAULT GETDATE()
    );

    INSERT INTO dbo.ServiceRequests
        (StudentName, Department, ServiceType, Description, Priority, Status)
    VALUES
        ('Aarav Mehta', 'CE', 'IT Support', 'Campus Wi-Fi authentication issue in Lab 3.', 'High', 'Pending'),
        ('Diya Patel', 'IT', 'Library', 'Requesting renewal extension for reference textbooks.', 'Low', 'Resolved'),
        ('Kabir Shah', 'EC', 'Maintenance', 'Projector HDMI port not responding in Room 204.', 'Medium', 'In Progress'),
        ('Meera Joshi', 'CE', 'Transport', 'Updated bus route pass request for evening shift.', 'Medium', 'Pending');
END;
GO
