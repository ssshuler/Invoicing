using System.Globalization;
using System.Text.RegularExpressions;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class InvoiceArchive(string directory) {
   private const string FileNameFormat = "{0}_{1}.pdf";
   private const string DateFormat = "yyyy-MM-dd";
   private const string PdfSearchPattern = "*.pdf";
   private const string FileNamePatternPrefix = @"^\d{2}-\d{4}-";
   private const string FileNamePatternSuffix = @"_(\d{4}-\d{2}-\d{2})\.pdf$";
   private readonly string directory = directory;

   private static DateOnly? ParseDate(string text) => 
      DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date) ? date : null;

   public string PathFor(string invoiceNumber, DateOnly to) => 
      Path.Combine(directory, string.Format(FileNameFormat, invoiceNumber, to.ToString(DateFormat, CultureInfo.InvariantCulture)));

   // the end date of the latest invoice is read from the file names, so the archive folder is the only state
   public DateOnly? LastInvoicedTo(string accountCode) {
      Regex invoiceFileName = new(FileNamePatternPrefix + Regex.Escape(accountCode) + FileNamePatternSuffix);
      return Directory.EnumerateFiles(directory, PdfSearchPattern)
         .Select(file => invoiceFileName.Match(Path.GetFileName(file)))
         .Where(match => match.Success)
         .Select(match => ParseDate(match.Groups[1].Value))
         .Where(date => date.HasValue).Max();
   }
}