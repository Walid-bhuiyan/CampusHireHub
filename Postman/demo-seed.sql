-- Demo data for showing Task Application before Tahsin's Task API is ready.
-- 1. Register + verify a poster account from Postman first
-- 2. Put that email below and run this script on the database

DECLARE @posterEmail NVARCHAR(100) = 'poster@example.com';
DECLARE @posterId INT = (SELECT Id FROM Users WHERE Email = @posterEmail);

IF @posterId IS NULL
BEGIN
    PRINT 'Poster not found. Register this email first.';
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Programming')
    INSERT INTO Categories (Name, Description, IsActive, CreatedAt, UpdatedAt)
    VALUES ('Programming', 'Coding and software tasks', 1, SYSUTCDATETIME(), SYSUTCDATETIME());

INSERT INTO TaskItems (Title, Description, CategoryId, PosterId, Budget, Deadline, Status, IsDeleted, CreatedAt, UpdatedAt)
VALUES ('Build a portfolio website',
        'Need a simple responsive portfolio website using HTML, CSS and JavaScript with 4 pages.',
        (SELECT Id FROM Categories WHERE Name = 'Programming'),
        @posterId, 1500, DATEADD(DAY, 7, SYSUTCDATETIME()), 'Open', 0, SYSUTCDATETIME(), SYSUTCDATETIME());

SELECT Id AS TaskId, Title, Status, Deadline FROM TaskItems WHERE PosterId = @posterId;
