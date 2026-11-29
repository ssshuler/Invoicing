using giraffesdoexist.tevton.Invoicing.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mono.Cecil.Cil;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class InvoiceStatementBuilderTests {
   private const string TenantCode = "001TEST";
   private const string OtherTenantCode = "002OTHR";
   private const string IncomeAccountId = "income";
   private const string CurrencyId = "GBP";
   private const string OverpaidTenantCode = "003OVRP";
   private const string EmptyTenantCode = "004NONE";
   private const string JanuaryRentText = "Rent for the period 01/01/2026 - 31/01/2026";
   private const string FebruaryRentText = "Rent for the period 01/02/2026 - 28/02/2026";
   private const string PaymentDescription = "Payment received";
   private const string PaymentMemo = "BACS payment received";
   private const string AdvanceTenantCode = "005ADVC";
   private const string AdvanceRentText1 = "Rent for the period 23/01/2026 - 22/02/2026";
   private const string AdvanceRentText2 = "Rent for the period 23/02/2026 - 22/03/2026";
   private const string LateNightTenantCode = "006LATE";
   private const string JulyRentText = "Rent for the period 10/07/2026 - 09/08/2026";
   private const string LondonTimeZoneId = "Europe/London";
   private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById(LondonTimeZoneId);
   private static readonly string[] TenantCodes = [TenantCode, OtherTenantCode, OverpaidTenantCode, EmptyTenantCode, AdvanceTenantCode, LateNightTenantCode];
   public sealed record PostingCase(string AccountCode, DateOnly Date, decimal Amount, string Description = "", string Memo = "", DateTime? Entered = null);

   // entered is a UTC instant, as GnuCash stores it
   private static DateTimeOffset EnteredAt(PostingCase posting) => new(posting.Entered ?? posting.Date.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);
   private static readonly PostingCase[] Postings = [
      new PostingCase(TenantCode, new DateOnly(2026, 1, 1), 100.00m, JanuaryRentText),
      new PostingCase(TenantCode, new DateOnly(2026, 1, 15), -60.00m, PaymentDescription, PaymentMemo),
      new PostingCase(TenantCode, new DateOnly(2026, 2, 1), 150.00m, FebruaryRentText),
      new PostingCase(TenantCode, new DateOnly(2026, 2, 10), -50.00m, PaymentDescription),
      new PostingCase(OtherTenantCode, new DateOnly(2026, 1, 1), 999.00m, JanuaryRentText),
      new PostingCase(OverpaidTenantCode, new DateOnly(2026, 1, 1), 92.70m, JanuaryRentText),
      new PostingCase(OverpaidTenantCode, new DateOnly(2026, 1, 5), -92.71m, PaymentDescription),
      new PostingCase(AdvanceTenantCode, new DateOnly(2026, 1, 23), 100.00m, AdvanceRentText1, Entered: new DateTime(2026, 1, 20)),//future-dated charge entered in advance
      new PostingCase(AdvanceTenantCode, new DateOnly(2026, 2, 5), -100.00m, PaymentDescription, Entered: new DateTime(2026, 2, 6)),//payment entered the day after it was received
      new PostingCase(AdvanceTenantCode, new DateOnly(2026, 2, 23), 100.00m, AdvanceRentText2, Entered: new DateTime(2026, 2, 20)),
      new PostingCase(LateNightTenantCode, new DateOnly(2026, 7, 10), 100.00m, JulyRentText, Entered: new DateTime(2026, 7, 9, 23, 30, 0)),//23:30 UTC in July is 00:30 BST on the 10th
      new PostingCase(LateNightTenantCode, new DateOnly(2026, 12, 10), -50.00m, PaymentDescription, Entered: new DateTime(2026, 12, 9, 23, 30, 0)),//23:30 UTC in December is 23:30 GMT on the 9th
   ];

   private Book book = null!;
   private InvoiceStatementBuilder builder = null!;

   private static Book CreateBook(PostingCase[] postings) => new(
    [.. TenantCodes.Select(code => CreateAccount(code, "ASSET")), CreateAccount(IncomeAccountId, "INCOME")],
    [.. postings.Select(CreatePosting)]);

   [TestInitialize]
   public void SetUp() {
      book = CreateBook(Postings);
      builder = new InvoiceStatementBuilder(book);
   }
   public sealed record BalanceCase(string TenantCode, DateOnly Date, decimal ExpectedBalance);

   private static IEnumerable<BalanceCase> BalanceTestCases => [
      new BalanceCase(EmptyTenantCode, new DateOnly(2026, 2, 1), 0.00m),//account without postings
      new BalanceCase(TenantCode, new DateOnly(2025, 12, 31), 0.00m),//before the first posting
      new BalanceCase(TenantCode, new DateOnly(2026, 1, 14), 100.00m),//day before the payment
      new BalanceCase(TenantCode, new DateOnly(2026, 1, 15), 40.00m),//posting on the date is included
      new BalanceCase(TenantCode, new DateOnly(2026, 1, 31), 40.00m),
      new BalanceCase(TenantCode, new DateOnly(2026, 2, 1), 190.00m),//posting on the date is included
      new BalanceCase(TenantCode, new DateOnly(2026, 2, 9), 190.00m),//day before the payment
      new BalanceCase(TenantCode, new DateOnly(2026, 2, 10), 140.00m),
      new BalanceCase(OverpaidTenantCode, new DateOnly(2026, 2, 1), -0.01m),//overpayment gives a negative balance
      new BalanceCase(OtherTenantCode, new DateOnly(2026, 2, 1), 999.00m),//other tenants do not leak into TenantCode's totals above
   ];

   private static string AccountId(string code) => $"account-{code}";

   private static Account CreateAccount(string code, string type) =>
      new(AccountId(code), code, code, type, null, string.Empty, string.Empty, string.Empty, CurrencyId, 100);

   private static Transaction CreatePosting(PostingCase posting) =>
      new(Guid.NewGuid().ToString("N"), posting.Date, EnteredAt(posting), posting.Description, CurrencyId, string.Empty, string.Empty, [
         new Split(Guid.NewGuid().ToString("N"), AccountId(posting.AccountCode), posting.Amount, posting.Amount, posting.Memo, string.Empty),
         new Split(Guid.NewGuid().ToString("N"), IncomeAccountId, -posting.Amount, -posting.Amount, string.Empty, string.Empty)
      ]);

   [TestMethod]
   [DynamicData(nameof(BalanceTestCases))]
   public void BalanceAt_SumsAccountPostingsUpToAndIncludingDate(BalanceCase expected) {
      Assert.AreEqual(expected.ExpectedBalance, builder.BalanceAt(expected.TenantCode, expected.Date));
   }

   [TestMethod]
   [DynamicData(nameof(BalanceTestCases))]
   public void Build_PreviousBalance_IsBalanceAtDayBeforeStart(BalanceCase expected) {
      DateOnly from = expected.Date.AddDays(1);
      InvoiceStatement statement = builder.Build(expected.TenantCode, from, from.AddMonths(1).AddDays(-1));
      Assert.AreEqual(expected.ExpectedBalance, statement.PreviousBalance);
   }

   public sealed record LineItemCase(string TenantCode, DateOnly From, DateOnly To, InvoiceLineItem[] Expected);

   private static IEnumerable<LineItemCase> LineItemCases => [
      new LineItemCase(TenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 100.00m), new InvoiceLineItem(new DateOnly(2026, 1, 15), PaymentMemo, -60.00m)]),//tenant-side memo replaces the description
      new LineItemCase(TenantCode, new DateOnly(2026, 1, 2), new DateOnly(2026, 1, 14), []),//no postings in the period
      new LineItemCase(TenantCode, new DateOnly(2026, 1, 15), new DateOnly(2026, 2, 1), [new InvoiceLineItem(new DateOnly(2026, 1, 15), PaymentMemo, -60.00m), new InvoiceLineItem(new DateOnly(2026, 2, 1), FebruaryRentText, 150.00m)]),//both boundary dates are included
      new LineItemCase(TenantCode, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), [new InvoiceLineItem(new DateOnly(2026, 2, 1), FebruaryRentText, 150.00m), new InvoiceLineItem(new DateOnly(2026, 2, 10), PaymentDescription, -50.00m)]),//no memo falls back to the description
      new LineItemCase(OtherTenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 999.00m)]),//only the tenant's own postings
      new LineItemCase(EmptyTenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), []),
   ];

   [TestMethod]
   [DynamicData(nameof(LineItemCases))]
   public void Build_LineItems_AreTenantPostingsWithinPeriod(LineItemCase expected) {
      InvoiceStatement statement = builder.Build(expected.TenantCode, expected.From, expected.To);
      Assert.AreSequenceEqual(expected.Expected, statement.LineItems.ToList());
   }

   public sealed record SummaryCase(string TenantCode, DateOnly From, DateOnly To, decimal ExpectedPaymentsReceived, decimal ExpectedCurrentCharges);
   private static IEnumerable<SummaryCase> SummaryCases => [
      new SummaryCase(TenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 60.00m, 100.00m),
      new SummaryCase(TenantCode, new DateOnly(2026, 1, 2), new DateOnly(2026, 1, 14), 0.00m, 0.00m),//no postings in the period, balance carried over
      new SummaryCase(TenantCode, new DateOnly(2026, 1, 15), new DateOnly(2026, 2, 1), 60.00m, 150.00m),//both boundary dates are included
      new SummaryCase(TenantCode, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), 50.00m, 150.00m),
      new SummaryCase(OtherTenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 0.00m, 999.00m),
      new SummaryCase(OverpaidTenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 92.71m, 92.70m),//credit will result in 0 payment due - checked by test logic
      new SummaryCase(EmptyTenantCode, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 0.00m, 0.00m),
   ];

   [TestMethod]
   [DynamicData(nameof(SummaryCases))]
   public void Build_Summary_TotalsPaymentsChargesAndPaymentDue(SummaryCase expected) {
      InvoiceStatement statement = builder.Build(expected.TenantCode, expected.From, expected.To);
      Assert.AreEqual(expected.ExpectedPaymentsReceived, statement.PaymentsReceived);
      Assert.AreEqual(expected.ExpectedCurrentCharges, statement.CurrentCharges);
      Assert.AreEqual(Math.Max(0, builder.BalanceAt(expected.TenantCode, expected.To)), statement.PaymentDue);
   }

   public sealed record InvoiceNumberCase(string AccountCode, DateOnly InvoiceDate, string Expected);

   private static IEnumerable<InvoiceNumberCase> InvoiceNumberCases => [
      new InvoiceNumberCase("003ELD", new DateOnly(2016, 4, 19), "04-2016-003ELD"),//the sample invoice
      new InvoiceNumberCase("001JDOE", new DateOnly(2026, 1, 5), "01-2026-001JDOE"),//single-digit month is zero-padded
      new InvoiceNumberCase("002BCOO", new DateOnly(2026, 12, 31), "12-2026-002BCOO"),
      new InvoiceNumberCase("002BCOO", new DateOnly(2026, 12, 1), "12-2026-002BCOO"),//the day of the month does not matter
   ];

   [TestMethod]
   [DynamicData(nameof(InvoiceNumberCases))]
   public void GenerateInvoiceNumber_FormatsMonthYearAndAccountCode(InvoiceNumberCase expected) {
      Assert.AreEqual(expected.Expected, InvoiceStatementBuilder.GenerateInvoiceNumber(expected.AccountCode, expected.InvoiceDate));
   }

   public sealed record OpenPeriodCase(string TenantCode, DateOnly? From, DateOnly? To, InvoiceLineItem[] ExpectedItems, 
      decimal ExpectedPreviousBalance, decimal ExpectedPaymentDue);

   private static IEnumerable<OpenPeriodCase> OpenPeriodCases => [
      new OpenPeriodCase(TenantCode, null, new DateOnly(2026, 1, 31), [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 100.00m), new InvoiceLineItem(new DateOnly(2026, 1, 15), PaymentMemo, -60.00m)], 0.00m, 40.00m),//no start date, the statement begins at the first posting
      new OpenPeriodCase(TenantCode, null, null, [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 100.00m), new InvoiceLineItem(new DateOnly(2026, 1, 15), PaymentMemo, -60.00m), new InvoiceLineItem(new DateOnly(2026, 2, 1), FebruaryRentText, 150.00m), new InvoiceLineItem(new DateOnly(2026, 2, 10), PaymentDescription, -50.00m)], 0.00m, 140.00m),//no dates at all, the whole history
      new OpenPeriodCase(TenantCode, new DateOnly(2026, 2, 1), null, [new InvoiceLineItem(new DateOnly(2026, 2, 1), FebruaryRentText, 150.00m), new InvoiceLineItem(new DateOnly(2026, 2, 10), PaymentDescription, -50.00m)], 40.00m, 140.00m),//no end date, everything from the start date onwards
      new OpenPeriodCase(TenantCode, null, new DateOnly(2025, 12, 31), [], 0.00m, 0.00m),//end date before the first posting
      new OpenPeriodCase(OverpaidTenantCode, null, null, [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 92.70m), new InvoiceLineItem(new DateOnly(2026, 1, 5), PaymentDescription, -92.71m)], 0.00m, 0.00m),//credit balance gives no payment due
      new OpenPeriodCase(OtherTenantCode, null, null, [new InvoiceLineItem(new DateOnly(2026, 1, 1), JanuaryRentText, 999.00m)], 0.00m, 999.00m),
      new OpenPeriodCase(EmptyTenantCode, null, null, [], 0.00m, 0.00m),
   ];

   [TestMethod]
   [DynamicData(nameof(OpenPeriodCases))]
   public void Build_MissingDate_LeavesThatSideOfThePeriodOpen(OpenPeriodCase expected) {
      InvoiceStatement statement = builder.Build(expected.TenantCode, expected.From, expected.To);
      Assert.AreSequenceEqual(expected.ExpectedItems, statement.LineItems.ToList());
      Assert.AreEqual(expected.ExpectedPreviousBalance, statement.PreviousBalance);
      Assert.AreEqual(expected.ExpectedPaymentDue, statement.PaymentDue);
   }

   public sealed record EnteredDateCase(DateOnly? From, DateOnly? To, InvoiceLineItem[] ExpectedItems, decimal ExpectedPreviousBalance);

   public sealed record ChainCase(string TenantCode, DateOnly? From, DateOnly SplitDate, DateOnly To);

   private static IEnumerable<EnteredDateCase> EnteredDateCases => [
      new EnteredDateCase(null, new DateOnly(2026, 1, 21), [new InvoiceLineItem(new DateOnly(2026, 1, 23), AdvanceRentText1, 100.00m)], 0.00m),//the charge dated after the invoice date is already entered
      new EnteredDateCase(null, new DateOnly(2026, 1, 19), [], 0.00m),//not entered yet
      new EnteredDateCase(null, new DateOnly(2026, 1, 20), [new InvoiceLineItem(new DateOnly(2026, 1, 23), AdvanceRentText1, 100.00m)], 0.00m),//entered on the end date is included
      new EnteredDateCase(new DateOnly(2026, 1, 22), new DateOnly(2026, 2, 5), [], 100.00m),//the payment is posted in the period but entered after it
      new EnteredDateCase(new DateOnly(2026, 2, 6), new DateOnly(2026, 2, 21), [new InvoiceLineItem(new DateOnly(2026, 2, 5), PaymentDescription, -100.00m), new InvoiceLineItem(new DateOnly(2026, 2, 23), AdvanceRentText2, 100.00m)], 100.00m),//the late-entered payment is picked up by the next invoice
      new EnteredDateCase(new DateOnly(2026, 1, 22), new DateOnly(2026, 2, 21), [new InvoiceLineItem(new DateOnly(2026, 2, 5), PaymentDescription, -100.00m), new InvoiceLineItem(new DateOnly(2026, 2, 23), AdvanceRentText2, 100.00m)], 100.00m),
   ];

   private static IEnumerable<ChainCase> ChainCases => [
      new ChainCase(AdvanceTenantCode, null, new DateOnly(2026, 1, 21), new DateOnly(2026, 2, 21)),
      new ChainCase(AdvanceTenantCode, null, new DateOnly(2026, 2, 5), new DateOnly(2026, 2, 21)),//split just before the late-entered payment
      new ChainCase(TenantCode, null, new DateOnly(2026, 1, 31), new DateOnly(2026, 2, 28)),
   ];

   [TestMethod]
   [DynamicData(nameof(EnteredDateCases))]
   public void Build_SelectsPostingsByDateEnteredNotDatePosted(EnteredDateCase expected) {
      InvoiceStatement statement = builder.Build(AdvanceTenantCode, expected.From, expected.To);
      Assert.AreSequenceEqual(expected.ExpectedItems, statement.LineItems.ToList());
      Assert.AreEqual(expected.ExpectedPreviousBalance, statement.PreviousBalance);
   }

   [TestMethod]
   [DynamicData(nameof(ChainCases))]
   public void Build_ConsecutivePeriods_LeaveNoGapsAndNoOverlap(ChainCase expected) {
      InvoiceStatement whole = builder.Build(expected.TenantCode, expected.From, expected.To);
      InvoiceStatement first = builder.Build(expected.TenantCode, expected.From, expected.SplitDate);
      InvoiceStatement second = builder.Build(expected.TenantCode, expected.SplitDate.AddDays(1), expected.To);
      Assert.AreSequenceEqual(whole.LineItems.ToList(), first.LineItems.Concat(second.LineItems).ToList(), Microsoft.VisualStudio.TestTools.UnitTesting.SequenceOrder.InAnyOrder);
      Assert.AreEqual(first.PreviousBalance - first.PaymentsReceived + first.CurrentCharges, second.PreviousBalance);
   }
}