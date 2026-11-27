using System;
using System.Globalization;

namespace InvoiceApp.Models
{
    public class InvoiceListItem
    {
        public int InvoiceId { get; set; }
        public int InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }

        public string InvoiceDatePersian
        {
            get
            {
                PersianCalendar calendar = new PersianCalendar();

                return string.Format(
                    "{0:0000}/{1:00}/{2:00}",
                    calendar.GetYear(InvoiceDate),
                    calendar.GetMonth(InvoiceDate),
                    calendar.GetDayOfMonth(InvoiceDate)
                );
            }
        }
    }
}
