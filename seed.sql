-- TaskManager seed script
-- Run this against your TaskManagerDb database if you prefer SQL over EF migrations

USE TaskManagerDb;
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tasks' AND xtype='U')
BEGIN
    CREATE TABLE Tasks (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Title       NVARCHAR(200)  NOT NULL,
        Description NVARCHAR(2000) NULL,
        Status      INT            NOT NULL DEFAULT 0,   -- 0=ToDo 1=InProgress 2=Done 3=Blocked
        Priority    INT            NOT NULL DEFAULT 1,   -- 0=Low 1=Medium 2=High 3=Critical
        AssignedTo  NVARCHAR(100)  NULL,
        CreatedDate DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        IsDeleted   BIT            NOT NULL DEFAULT 0
    );
END
GO

-- Summary query (also exposed as GET /api/tasks/summary)
SELECT
    CASE Status
        WHEN 0 THEN 'To Do'
        WHEN 1 THEN 'In Progress'
        WHEN 2 THEN 'Done'
        WHEN 3 THEN 'Blocked'
        ELSE 'Unknown'
    END AS [Status],
    CASE Priority
        WHEN 0 THEN 'Low'
        WHEN 1 THEN 'Medium'
        WHEN 2 THEN 'High'
        WHEN 3 THEN 'Critical'
        ELSE 'Unknown'
    END AS [Priority],
    COUNT(*) AS [Count]
FROM Tasks
WHERE IsDeleted = 0
GROUP BY Status, Priority
ORDER BY Status, Priority;
GO
