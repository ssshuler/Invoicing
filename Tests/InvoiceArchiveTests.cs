using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class InvoiceArchiveTests: BaseTests {
   public sealed record PathCase(string InvoiceNumber, DateOnly To, string ExpectedFileName);

   public sealed record LastInvoicedCase(string[] ExistingFiles, string AccountCode, DateOnly? Expected);

   private static IEnumerable<PathCase> PathCases => [
      new PathCase("04-2026-002BCOO", new DateOnly(2026, 4, 19), "04-2026-002BCOO_2026-04-19.pdf"),
      new PathCase("01-2026-001JDOE", new DateOnly(2026, 1, 5), "01-2026-001JDOE_2026-01-05.pdf"),//month and day are zero-padded
   ];

   private InvoiceArchive archive = null!;
   private string directory = null!;

   [TestInitialize]
   public void Setup() {
      directory = Path.Combine(Logger.LogsDirectory, Guid.NewGuid().ToString());
      Directory.CreateDirectory(directory);
      archive = new(directory);
   }

   private static IEnumerable<LastInvoicedCase> LastInvoicedCases => [
      new LastInvoicedCase([], "002BCOO", null),//no invoices yet
      new LastInvoicedCase(["04-2026-002BCOO_2026-04-19.pdf"], "002BCOO", new DateOnly(2026, 4, 19)),
      new LastInvoicedCase(["12-2025-002BCOO_2025-12-19.pdf", "03-2026-002BCOO_2026-03-19.pdf", "01-2026-002BCOO_2026-01-19.pdf", "02-2026-002BCOO_2026-02-19.pdf"], "002BCOO", new DateOnly(2026, 3, 19)),//latest to date wins, not the name order
      new LastInvoicedCase(["04-2026-001JDOE_2026-04-30.pdf"], "002BCOO", null),//other tenant's invoices are ignored
      new LastInvoicedCase(["04-2026-001JDOE_2026-04-30.pdf", "04-2026-002BCOO_2026-04-19.pdf"], "002BCOO", new DateOnly(2026, 4, 19)),
      new LastInvoicedCase(["04-2026-001JDOE_2026-04-30.pdf"], "01JDOE", null),//the account code must match exactly, not as a suffix
      new LastInvoicedCase(["04-2026-002BCOO_2026-04-19.html", "04-2026-002BCOO_2026-04-19.txt", "notes.pdf"], "002BCOO", null),//only pdf files named like invoices count
   ];

   [TestMethod]
   [DynamicData(nameof(PathCases))]
   public void PathFor_CombinesDirectoryInvoiceNumberAndToDate(PathCase expected) {
      Assert.AreEqual(Path.Combine(directory, expected.ExpectedFileName), archive.PathFor(expected.InvoiceNumber, expected.To));
   }

   [TestMethod]
   [DynamicData(nameof(LastInvoicedCases))]
   public void LastInvoicedTo_ReturnsLatestToDateOfTenantInvoices(LastInvoicedCase expected) {
      foreach(string fileName in expected.ExistingFiles)
         Logger.Save("", Path.Combine(directory, fileName));
      Assert.AreEqual(expected.Expected, archive.LastInvoicedTo(expected.AccountCode));
   }

   [TestMethod]
   public void LastInvoicedTo_FindsInvoiceSavedAtPathFor() {
      DateOnly? to = new DateOnly(2026, 4, 19);
      File.WriteAllBytes(archive.PathFor("04-2026-002BCOO", to.Value), []);
      Assert.AreEqual(to, archive.LastInvoicedTo("002BCOO"));
   }
}