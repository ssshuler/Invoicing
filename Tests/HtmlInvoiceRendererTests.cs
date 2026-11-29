using giraffesdoexist.tevton.Invoicing.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class HtmlInvoiceRendererTests {
   private const string TemplateFixtureName = "invoice-template.html";

   public sealed record RenderCase(InvoiceStatement Statement, TenantDetails Tenant, string InvoiceNumber, DateOnly InvoiceDate, string[] ExpectedFragments);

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
            """<span id="invoice-number">04-2016-003ELD</span>""",
            """<span id="invoice-date">19 April 2016</span>""",
            $$"""<div id="tenant-name">{{olaDetails.Name}}</div>""",
            $$"""<div id="billing-address">{{olaDetails.BillingAddress.Replace(Environment.NewLine, "<br/>")}}</div>""",
            $$"""<div id="property-address">{{olaDetails.PropertyAddress}}</div>""",
            """<span id="previous-balance">£92.70</span>""",
            """<span id="payments-received">£92.71</span>""",
            """<span id="current-charges">£92.71</span>""",
            """<span id="payment-due">£92.70</span>""",
            """<div id="payment-due-message">Please pay £92.70 now.</div>""",
            """<tr><td class="date">21 Mar 2016</td><td class="text">Rent for period 21/04/2016 - 20/05/2016</td><td class="amount">£92.71</td></tr>""",
            """<tr><td class="date">23 Mar 2016</td><td class="text">Payment received</td><td class="amount">-£92.71</td></tr>""",
         ]),
        new RenderCase(//credit balance, no line items
            new InvoiceStatement(-0.01m, []),
            johnDetails,
            "01-2026-001JDOE", new DateOnly(2026, 1, 5),
            [
                """<span id="previous-balance">-£0.01</span>""",
                """<span id="payment-due">£0.00</span>""",
                """<div id="payment-due-message">No payment due</div>""",
                """<table id="line-items"></table>""",
            ]),
        new RenderCase(//values are HTML-encoded
            new InvoiceStatement(0.00m, [new InvoiceLineItem(new DateOnly(2026, 2, 1), "Rent & fees <Feb>", 100.00m)]),
            anbDetails,
            "02-2026-001JDOE", new DateOnly(2026, 2, 1),
            [
                """<div id="tenant-name">A &amp; B &lt;Ltd&gt;</div>""",
                """<td class="text">Rent &amp; fees &lt;Feb&gt;</td>""",
            ]),
    ];

   [TestMethod]
   [DynamicData(nameof(RenderCases))]
   public void Render_FillsTemplateWithStatementAndTenantDetails(RenderCase expected) {
      HtmlInvoiceRenderer renderer = new(TestsHelper.GetFixturePath(TemplateFixtureName)!);
      string html = renderer.Render(expected.Statement, expected.Tenant, expected.InvoiceNumber, expected.InvoiceDate);
      foreach(string fragment in expected.ExpectedFragments)
         Assert.Contains(fragment, html);
   }
}