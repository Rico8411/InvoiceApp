/* Run against InvoiceAppDB after the Users table has been created as described previously. */
IF OBJECT_ID('dbo.AuditLogs','U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs
    (
        LogId BIGINT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NULL,
        Username NVARCHAR(100) NOT NULL,
        Action NVARCHAR(50) NOT NULL,
        EntityName NVARCHAR(100) NOT NULL,
        EntityId INT NULL,
        Description NVARCHAR(500) NULL,
        OldValue NVARCHAR(MAX) NULL,
        NewValue NVARCHAR(MAX) NULL,
        LogDate DATETIME2 NOT NULL CONSTRAINT DF_AuditLogs_LogDate DEFAULT SYSDATETIME()
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.CreateUser
    @Username NVARCHAR(50), @FullName NVARCHAR(150), @PasswordHash NVARCHAR(500), @Role NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Users(Username,FullName,PasswordHash,Role,IsActive)
    VALUES(@Username,@FullName,@PasswordHash,@Role,1);
END;
GO
CREATE OR ALTER PROCEDURE dbo.InsertAuditLog
    @UserId INT=NULL, @Username NVARCHAR(100), @Action NVARCHAR(50), @EntityName NVARCHAR(100),
    @EntityId INT=NULL, @Description NVARCHAR(500)=NULL, @OldValue NVARCHAR(MAX)=NULL, @NewValue NVARCHAR(MAX)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AuditLogs(UserId,Username,Action,EntityName,EntityId,Description,OldValue,NewValue)
    VALUES(@UserId,@Username,@Action,@EntityName,@EntityId,@Description,@OldValue,@NewValue);
END;
GO
CREATE OR ALTER PROCEDURE dbo.GetAuditLogs
    @FromDate DATE=NULL, @ToDate DATE=NULL, @Username NVARCHAR(100)=NULL, @EntityName NVARCHAR(100)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LogId,UserId,Username,Action,EntityName,EntityId,Description,OldValue,NewValue,LogDate
    FROM dbo.AuditLogs
    WHERE (@FromDate IS NULL OR LogDate >= @FromDate)
      AND (@ToDate IS NULL OR LogDate < DATEADD(DAY,1,@ToDate))
      AND (@Username IS NULL OR Username LIKE N'%' + @Username + N'%')
      AND (@EntityName IS NULL OR EntityName LIKE N'%' + @EntityName + N'%')
    ORDER BY LogId DESC;
END;
GO
