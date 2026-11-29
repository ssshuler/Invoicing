using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class GnuCashXmlBookReader(string filePath) {
   private const string MissingElementFormat = "Required element {0} is missing.";
   private const string DateFormat = "yyyy-MM-dd";
   private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
   private const string OffsetFormat = "hhmm";
   private const string NotesSlotKey = "notes";
   private const int DateLength = 10;
   private const int DateTimeLength = 19;
   private const int OffsetLength = 5;
   private const char NegativeSign = '-';
   private const char RationalSeparator = '/';
   private readonly string _filePath = filePath;

   private static XElement Child(XElement parent, XName name) {
      return parent.Element(name) ?? throw new InvalidDataException(string.Format(MissingElementFormat, name));
   }

   private static string RequiredValue(XElement parent, XName name) => Child(parent, name).Value;

   private static string OptionalText(XElement? parent, XName name) => (string?)parent?.Element(name) ?? string.Empty;

   // notes are stored as a slot with the key "notes" under the owner's slots element
   private static string Notes(XElement owner, XName slotsName) {
      return owner.Element(slotsName)?.Elements(GnuCashXmlNames.Slot)
         .Where(s => (string?)s.Element(GnuCashXmlNames.SlotKey) == NotesSlotKey)
         .Select(s => (string?)s.Element(GnuCashXmlNames.SlotValue))
         .FirstOrDefault() ?? string.Empty;
   }

   // GnuCash stores amounts as rationals such as 9271/100
   private static decimal ParseRational(string text) {
      string[] parts = text.Split(RationalSeparator);
      return decimal.Parse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) / 
         decimal.Parse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
   }

   // time and offset are dropped on purpose so that the posted date never shifts with the timezone
   private static DateOnly ParseDatePosted(string text) => DateOnly.ParseExact(text[..DateLength], DateFormat, CultureInfo.InvariantCulture);

   // GnuCash writes the offset as +0000 (no colon), which the zzz format specifier does not parse reliably
   private static DateTimeOffset ParseDateEntered(string text) {
      DateTime local = DateTime.ParseExact(text[..DateTimeLength], DateTimeFormat, CultureInfo.InvariantCulture);
      TimeSpan offset = TimeSpan.ParseExact(text[^(OffsetLength - 1)..], OffsetFormat, CultureInfo.InvariantCulture);
      return new DateTimeOffset(local, text[^OffsetLength] == NegativeSign ? -offset : offset);
   }

   private static Account ReadAccount(XElement element) {
      XElement? commodity = element.Element(GnuCashXmlNames.AccountCommodity);
      return new Account(
          RequiredValue(element, GnuCashXmlNames.AccountId),
          RequiredValue(element, GnuCashXmlNames.AccountName),
          OptionalText(element, GnuCashXmlNames.AccountCode),
          RequiredValue(element, GnuCashXmlNames.AccountType),
          (string?)element.Element(GnuCashXmlNames.AccountParent),
          OptionalText(element, GnuCashXmlNames.AccountDescription),
          Notes(element, GnuCashXmlNames.AccountSlots),
          OptionalText(commodity, GnuCashXmlNames.CommoditySpace),
          OptionalText(commodity, GnuCashXmlNames.CommodityId),
          (int?)element.Element(GnuCashXmlNames.AccountCommoditySmallestUnit));
   }

   private static Split ReadSplit(XElement element) => new(
       RequiredValue(element, GnuCashXmlNames.SplitId),
       RequiredValue(element, GnuCashXmlNames.SplitAccount),
       ParseRational(RequiredValue(element, GnuCashXmlNames.SplitValue)),
       ParseRational(RequiredValue(element, GnuCashXmlNames.SplitQuantity)),
       OptionalText(element, GnuCashXmlNames.SplitMemo),
       OptionalText(element, GnuCashXmlNames.SplitAction),
       OptionalText(element, GnuCashXmlNames.SplitReconciledState));

   private static Transaction ReadTransaction(XElement element) => new(
       RequiredValue(element, GnuCashXmlNames.TransactionId),
       ParseDatePosted(RequiredValue(Child(element, GnuCashXmlNames.TransactionDatePosted), GnuCashXmlNames.TimestampDate)),
       ParseDateEntered(RequiredValue(Child(element, GnuCashXmlNames.TransactionDateEntered), GnuCashXmlNames.TimestampDate)),
       OptionalText(element, GnuCashXmlNames.TransactionDescription),
       OptionalText(element.Element(GnuCashXmlNames.TransactionCurrency), GnuCashXmlNames.CommodityId),
       OptionalText(element, GnuCashXmlNames.TransactionNumber),
       Notes(element, GnuCashXmlNames.TransactionSlots),
       [.. Child(element, GnuCashXmlNames.TransactionSplits).Elements(GnuCashXmlNames.TransactionSplit).Select(ReadSplit)]);

   public Book Read() {
      using FileStream file = new(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
      using GZipStream gzip = new(file, CompressionMode.Decompress);
      XElement book = XDocument.Load(gzip).Root?.Element(GnuCashXmlNames.Book) ??
         throw new InvalidDataException(string.Format(MissingElementFormat, GnuCashXmlNames.Book));
      return new Book([.. book.Elements(GnuCashXmlNames.Account).Select(ReadAccount)], [.. book.Elements(GnuCashXmlNames.Transaction).Select(ReadTransaction)]);
   }
}