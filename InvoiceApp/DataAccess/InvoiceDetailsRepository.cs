using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InvoiceApp.DataAccess
{
    internal class InvoiceDetailsRepository
    {
        public List<InvoiceItem> GetInvoiceItems(int invoiceId)
        {
            List<InvoiceItem> items = new List<InvoiceItem>();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command =
                Database.CreateStoredProcedureCommand(connection, "GetInvoiceDetails"))
            {
                command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = invoiceId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        InvoiceItem item = new InvoiceItem(
                            Convert.ToInt32(reader["ProductId"]),
                            reader["ProductName"].ToString(),
                            Convert.ToInt32(reader["Quantity"]),
                            Convert.ToDecimal(reader["UnitPrice"])
                        );

                        items.Add(item);
                    }
                }
            }

            return items;
        }
    }
}
