using giraffesdoexist.tevton.Invoicing.Cli;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class InvoiceGeneratorTests: BaseTests {
   private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById(TestConstants.LondonTimeZoneId);
   private string outputDirectory = null!;
   private InvoiceGenerator generator = null!;

   [TestInitialize]
   public void Setup() {
      outputDirectory = Path.Combine(Logger.LogsDirectory, Guid.NewGuid().ToString(), "invoices");//does not exist yet, the generator creates it
      Settings settings = Settings.Load(TestsHelper.GetSettingsFileName()) with { OutputDirectory = outputDirectory };
      generator = new InvoiceGenerator(settings);
   }

   private GeneratedInvoice Generate(string accountCode, DateOnly? to) =>
      generator.Generate(accountCode, to: to, invoiceDate: TestConstants.Today);

   private static List<string> Texts(GeneratedInvoice invoice) => [.. invoice.Statement.LineItems.Select(i => i.Text)];

   [TestMethod]
   public void Generate_FirstInvoice_CoversWholeHistoryAndSavesPdf() {
      GeneratedInvoice invoice = Generate(TestConstants.BillCooperAccountCode, null);
      Assert.AreEqual(DateOnly.MinValue, invoice.Period.From);
      Assert.AreEqual(TestConstants.Today, invoice.Period.To);
      Assert.AreEqual(Path.Combine(outputDirectory, "11-2026-002BCOO_2026-11-30.pdf"), invoice.PdfPath);
      Assert.IsTrue(File.Exists(invoice.PdfPath));
      Assert.IsTrue(File.ReadAllBytes(invoice.PdfPath).AsSpan().StartsWith("%PDF-"u8));
      Assert.AreEqual(0m, invoice.Statement.PreviousBalance);
      Assert.Contains("Rent for the period 05/05/2026 - 04/06/2026", Texts(invoice));
      Assert.HasCount(3, invoice.Statement.LineItems);
      Assert.AreEqual(100.00m, invoice.Statement.PaymentsReceived);
      Assert.AreEqual(300.00m, invoice.Statement.CurrentCharges);
      Assert.AreEqual(200.00m, invoice.Statement.PaymentDue);
   }

   [TestMethod]
   public void Generate_SecondInvoice_StartsWhereTheFirstEndedWithNoGapAndNoOverlap() {
      GeneratedInvoice first = Generate(TestConstants.JohnDoeAccountCode, new DateOnly(2026, 11, 28));
      GeneratedInvoice second = Generate(TestConstants.JohnDoeAccountCode, new DateOnly(2026, 11, 29));
      Assert.AreNotEqual(first.PdfPath, second.PdfPath);
      Assert.AreEqual(first.Period.To.AddDays(1), second.Period.From);
      Assert.AreEqual(first.Statement.PreviousBalance - first.Statement.PaymentsReceived + first.Statement.CurrentCharges, second.Statement.PreviousBalance);
      Assert.IsEmpty(first.Statement.LineItems.Intersect(second.Statement.LineItems));
      Assert.Contains("rent for the period 01/03/2026 - 30/03/2026", Texts(second));
   }

   [TestMethod]
   public void Generate_NothingNewToInvoice_ThrowsInvalidOperationException() {
      Generate(TestConstants.JohnDoeAccountCode, new DateOnly(2026, 11, 28));
      Assert.Throws<InvalidOperationException>(() => Generate(TestConstants.JohnDoeAccountCode, new DateOnly(2026, 11, 28)));
   }
}