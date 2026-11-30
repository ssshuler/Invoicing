using System;
using System.Collections.Generic;
using System.Text;

namespace giraffesdoexist.tevton.Invoicing.Core;

public class InvoicePeriod {
   public DateOnly From { get; }
   public DateOnly To { get; }
   public DateOnly InvoiceDate { get; }
   public InvoicePeriod(DateOnly? from, DateOnly? to, DateOnly? invoiceDate) {
      InvoiceDate = invoiceDate ?? DateOnly.FromDateTime(DateTime.Now);
      From = from ?? DateOnly.MinValue;
      To = to ?? InvoiceDate;
      
   }

   public static InvoicePeriod? Resolve(DateOnly? from, DateOnly? to, DateOnly? invoiceDate, DateOnly? lastInvoicedTo) {
      throw new NotImplementedException();
   }
}
