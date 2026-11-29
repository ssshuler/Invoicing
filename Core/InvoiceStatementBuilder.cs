using System.Globalization;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class InvoiceStatementBuilder(Book book) {
   private const string InvoiceMonthYearFormat = "MM-yyyy";
   private const char InvoiceNumberSeparator = '-';
   private readonly Book book = book;

   private string AccountId(string accountCode) => book.Accounts.Single(a => a.Code == accountCode).Id;

   // the tenant-side memo describes the posting best, e.g. a payment reference, so it wins over the transaction description when present
   private static InvoiceLineItem ToLineItem(Transaction transaction, Split split) => 
      new(transaction.DatePosted, string.IsNullOrEmpty(split.Memo) ? transaction.Description : split.Memo, split.Value);

   // balance after the last register entry on the given date (inclusive), positive means the tenant owes
   public decimal BalanceAt(string accountCode, DateOnly date) {
      string accountId = AccountId(accountCode);
      return book.Transactions.Where(t => t.DatePosted <= date).SelectMany(t => t.Splits).Where(s => s.AccountId == accountId).Sum(s => s.Value);
   }

   public InvoiceStatement Build(string accountCode, DateOnly from, DateOnly to) {
      string accountId = AccountId(accountCode);
      List<InvoiceLineItem> lineItems = [.. book.Transactions
         .Where(t => t.DatePosted >= from && t.DatePosted <= to)
         .OrderBy(t => t.DatePosted)
         .SelectMany(t => t.Splits.Where(s => s.AccountId == accountId).Select(s => ToLineItem(t, s)))
      ];
      return new InvoiceStatement(BalanceAt(accountCode, from.AddDays(-1)), lineItems);
   }

   // the number uses the invoice date's month and year, not the period start, so it matches the sample (19 April 2016 gives 04-2016)
   public static string GenerateInvoiceNumber(string accountCode, DateOnly invoiceDate) => 
      $"{invoiceDate.ToString(InvoiceMonthYearFormat, CultureInfo.InvariantCulture)}{InvoiceNumberSeparator}{accountCode}";
}