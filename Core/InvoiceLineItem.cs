namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record InvoiceLineItem(DateOnly Date, string Text, decimal Amount);