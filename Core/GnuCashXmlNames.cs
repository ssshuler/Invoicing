using System.Xml.Linq;

namespace giraffesdoexist.tevton.Invoicing.Core;

internal static class GnuCashXmlNames {
   private static readonly XNamespace GncNamespace = "http://www.gnucash.org/XML/gnc";
   private static readonly XNamespace ActNamespace = "http://www.gnucash.org/XML/act";
   public static readonly XName Book = GncNamespace + "book";
   public static readonly XName Account = GncNamespace + "account";
   public static readonly XName AccountName = ActNamespace + "name";
   public static readonly XName AccountId = ActNamespace + "id";
   public static readonly XName AccountType = ActNamespace + "type";
   public static readonly XName AccountCode = ActNamespace + "code";
   public static readonly XName AccountParent = ActNamespace + "parent";
}