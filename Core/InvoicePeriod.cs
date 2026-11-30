namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record InvoicePeriod(DateOnly From, DateOnly To, DateOnly InvoiceDate) {
   public static InvoicePeriod Resolve(DateOnly? from = null, DateOnly? to = null, DateOnly? invoiceDate = null, DateOnly? lastInvoicedTo = null) {
      DateOnly resolvedInvoiceDate = invoiceDate ?? DateOnly.FromDateTime(DateTime.Now);
      DateOnly resolvedTo = to ?? resolvedInvoiceDate;
      DateOnly resolvedFrom = from ?? (lastInvoicedTo?.AddDays(1) ?? DateOnly.MinValue);
      if(resolvedFrom > resolvedTo)
         throw new InvalidOperationException($"Invoice period start ({resolvedFrom:yyyy-MM-dd}) cannot be after end ({resolvedTo:yyyy-MM-dd}).");
      return new InvoicePeriod(resolvedFrom, resolvedTo, resolvedInvoiceDate);
   }
}
