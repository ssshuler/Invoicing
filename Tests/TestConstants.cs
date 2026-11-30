namespace giraffesdoexist.tevton.Invoicing.Tests;

public static class TestConstants {
   public const string FixturesDir = "fixtures";
   public const string GnuCashFileExtension = ".gnucash";
   public const string BookName = "testbook";
   public const string BookFileName = BookName + "." + GnuCashFileExtension;
   public const string SettingsFileName = "settings.json";
   public const string InvoiceTemplateFileName = "invoice-template.html";
   public const string InvoicesDirectoryPath = "logs/invoices";

   public const string AccountId = "a1b2c3d4e5f60718293a4b5c6d7e8f90";
   public const string AccountParentId = "0f9e8d7c6b5a49382716f5e4d3c2b1a0";
   public const string AccountName = "Eldred 3";
   public const string AccountCode = "003ELD";
   public const string TenantAccountType = "ASSET";
   public const string TenantsParentAccountId = "31ffde02aaf243f2a179febf98ce6842";
   public const string BillCooperAccountId = "1a125f841e174e12a7b7126ae9581a44";
   public const string BillCooperAccountName = "Bill Cooper";
   public const string BillCooperAccountCode = "002BCOO";
   public static readonly string BillCooperBillingAddress = string.Join(Environment.NewLine, "2 Sample Street", "Barking", "IG11 1AA");
   public static readonly string BillCooperPropertyAddress = "Garage 2 adjacent to Buckingham Palace SW1A 1AA";
   public const string BillCooperEmail = "bill.cooper@giraffesdoexist.com";
   public const string JohnDoeAccountId = "7fbc6cb242114945bf9fe0c2cf2139bc";
   public const string JohnDoeAccountName = "John Doe";
   public const string JohnDoeAccountCode = "001JDOE";
   public static readonly string JohnDoeBillingAddress = string.Join(Environment.NewLine, "1 Example Road", "London", "E1 1AA");
   public static readonly string JohnDoePropertyAddress = "Garage 1 adjacent to 10 Downing Street SW1A 2AA";
   public const string JohnDoeEmail = "john.doe@giraffesdoexist.com";
   public const string SingleAccountBookXmlFixtureName = "SingleAccountBook.xml";
   public const string LondonTimeZoneId = "Europe/London";
   public static readonly DateOnly Today = new(2026, 11, 30);
   public const string SingleAccountBookXml = $$"""
        <?xml version="1.0" encoding="utf-8" ?>
        <gnc-v2 xmlns:gnc="http://www.gnucash.org/XML/gnc" xmlns:act="http://www.gnucash.org/XML/act" xmlns:cd="http://www.gnucash.org/XML/cd">
        <gnc:count-data cd:type="book">1</gnc:count-data>
        <gnc:book version="2.0.0">
        <gnc:account version="2.0.0">
        <act:name>{{AccountName}}</act:name>
        <act:id type="guid">{{AccountId}}</act:id>
        <act:type>{{TenantAccountType}}</act:type>
        <act:code>{{AccountCode}}</act:code>
        <act:parent type="guid">{{AccountParentId}}</act:parent>
        </gnc:account>
        </gnc:book>
        </gnc-v2>
        """;
}