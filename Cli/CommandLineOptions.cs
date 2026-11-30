namespace giraffesdoexist.tevton.Invoicing.Cli;

public record CommandLineOptions(string AccountCode, DateOnly? From, DateOnly? To, DateOnly? InvoiceDate, string SettigsPath) {
   public const string AccountSwitch = "--account";
   public const string FromSwitch = "--from";
   public const string ToSwitch = "--to";
   public const string HelpSwitch = "--help";
   public const string DateSwitch = "--date";
   public const string SettingsSwitch = "--settings";

   public static CommandLineOptions? Parse(IEnumerable<string> args) {
      throw new NotImplementedException();
   }
}
