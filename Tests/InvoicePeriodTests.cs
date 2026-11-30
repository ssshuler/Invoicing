using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class InvoicePeriodTests {
   private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Now);

   public sealed record ResolveCase(DateOnly? From, DateOnly? To, DateOnly? InvoiceDate, DateOnly? LastInvoicedTo, InvoicePeriod Expected);

   public sealed record EmptyPeriodCase(DateOnly? From, DateOnly? To, DateOnly? InvoiceDate, DateOnly? LastInvoicedTo);

   private static IEnumerable<ResolveCase> ResolveCases => [
      //nothing invoiced yet, the statement starts at the first transaction:
      new ResolveCase(null, null, null, null, InvoicePeriod.Resolve(null, Today, Today)),
      //starts the day after the last invoice:
      new ResolveCase(null, null, null, new DateOnly(2026, 3, 19), new InvoicePeriod(new DateOnly(2026, 3, 20), Today, Today)),
      //explicit start wins:
      new ResolveCase(new DateOnly(2026, 1, 1), null, null, new DateOnly(2026, 3, 19), new InvoicePeriod(new DateOnly(2026, 1, 1), Today, Today)),
      //explicit end:
      new ResolveCase(null, new DateOnly(2026, 4, 30), null, new DateOnly(2026, 3, 19), 
         new InvoicePeriod(new DateOnly(2026, 3, 20), new DateOnly(2026, 4, 30), Today)),
      //end defaults to the invoice date, not to today:
      new ResolveCase(null, null, new DateOnly(2026, 4, 1), null, InvoicePeriod.Resolve(null, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 1))),
      //end and invoice date are independent
      new ResolveCase(null, new DateOnly(2026, 4, 30), new DateOnly(2026, 4, 1), null, InvoicePeriod.Resolve(null, new DateOnly(2026, 4, 30), new DateOnly(2026, 4, 1))),
      //a one-day period is valid
      new ResolveCase(Today, Today, null, null, new InvoicePeriod(Today, Today, Today)),
   ];

   private static IEnumerable<EmptyPeriodCase> EmptyPeriodCases => [
      new EmptyPeriodCase(null, null, null, Today),
      new EmptyPeriodCase(Today.AddDays(1), null, null, null),
      new EmptyPeriodCase(new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 1), null, null),
      new EmptyPeriodCase(null, null, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 1)),
   ];

   [TestMethod]
   [DynamicData(nameof(ResolveCases))]
   public void Resolve_AppliesDefaultsInOrder(ResolveCase expected) =>
      Assert.AreEqual(expected.Expected, InvoicePeriod.Resolve(expected.From, expected.To, expected.InvoiceDate, expected.LastInvoicedTo));

   [TestMethod]
   [DynamicData(nameof(EmptyPeriodCases))]
   public void Resolve_StartAfterEnd_ThrowsInvalidOperationException(EmptyPeriodCase empty) =>
      Assert.Throws<InvalidOperationException>(() => InvoicePeriod.Resolve(empty.From, empty.To, empty.InvoiceDate, empty.LastInvoicedTo));
}