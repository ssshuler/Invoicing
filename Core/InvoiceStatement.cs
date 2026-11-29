namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record InvoiceStatement(decimal PreviousBalance, IReadOnlyList<InvoiceLineItem> LineItems) {
   // payments are negative on the tenant's account, but the invoice shows them as a positive amount
   public decimal PaymentsReceived => -LineItems.Where(i => i.Amount < 0).Sum(i => i.Amount);
   public decimal CurrentCharges => LineItems.Where(i => i.Amount > 0).Sum(i => i.Amount);
   public decimal PaymentDue => Math.Max(0, PreviousBalance - PaymentsReceived + CurrentCharges);
}