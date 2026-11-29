using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using SelectPdf;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class HtmlInvoiceRenderer(string templatePath) {
   private const string PlaceholderPattern = @"\{\{(\w+)\}\}";
   private const string MoneyCultureName = "en-GB";
   private const string MoneyFormat = "C";
   private const string InvoiceDateFormat = "d MMMM yyyy";
   private const string LineItemDateFormat = "dd MMM yyyy";
   private const string LineItemRowFormat = "<tr class=\"line-item\"><td class=\"date\">{0}</td><td class=\"text\">{1}</td><td class=\"amount\">{2}</td></tr>";
   private const string LineBreak = "<br/>";
   private const string PaymentDueFormat = "Please pay {0} now.";
   private const string NoPaymentDueMessage = "No payment due";
   private const char NewLine = '\n';
   private const string InvoiceNumberKey = "InvoiceNumber";
   private const string InvoiceDateKey = "InvoiceDate";
   private const string TenantNameKey = "TenantName";
   private const string BillingAddressKey = "BillingAddress";
   private const string PropertyAddressKey = "PropertyAddress";
   private const string PreviousBalanceKey = "PreviousBalance";
   private const string PaymentsReceivedKey = "PaymentsReceived";
   private const string CurrentChargesKey = "CurrentCharges";
   private const string PaymentDueKey = "PaymentDue";
   private const string PaymentDueMessageKey = "PaymentDueMessage";
   private const string LineItemsKey = "LineItems";
   private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);
   private static readonly CultureInfo MoneyCulture = CultureInfo.GetCultureInfo(MoneyCultureName);
   private readonly string template = File.ReadAllText(templatePath);
   private static readonly Regex PlaceholderRegex = new(PlaceholderPattern);

   private static string Encode(string text) => Encoder.Encode(text);

   private static string Money(decimal amount) => Encode(amount.ToString(MoneyFormat, MoneyCulture));

   // address lines are split on any line ending, so the OS separator used by the tenant provider does not matter
   private static string AddressHtml(string address) => string.Join(LineBreak, address.ReplaceLineEndings(NewLine.ToString()).Split(NewLine).Select(Encode));

   private static string LineItemRow(InvoiceLineItem item) => 
      string.Format(LineItemRowFormat, Encode(item.Date.ToString(LineItemDateFormat, CultureInfo.InvariantCulture)), Encode(item.Text), Money(item.Amount));

   private static string PaymentDueMessage(decimal paymentDue) => paymentDue > 0 ? Encode(string.Format(PaymentDueFormat, paymentDue.ToString(MoneyFormat, MoneyCulture))) : NoPaymentDueMessage;

   public string Render(InvoiceStatement statement, TenantDetails tenant, string invoiceNumber, DateOnly invoiceDate) {
      Dictionary<string, string> values = new() {
         [InvoiceNumberKey] = Encode(invoiceNumber),
         [InvoiceDateKey] = Encode(invoiceDate.ToString(InvoiceDateFormat, CultureInfo.InvariantCulture)),
         [TenantNameKey] = Encode(tenant.Name),
         [BillingAddressKey] = AddressHtml(tenant.BillingAddress),
         [PropertyAddressKey] = Encode(tenant.PropertyAddress),
         [PreviousBalanceKey] = Money(statement.PreviousBalance),
         [PaymentsReceivedKey] = Money(statement.PaymentsReceived),
         [CurrentChargesKey] = Money(statement.CurrentCharges),
         [PaymentDueKey] = Money(statement.PaymentDue),
         [PaymentDueMessageKey] = PaymentDueMessage(statement.PaymentDue),
         [LineItemsKey] = string.Concat(statement.LineItems.Select(LineItemRow)),
      };
      return PlaceholderRegex.Replace(template, match => values.GetValueOrDefault(match.Groups[1].Value, match.Value));
   }

   public static void SaveAsPdf(string html, string pdfPath) {
      HtmlToPdf converter = new();
      converter.Options.PdfPageSize = SelectPdf.PdfPageSize.A4;
      converter.Options.WebPageWidth = 794;
      converter.Options.MarginTop = 0;
      converter.Options.MarginBottom = 0;
      converter.Options.MarginLeft = 0;
      converter.Options.MarginRight = 0;
      converter.Options.AutoFitWidth = SelectPdf.HtmlToPdfPageFitMode.NoAdjustment;
      SelectPdf.PdfDocument doc = converter.ConvertHtmlString(html);
      doc.Save(pdfPath);
   }
}