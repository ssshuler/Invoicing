namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Account(string Id, string Name, string Code, string Type, string? ParentId);