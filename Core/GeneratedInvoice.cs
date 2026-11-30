using System;
using System.Collections.Generic;
using System.Text;

namespace giraffesdoexist.tevton.Invoicing.Core;

public record GeneratedInvoice {
   public InvoiceStatement Statement { get; set; }
   public InvoicePeriod Period { get; set; }
   public string? PdfPath { get; set; }
}
