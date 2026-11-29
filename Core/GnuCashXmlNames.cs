using System.Xml.Linq;

namespace giraffesdoexist.tevton.Invoicing.Core;

internal static class GnuCashXmlNames {
   private static readonly XNamespace GncNamespace = "http://www.gnucash.org/XML/gnc";
   private static readonly XNamespace ActNamespace = "http://www.gnucash.org/XML/act";
   private static readonly XNamespace CmdtyNamespace = "http://www.gnucash.org/XML/cmdty";
   private static readonly XNamespace TrnNamespace = "http://www.gnucash.org/XML/trn";
   private static readonly XNamespace SplitNamespace = "http://www.gnucash.org/XML/split";
   private static readonly XNamespace TsNamespace = "http://www.gnucash.org/XML/ts";
   private static readonly XNamespace SlotNamespace = "http://www.gnucash.org/XML/slot";
   public static readonly XName Book = GncNamespace + "book";
   public static readonly XName Account = GncNamespace + "account";
   public static readonly XName Transaction = GncNamespace + "transaction";
   public static readonly XName AccountName = ActNamespace + "name";
   public static readonly XName AccountId = ActNamespace + "id";
   public static readonly XName AccountType = ActNamespace + "type";
   public static readonly XName AccountCode = ActNamespace + "code";
   public static readonly XName AccountParent = ActNamespace + "parent";
   public static readonly XName AccountDescription = ActNamespace + "description";
   public static readonly XName AccountCommodity = ActNamespace + "commodity";
   public static readonly XName AccountCommoditySmallestUnit = ActNamespace + "commodity-scu";
   public static readonly XName AccountSlots = ActNamespace + "slots";
   public static readonly XName CommoditySpace = CmdtyNamespace + "space";
   public static readonly XName CommodityId = CmdtyNamespace + "id";
   public static readonly XName TransactionId = TrnNamespace + "id";
   public static readonly XName TransactionCurrency = TrnNamespace + "currency";
   public static readonly XName TransactionDatePosted = TrnNamespace + "date-posted";
   public static readonly XName TransactionDateEntered = TrnNamespace + "date-entered";
   public static readonly XName TransactionNumber = TrnNamespace + "num";
   public static readonly XName TransactionDescription = TrnNamespace + "description";
   public static readonly XName TransactionSlots = TrnNamespace + "slots";
   public static readonly XName TransactionSplits = TrnNamespace + "splits";
   public static readonly XName TransactionSplit = TrnNamespace + "split";
   public static readonly XName SplitId = SplitNamespace + "id";
   public static readonly XName SplitMemo = SplitNamespace + "memo";
   public static readonly XName SplitAction = SplitNamespace + "action";
   public static readonly XName SplitReconciledState = SplitNamespace + "reconciled-state";
   public static readonly XName SplitValue = SplitNamespace + "value";
   public static readonly XName SplitQuantity = SplitNamespace + "quantity";
   public static readonly XName SplitAccount = SplitNamespace + "account";
   public static readonly XName TimestampDate = TsNamespace + "date";
   public static readonly XName Slot = "slot";
   public static readonly XName SlotKey = SlotNamespace + "key";
   public static readonly XName SlotValue = SlotNamespace + "value";
}