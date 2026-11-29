using System.Xml.Linq;
using System.Xml.XPath;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class HtmlInvoiceRendererTests: BaseTests {
   private const string TemplateFixtureName = "invoice-template.html";
   private const string XPathPrefix = "/";
   private const string IdXPathFormat = "//*[@id='{0}']";
   private const string LineBreakElementName = "br";
   // element text with <br/> turned back into line breaks, so expectations are plain text and not markup
   private static string TextOf(XElement element) {
      XElement copy = new(element);
      foreach(XElement lineBreak in copy.Descendants(LineBreakElementName).ToList())
         lineBreak.ReplaceWith(new XText(Environment.NewLine));
      return copy.Value;
   }

   private static List<string> TextsOf(XDocument document, string idOrXpath) =>
      [.. document.XPathSelectElements(idOrXpath.StartsWith(XPathPrefix) ? idOrXpath : string.Format(IdXPathFormat, idOrXpath)).Select(TextOf)];

   public sealed record ExpectedFragment(string IdOrXpath, string Contents, bool ExpectedToExist = true);

   public sealed record RenderCase(InvoiceStatement Statement, TenantDetails Tenant, string InvoiceNumber, DateOnly InvoiceDate, ExpectedFragment[] ExpectedFragments);

   private static readonly TenantDetails olaDetails = new("Ola Okulola", string.Join(Environment.NewLine, "1025 Strawberry Fields", "Bobeg, BO00 7YU"),
      "Garage 3 adjacent to Disneyland", "ola@giraffesdoexist.com");
   private static readonly TenantDetails johnDetails = new("John Doe", "1 Example Road", "Garage 1", "john.doe@example.com");
   private static readonly TenantDetails anbDetails = new("A & B <Ltd>", "1 Example Road", "Garage 1", "ab@example.com");

   private static IEnumerable<RenderCase> RenderCases => [
      new RenderCase(//the sample invoice
         new InvoiceStatement(92.70m, [
            new InvoiceLineItem(new DateOnly(2016, 3, 21), "Rent for period 21/04/2016 - 20/05/2016", 92.71m),
            new InvoiceLineItem(new DateOnly(2016, 3, 23), "Payment received", -92.71m)
         ]), olaDetails, "04-2016-003ELD", new DateOnly(2016, 4, 19), [
            new ExpectedFragment("invoice-number", "04-2016-003ELD"),
            new ("invoice-date", "19 April 2016"),
            new ("tenant-name", olaDetails.Name),
            new ("billing-address", olaDetails.BillingAddress),
            new ("property-address", olaDetails.PropertyAddress),
            new ("previous-balance", "£92.70"),
            //new ("payments-received", "£92.71"),
            //new ("current-charges", "£92.71"),
            new ("payment-due", "£92.70"),
            new ("payment-due-message", "Please pay £92.70 now."),
            new ("payment-due", "£92.70"),
            new ("//tr[@class=\"line-item\"]//td[@class=\"text\"]", "Rent for period 21/04/2016 - 20/05/2016"),
            new ("//tr[@class=\"line-item\"][td[@class=\"date\"]=\"21 Mar 2016\"]/td[@class=\"amount\"]", "£92.71"),
            new ("//tr[@class=\"line-item\"]//td[@class=\"date\"]", "23 Mar 2016"),
            new ("//tr[@class=\"line-item\"][td[@class=\"date\"]=\"23 Mar 2016\"]/td[@class=\"text\"]", "Payment received"),
            new ("//tr[@class=\"line-item\"][td[@class=\"date\"]=\"23 Mar 2016\"]/td[@class=\"amount\"]", "-£92.71"),
         ]),
      new RenderCase(//credit balance, no line items
         new InvoiceStatement(-0.01m, []), johnDetails, "01-2026-001JDOE", new DateOnly(2026, 1, 5), [
               new ("previous-balance", "-£0.01"), new ("payment-due", "£0.00"), new ("payment-due-message", "No payment due"), new("line-items", "", false)
            ]),
      new RenderCase(//values are HTML-encoded
            new InvoiceStatement(0.00m, [new InvoiceLineItem(new DateOnly(2026, 2, 1), "Rent & fees <Feb>", 100.00m)]), anbDetails, "02-2026-001JDOE", 
            new DateOnly(2026, 2, 1), [new ("tenant-name", anbDetails.Name), new ("//td[@class=\"text\"]", "Rent & fees <Feb>")]),
   ];

   [TestMethod]
   [DynamicData(nameof(RenderCases))]
   public void Render_FillsTemplateWithStatementAndTenantDetails(RenderCase expected) {
      HtmlInvoiceRenderer renderer = new(TestsHelper.GetFixturePath(TemplateFixtureName)!);
      string html = renderer.Render(expected.Statement, expected.Tenant, expected.InvoiceNumber, expected.InvoiceDate);
      Logger.Save(html, "rendered-invoice.html");
      XDocument document = XDocument.Parse(html);
      foreach(ExpectedFragment fragment in expected.ExpectedFragments) {
         List<string> actual = TextsOf(document, fragment.IdOrXpath);
         if(fragment.ExpectedToExist)
            Assert.Contains(fragment.Contents, actual, $"No element matching '{fragment.IdOrXpath}' has the expected contents. Found: [{string.Join(" | ", actual)}]");
         else
            Assert.DoesNotContain(fragment.Contents, actual, $"Element matching '{fragment.IdOrXpath}' is not expected to exist");
      }
   }

   private const string minimalHtml = "<html><body><p>Test invoice</p></body></html>";
   private const string saveAsPdfFileName = "save-as-pdf.pdf";
   private const int trailerSearchLength = 1024;
   private static readonly byte[] pdfHeader = "%PDF-"u8.ToArray();
   private static readonly byte[] pdfTrailer = "%%EOF"u8.ToArray();
   [TestMethod]
   public void SaveAsPdf_WritesFileWithPdfHeaderAndTrailer() {
      string pdfPath = Path.Combine(GetRunDirectory(), saveAsPdfFileName);
      HtmlInvoiceRenderer.SaveAsPdf(minimalHtml, pdfPath);
      Assert.IsTrue(File.Exists(pdfPath), "PDF file was not created.");
      byte[] pdf = File.ReadAllBytes(pdfPath);
      Assert.IsTrue(pdf.AsSpan().StartsWith(pdfHeader), "File does not start with the PDF header.");
      Assert.AreNotEqual(-1, pdf.AsSpan(Math.Max(0, pdf.Length - trailerSearchLength)).IndexOf(pdfTrailer), "File does not end with the PDF end-of-file marker.");
   }
}