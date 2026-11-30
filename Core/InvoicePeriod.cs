using System;
using System.Collections.Generic;
using System.Text;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record InvoicePeriod(DateOnly From, DateOnly To, DateOnly InvoiceDate) {
   public static InvoicePeriod Resolve(DateOnly? from = null, DateOnly? to = null, DateOnly? invoiceDate = null, DateOnly? lastInvoicedTo = null) {
      throw new NotImplementedException();
   }
}
