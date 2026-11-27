راهنمای فعال‌سازی مشاهده جزئیات فاکتور

1) ابتدا فایل Database_Updates_GetInvoiceDetails.sql را در SQL Server Management Studio باز کن.
2) دیتابیس InvoiceAppDB را انتخاب کن و کل اسکریپت را اجرا کن.
   این اسکریپت Stored Procedure مربوط به فهرست فاکتورها را به‌روزرسانی می‌کند تا InvoiceId را هم برگرداند و Stored Procedure جدید GetInvoiceDetails را می‌سازد.
3) پوشه InvoiceApp را با Visual Studio باز کن.
4) Build بگیر و برنامه را اجرا کن.
5) وارد «فاکتورهای ثبت‌شده» شو و روی ردیف یک فاکتور دوبار کلیک کن.

پنجره جزئیات شامل شماره فاکتور، تاریخ شمسی، نام مشتری، کالاها، تعداد، قیمت واحد، مبلغ هر ردیف و جمع کل است.

نکته: ساختار دیتابیس بر اساس نام ستون‌هایی که پروژه فعلی استفاده می‌کند نوشته شده است:
Invoices.Id, InvoiceItems.InvoiceId, InvoiceItems.ProductId, InvoiceItems.Quantity,
InvoiceItems.UnitPrice, InvoiceItems.Amount, Products.Id, Products.Name.
