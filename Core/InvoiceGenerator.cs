namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class InvoiceGenerator(Settings settings) {
   public GeneratedInvoice Generate(string accountCode, DateOnly? from = null, DateOnly? to = null, DateOnly? invoiceDate = null) {
      TenantDetails tenant = settings.Get(accountCode);
      InvoiceArchive archive = new(settings.OutputDirectory);
      DateOnly? lastInvoicedTo = Directory.Exists(settings.OutputDirectory) ? archive.LastInvoicedTo(accountCode) : null;
      InvoicePeriod period = InvoicePeriod.Resolve(from, to, invoiceDate, lastInvoicedTo);
      Book book = new GnuCashXmlBookReader(settings.BookPath).Read();
      InvoiceStatement statement = new InvoiceStatementBuilder(book, settings.TimeZone).Build(accountCode, period.From, period.To);
      string invoiceNumber = InvoiceStatementBuilder.GenerateInvoiceNumber(accountCode, period.InvoiceDate);
      string html = new HtmlInvoiceRenderer(settings.TemplatePath).Render(statement, tenant, invoiceNumber, period.InvoiceDate);
      string pdfPath = archive.PathFor(invoiceNumber, period.To);
      Directory.CreateDirectory(settings.OutputDirectory);
      HtmlInvoiceRenderer.SaveAsPdf(html, pdfPath);
      return new GeneratedInvoice(statement, period, pdfPath);
   }
}
