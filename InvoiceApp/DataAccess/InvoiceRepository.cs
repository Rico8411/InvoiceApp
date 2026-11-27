using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InvoiceApp.DataAccess
{
    internal class InvoiceRepository
    {
        public int GetNextInvoiceNumber()
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command =
                Database.CreateStoredProcedureCommand(
                    connection, "GetNextInvoiceNumber"))
            {
                object result = command.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
        public int InsertInvoice(
        int invoiceNumber,
        DateTime invoiceDate,
        TimeSpan invoiceTime,
        string customerName,
        int customerId)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command =
                Database.CreateStoredProcedureCommand(
                    connection, "InsertInvoice"))
            {
                command.Parameters.Add("@InvoiceNumber", SqlDbType.Int)
                    .Value = invoiceNumber;

                command.Parameters.Add("@InvoiceDate", SqlDbType.Date)
                    .Value = invoiceDate.Date;

                command.Parameters.Add("@InvoiceTime", SqlDbType.Time)
                    .Value = invoiceTime;

                command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100)
                    .Value = customerName;

                command.Parameters.Add("@CustomerId", SqlDbType.Int)
                    .Value = customerId;

                object result = command.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
        public List<InvoiceListItem> GetInvoices(
    string customerName,
    DateTime? fromDate,
    DateTime? toDate)
        {
            List<InvoiceListItem> invoices = new List<InvoiceListItem>();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("GetInvoices", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(customerName)
                        ? (object)DBNull.Value
                        : customerName;

                command.Parameters.Add("@FromDate", SqlDbType.Date).Value =
                    fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value;

                command.Parameters.Add("@ToDate", SqlDbType.Date).Value =
                    toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        InvoiceListItem invoice = new InvoiceListItem();

                        invoice.InvoiceId = Convert.ToInt32(reader["InvoiceId"]);
                        invoice.InvoiceNumber = Convert.ToInt32(reader["InvoiceNumber"]);
                        invoice.InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]);
                        invoice.CustomerName = reader["CustomerName"].ToString();

                        invoices.Add(invoice);
                    }
                }
            }

            return invoices;
        }
    }
}
