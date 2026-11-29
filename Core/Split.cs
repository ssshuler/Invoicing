namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Split(string Id, string AccountId, decimal Value, decimal Quantity, string Memo, string Action, string ReconciledState = "n");