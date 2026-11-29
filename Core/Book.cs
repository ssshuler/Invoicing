namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Book(IReadOnlyList<Account> Accounts, IReadOnlyList<Transaction> Transactions);