using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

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
      Assert.AreEqual(TestConstants.AccountType, account.Type);
      Assert.AreEqual(TestConstants.AccountParentId, account.ParentId);
   }

   [TestMethod]
   public void ReadsTestBookSuccessfully() {
      var testbookFilePath = TestsHelper.GetFixturePath(Path.ChangeExtension(TestConstants.TestBookName, TestConstants.GnuCashFileExtension));
      GnuCashXmlBookReader reader = new(testbookFilePath!);
      Book book = reader.Read();
      var accounts = book.Accounts;
      Assert.IsGreaterThanOrEqualTo(2, accounts.Count());

   }
}
