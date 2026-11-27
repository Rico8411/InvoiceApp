InvoiceApp - Authentication and Audit Log update

1. Open InvoiceApp in Visual Studio. Back up your original project folder first.
2. In SSMS, select InvoiceAppDB and run Database_Updates_Auth_Audit.sql.
   It creates the audit table and the CreateUser, InsertAuditLog, GetAuditLogs stored procedures.
   The Users table must already exist from the earlier SQL script.
3. Rebuild the project in Visual Studio. This update was not compiled in this environment.
4. Run the application. If the Users table is empty, the login screen switches to first-admin setup.
   Create the initial admin account (password minimum 6 characters), then sign in.
5. Admins can create users and toggle account activation in User Management.
   Every signed-in user can open Audit Log. Invoice creation is logged with invoice ID, number,
   customer, and total. Login, failed login, user creation, and user status changes are also logged.

Important:
- Passwords are salted and hashed using PBKDF2; raw passwords are not stored.
- Date filters in the Audit Log form are Gregorian DateTimePicker dates.
- Audit logging for invoice creation occurs after the invoice/item inserts. The existing app currently
  does not use database transactions, so a partial invoice save remains a separate existing risk.
- This is a starter audit system, not a tamper-proof audit solution. Users with SQL permissions
  can modify/delete audit rows; restrict database permissions for production use.
