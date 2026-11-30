using System.Text.Json;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Cli;

internal static class Program {
   private const string UsageText = $"""
      Usage: Cli {CommandLineOptions.AccountSwitch} <code> [options]

      Options:
        {CommandLineOptions.AccountSwitch} <code>       Tenant account code (required)
        {CommandLineOptions.FromSwitch} <yyyy-MM-dd>    Period start date (defaults to day after last invoice)
        {CommandLineOptions.ToSwitch} <yyyy-MM-dd>      Period end date (defaults to invoice date)
        {CommandLineOptions.DateSwitch} <yyyy-MM-dd>    Invoice date (defaults to today)
        {CommandLineOptions.SettingsSwitch} <path>      Path to settings.json (defaults to ./settings.json)
        {CommandLineOptions.HelpSwitch}                 Show this help message
      """;

   internal static int Main(string[] args) => Run(args, Console.Out, Console.Error);

   internal static int Run(string[] args, TextWriter stdout, TextWriter stderr) {
      CommandLineOptions? options;
      try {
         options = CommandLineOptions.Parse(args);
      } catch(ArgumentException ex) {
         stderr.WriteLine(ex.Message);
         stderr.WriteLine(UsageText);
         return 1;
      }

      if(options is null) {
         stdout.WriteLine(UsageText);
         return 0;
      }

      try {
         Settings settings = Settings.Load(options.SettingsPath);
         GeneratedInvoice invoice = new InvoiceGenerator(settings).Generate(options.AccountCode, options.From, options.To, options.InvoiceDate);
         stdout.WriteLine(invoice.PdfPath);
         return 0;
      } catch(KeyNotFoundException) {
         stderr.WriteLine($"Unknown account '{options.AccountCode}'.");
         return 1;
      } catch(Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException or InvalidDataException
         or InvalidOperationException or JsonException or IOException) {
         stderr.WriteLine(ex.Message);
         return 1;
      }
   }
}
