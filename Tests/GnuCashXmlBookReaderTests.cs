using System.Transactions;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

using Transaction = giraffesdoexist.tevton.Invoicing.Core.Transaction;

[TestClass]
public sealed class GnuCashXmlBookReaderTests {
   [TestMethod]
   public void Read_GzippedBookWithOneAccount_ReturnsAccountWithAllFields() {
      using GnuCashFixtureFile fixture = new(TestConstants.SingleAccountBookXml);
      GnuCashXmlBookReader reader = new(fixture.FilePath);
      Book book = reader.Read();
      Account account = book.Accounts.Single();
      Assert.AreEqual(TestConstants.AccountId, account.Id);
      Assert.AreEqual(TestConstants.AccountName, account.Name);
      Assert.AreEqual(TestConstants.AccountCode, account.Code);
      Assert.AreEqual(TestConstants.TenantAccountType, account.Type);
      Assert.AreEqual(TestConstants.AccountParentId, account.ParentId);
   }

   private static Book ReadTestBook() {
      string path = TestsHelper.GetFixturePath(Path.ChangeExtension(TestConstants.TestBookName, TestConstants.GnuCashFileExtension))!;
      return new GnuCashXmlBookReader(path).Read();
   }

   private static readonly Lazy<Book> TestBook = new(ReadTestBook());

   public sealed record AccountCase(string? Code, string? Name = null, string? Type = null, bool ExpectedToExist = true);

   private static IEnumerable<AccountCase> AccountCases => [
      new AccountCase("002BCOO", "Bill Cooper", "ASSET"),
      new AccountCase("002BCOO", "Bill", "ASSET", false),//Wrong name
      new AccountCase("001JDOE", "John Doe"),//missing account type validates
      new AccountCase("001JDOE", "John Doe", "INCORRECT", false),//incorrect account type does not
      new AccountCase("002BC0O", "Bill", "ASSET", false),//Account code does not exist
   ];

   [TestMethod]
   [DynamicData(nameof(AccountCases))]
   public void Read_TestBook_TenantAccountIsPresentOrAbsent(AccountCase expected) {
      IEnumerable<Account> actual = TestBook.Value.Accounts.Where(
         a => a.Code == (expected.Code ?? a.Code) && a.Name == (expected.Name ?? a.Name) && a.Type == (expected.Type ?? a.Type)
      );
      if(expected.ExpectedToExist)
         Assert.IsGreaterThan(0, actual.Count());
      else
         Assert.AreEqual(0, actual.Count());
   }
   public sealed record TransactionCase(string? AccountCode = null, string? Description = null, DateOnly? Date = null, decimal? Amount = null, 
      string? Memo = null, bool ExpectedToExist = true);

   private static IEnumerable<TransactionCase> TransactionCases => [
      new TransactionCase("002BCOO", "Rent for the period 05/05/2026 - 04/06/2026", new DateOnly(2026, 5, 5), 150.00m),
      new TransactionCase("002BCOO", "Rent for the period 05/05/2026 - 04/06/2026", Amount: 151.00m, ExpectedToExist: false),//wrong amount
      new TransactionCase("001JDOE", "Rent for the period 05/05/2026 - 04/06/2026", ExpectedToExist: false),//other tenant's transaction
      new TransactionCase("002BCOO", "Payment received", new DateOnly(2026, 5, 6), -100.00m, ""),//no memo on tenant side
      new TransactionCase("002BCOO", "Payment received", null, null, "BACS payment received", false),//memo is on the bank side only
      new TransactionCase("001JDOE", "payment received", new DateOnly(2026, 1, 1), -600.00m, "cash payment received"),
      new TransactionCase("001JDOE", "Security deposit", new DateOnly(2026, 1, 1), 500.00m),
      new TransactionCase(null, "rent for the period 01/ - 30/ monthly", ExpectedToExist: false),//scheduled transaction template is not a posting
];

   [TestMethod]
   [DynamicData(nameof(TransactionCases))]
   public void Read_TestBook_TransactionIsPresentOrAbsent(TransactionCase expected) {
      Book book = TestBook.Value;
      string? accountId = book.Accounts.SingleOrDefault(a => a.Code == expected.AccountCode)?.Id;
      IEnumerable<Transaction> actual = book.Transactions.Where(
          t => t.Description == (expected.Description ?? t.Description) && 
          t.DatePosted == (expected.Date ?? t.DatePosted) && 
          t.Splits.Any(s => (expected.AccountCode is null || s.AccountId == accountId) &&
          s.Value == (expected.Amount ?? s.Value) && 
          s.Memo == (expected.Memo ?? s.Memo)));
      if(expected.ExpectedToExist)
         Assert.IsGreaterThan(0, actual.Count());
      else
         Assert.AreEqual(0, actual.Count());
   }
}
