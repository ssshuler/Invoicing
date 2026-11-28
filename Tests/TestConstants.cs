namespace giraffesdoexist.tevton.Invoicing.Tests;

public static class TestConstants {
   public const string FixturesDir = "fixtures";
   public const string GnuCashFileExtension = ".gnucash";
   public const string TestBookName = "testbook";
   public const string AccountId = "a1b2c3d4e5f60718293a4b5c6d7e8f90";
   public const string AccountParentId = "0f9e8d7c6b5a49382716f5e4d3c2b1a0";
   public const string AccountName = "Eldred 3";
   public const string AccountCode = "003ELD";
   public const string AccountType = "RECEIVABLE";
   public const string SingleAccountBookXmlFixtureName = "SingleAccountBook.xml";
   public const string SingleAccountBookXml = $$"""
        <?xml version="1.0" encoding="utf-8" ?>
        <gnc-v2 xmlns:gnc="http://www.gnucash.org/XML/gnc" xmlns:act="http://www.gnucash.org/XML/act" xmlns:cd="http://www.gnucash.org/XML/cd">
        <gnc:count-data cd:type="book">1</gnc:count-data>
        <gnc:book version="2.0.0">
        <gnc:account version="2.0.0">
        <act:name>{{AccountName}}</act:name>
        <act:id type="guid">{{AccountId}}</act:id>
        <act:type>{{AccountType}}</act:type>
        <act:code>{{AccountCode}}</act:code>
        <act:parent type="guid">{{AccountParentId}}</act:parent>
        </gnc:account>
        </gnc:book>
        </gnc-v2>
        """;
}