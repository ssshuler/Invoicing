using System.IO.Compression;
using System.Xml.Linq;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class GnuCashXmlBookReader {
   private const string MissingElementFormat = "Required element {0} is missing.";
   private readonly string _filePath;

   public GnuCashXmlBookReader(string filePath) => _filePath = filePath;

   private static string RequiredValue(XElement parent, XName name) {
      return (string?)parent.Element(name) ?? throw new InvalidDataException(string.Format(MissingElementFormat, name));
   }

   private static Account ReadAccount(XElement element) => new(
       RequiredValue(element, GnuCashXmlNames.AccountId),
       RequiredValue(element, GnuCashXmlNames.AccountName),
       (string?)element.Element(GnuCashXmlNames.AccountCode) ?? string.Empty,
       RequiredValue(element, GnuCashXmlNames.AccountType),
       (string?)element.Element(GnuCashXmlNames.AccountParent));

   public Book Read() {
      using FileStream file = new(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
      using GZipStream gzip = new(file, CompressionMode.Decompress);
      XElement book = XDocument.Load(gzip).Root?.Element(GnuCashXmlNames.Book) ?? throw new InvalidDataException(string.Format(MissingElementFormat, GnuCashXmlNames.Book));
      return new Book(book.Elements(GnuCashXmlNames.Account).Select(ReadAccount).ToList());
   }
}