namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Account(
   string Id, string Name, string Code, string Type, string? ParentId, string Description, string Notes, string CommoditySpace, string CommodityId,
   int? CommoditySmallestUnit);