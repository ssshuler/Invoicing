using System.Globalization;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class InvoiceStatementBuilder(Book book, TimeZoneInfo? timeZone = null) {
   private const string InvoiceMonthYearFormat = "MM-yyyy";
   private const char InvoiceNumberSeparator = '-';
   private readonly Book book = book;
   private readonly TimeZoneInfo timeZone = timeZone ?? TimeZoneInfo.Local;

   private string AccountId(string accountCode) => book.Accounts.Single(a => a.Code == accountCode).Id;

   // the tenant-side memo describes the posting best, e.g. a payment reference, so it wins over the transaction description when present
   private static InvoiceLineItem ToLineItem(Transaction transaction, Split split) => 
      new(transaction.DatePosted, string.IsNullOrEmpty(split.Memo) ? transaction.Description : split.Memo, split.Value);

   // GnuCash stores the entry time in UTC, but the register shows the local day
   private DateOnly EnteredDay(Transaction transaction) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(transaction.DateEntered, timeZone).DateTime);

   // balance after the last register entry on the given date (inclusive), positive means the tenant owes
   public decimal BalanceAt(string accountCode, DateOnly date) {
      string accountId = AccountId(accountCode);
      return book.Transactions.Where(t => t.DatePosted <= date).SelectMany(t => t.Splits).Where(s => s.AccountId == accountId).Sum(s => s.Value);
   }

   public InvoiceStatement Build(string accountCode, DateOnly? from, DateOnly? to) {
      from ??= DateOnly.MinValue;
      to ??= DateOnly.MaxValue;
      string accountId = AccountId(accountCode);
      //List<InvoiceLineItem> lineItems = [.. book.Transactions
      //   .Where(t => t.DateEntered >= from && t.DateEntered <= to)
      //   .OrderBy(t => t.DatePosted)
      //   .SelectMany(t => t.Splits.Where(s => s.AccountId == accountId).Select(s => ToLineItem(t, s)))
      //];
      //return new InvoiceStatement(BalanceAt(accountCode, from.Value.AddDays(-1)), lineItems);

      List<InvoiceLineItem> lineItems = [.. book.Transactions
         .Where(t => EnteredDay(t) >= from && EnteredDay(t) <= to)
         .OrderBy(t => t.DatePosted)
         .SelectMany(t => t.Splits.Where(s => s.AccountId == accountId)
         .Select(s => ToLineItem(t, s)))];
      decimal previousBalance = from == DateOnly.MinValue ? 0 :
         book.Transactions.Where(t => EnteredDay(t) < from).SelectMany(t => t.Splits).Where(s => s.AccountId == accountId).Sum(s => s.Value);
      return new InvoiceStatement(previousBalance, lineItems);
   }

   // the number uses the invoice date's month and year, not the period start, so it matches the sample (19 April 2016 gives 04-2016)
   public static string GenerateInvoiceNumber(string accountCode, DateOnly invoiceDate) => 
      $"{invoiceDate.ToString(InvoiceMonthYearFormat, CultureInfo.InvariantCulture)}{InvoiceNumberSeparator}{accountCode}";
}