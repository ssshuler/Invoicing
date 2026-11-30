namespace giraffesdoexist.tevton.Invoicing.Cli;

public class CommandLineOptions(string accountCode, DateOnly? from, DateOnly? to, DateOnly? invoiceDate, string settigsPath) {
   public const string AccountSwitch = "--account";
   public const string FromSwitch = "--from";
   public const string ToSwitch = "--to";
   public const string HelpSwitch = "--help";
   public const string DateSwitch = "--date";
   public const string SettingsSwitch = "--settings";

   public string AccountCode { get; } = accountCode;
   public DateOnly? From { get; } = from;
   public DateOnly? To { get; } = to;
   public DateOnly? InvoiceDate { get; } = invoiceDate;
   public string SettingsPath { get; } = settigsPath;

   public static string GetSwitch(string key) => "--" + key.ToLower();

   public static CommandLineOptions? Parse(IEnumerable<string> args) {
      throw new NotImplementedException();
   }
}
