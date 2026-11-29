namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Transaction(
   string Id, DateOnly DatePosted, DateTimeOffset DateEntered, string Description, string CurrencyId, string Number, string Notes, IReadOnlyList<Split> Splits
);