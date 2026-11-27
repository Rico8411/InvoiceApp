/*
  این اسکریپت را در دیتابیس InvoiceAppDB اجرا کن.
  نسخه GetInvoices، شناسه داخلی فاکتور را هم برمی‌گرداند.
*/

CREATE OR ALTER PROCEDURE dbo.GetInvoices
    @CustomerName NVARCHAR(100) = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id AS InvoiceId,
        InvoiceNumber,
        InvoiceDate,
        CustomerName
    FROM dbo.Invoices
    WHERE
        (@CustomerName IS NULL OR CustomerName LIKE N'%' + @CustomerName + N'%')
        AND (@FromDate IS NULL OR InvoiceDate >= @FromDate)
        AND (@ToDate IS NULL OR InvoiceDate <= @ToDate)
    ORDER BY InvoiceNumber DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetInvoiceDetails
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ii.ProductId,
        p.Name AS ProductName,
        ii.Quantity,
        ii.UnitPrice,
        ii.Amount
    FROM dbo.InvoiceItems AS ii
    INNER JOIN dbo.Products AS p ON p.Id = ii.ProductId
    WHERE ii.InvoiceId = @InvoiceId
    ORDER BY ii.Id;
END;
GO
