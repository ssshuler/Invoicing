namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class InvoiceStatementBuilder {
   private readonly Book _book;

   public InvoiceStatementBuilder(Book book) => _book = book;

   // balance after the last register entry on the given date (inclusive), positive means the tenant owes
   public decimal BalanceAt(string accountCode, DateOnly date) {
      string accountId = _book.Accounts.Single(a => a.Code == accountCode).Id;
      return _book.Transactions.Where(t => t.DatePosted <= date).SelectMany(t => t.Splits).Where(s => s.AccountId == accountId).Sum(s => s.Value);
   }

   public InvoiceStatement Build(string accountCode, DateOnly from, DateOnly to) => new(BalanceAt(accountCode, from.AddDays(-1)));
}