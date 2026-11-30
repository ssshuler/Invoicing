namespace giraffesdoexist.tevton.Invoicing.Core;

public class InvoiceGenerator(Settings settings) {
   public Settings Settings { get; } = settings;

   public GeneratedInvoice Generate(string accountCode, InvoicePeriod invoicePeriod) {
      throw new NotImplementedException();
   }
}
