using giraffesdoexist.tevton.Invoicing.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class InvoiceStatementBuilderTests {
   private const string TenantCode = "001TEST";
   private const string OtherTenantCode = "002OTHR";
   private const string IncomeAccountId = "income";
   private const string CurrencyId = "GBP";

   public sealed record PostingCase(string AccountCode, DateOnly Date, decimal Amount);

   public sealed record BalanceCase(string Name, PostingCase[] Postings, DateOnly Date, decimal ExpectedBalance);

   private static IEnumerable<BalanceCase> BalanceTestCases => [
      new BalanceCase("No postings", [], new DateOnly(2026, 2, 1), 0.00m),
      new BalanceCase("Charges and payments before the date are summed", [
         new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 100.00m),
         new PostingCase(TenantCode, new DateOnly(2026, 1, 15), -60.00m)
      ], new DateOnly(2026, 2, 1), 40.00m),
      new BalanceCase("Posting on the date is included", [
         new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 100.00m), 
         new PostingCase(TenantCode, new DateOnly(2026, 2, 1), 150.00m)
      ], new DateOnly(2026, 2, 1), 250.00m),
      new BalanceCase("Posting after the date is excluded", [
         new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 100.00m), 
         new PostingCase(TenantCode, new DateOnly(2026, 2, 2), 150.00m)
      ], new DateOnly(2026, 2, 1), 100.00m),
      new BalanceCase("Overpayment gives negative balance", [
         new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 92.70m), 
         new PostingCase(TenantCode, new DateOnly(2026, 1, 5), -92.71m)
      ], new DateOnly(2026, 2, 1), -0.01m),
      new BalanceCase("Other tenant's postings are ignored", [
         new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 100.00m), 
         new PostingCase(OtherTenantCode, new DateOnly(2026, 1, 1), 999.00m)
      ], new DateOnly(2026, 2, 1), 100.00m),
    ];

   private static string AccountId(string code) => $"account-{code}";

   private static Account CreateAccount(string code, string type) => 
      new(AccountId(code), code, code, type, null, string.Empty, string.Empty, string.Empty, CurrencyId, 100);

   private static Transaction CreatePosting(PostingCase posting) => 
      new(Guid.NewGuid().ToString("N"), posting.Date, DateTimeOffset.UnixEpoch, string.Empty, CurrencyId, string.Empty, string.Empty, [
         new Split(Guid.NewGuid().ToString("N"), AccountId(posting.AccountCode), posting.Amount, posting.Amount, string.Empty, string.Empty),
         new Split(Guid.NewGuid().ToString("N"), IncomeAccountId, -posting.Amount, -posting.Amount, string.Empty, string.Empty)
      ]);

   private static Book CreateBook(PostingCase[] postings) => new(
       [
          .. postings.Select(p => p.AccountCode)
          .Append(TenantCode)
          .Distinct()
          .Select(code => CreateAccount(code, "ASSET")),
          CreateAccount(IncomeAccountId, "INCOME"),
       ],
       [.. postings.Select(CreatePosting)]);

   [TestMethod]
   [DynamicData(nameof(BalanceTestCases))]
   public void BalanceAt_SumsAccountPostingsBeforeDate(BalanceCase expected) {
      InvoiceStatementBuilder builder = new(CreateBook(expected.Postings));
      Assert.AreEqual(expected.ExpectedBalance, builder.BalanceAt(TenantCode, expected.Date));
   }

   [TestMethod]
   [DynamicData(nameof(BalanceTestCases))]
   public void Build_PreviousBalance_IsBalanceAtDayBeforeStart(BalanceCase expected) {
      DateOnly from = expected.Date.AddDays(1);
      InvoiceStatementBuilder builder = new(CreateBook(expected.Postings));
      InvoiceStatement statement = builder.Build(TenantCode, from, from.AddMonths(1).AddDays(-1));
      Assert.AreEqual(expected.ExpectedBalance, statement.PreviousBalance);
   }
}