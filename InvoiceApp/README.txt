InvoiceApp - UI Designer Refresh

This package contains redesigned WinForms Designer files for the six existing forms:
- FrmMainMenu.Designer.cs
- FrmInvoice.Designer.cs
- FrmInvoiceList.Designer.cs
- FrmInvoiceDetails.Designer.cs
- FrmSelectProduct.Designer.cs
- FrmSelectCustomer.Designer.cs

Important:
1. Back up the current six Designer files.
2. Replace the matching files in the InvoiceApp project with these versions.
3. In Visual Studio, use Show All Files if needed, then Include In Project for files not already included.
4. Build the solution.
5. Run and test each form.

Design decisions:
- RightToLeftLayout is explicitly false on all six forms.
- RightToLeft remains Yes where appropriate for Persian UI text.
- Existing control names and Designer event hookups have been retained.
- The application logic files (.cs), repositories, models, SQL, and project file are not included or changed.
- Build/runtime validation could not be performed here; validate in Visual Studio.
