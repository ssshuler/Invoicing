using System.Globalization;

namespace giraffesdoexist.tevton.Invoicing.Cli;

public sealed record CommandLineOptions(string AccountCode, DateOnly? From, DateOnly? To, DateOnly? InvoiceDate, string SettingsPath) {
   public const string AccountSwitch = "--account";
   public const string FromSwitch = "--from";
   public const string ToSwitch = "--to";
   public const string HelpSwitch = "--help";
   public const string DateSwitch = "--date";
   public const string SettingsSwitch = "--settings";
   private const string DateFormat = "yyyy-MM-dd";
   private const string DefaultSettingsFileName = "settings.json";

   private static DateOnly ParseDate(string value, string option) =>
      DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date)
         ? date
         : throw new ArgumentException($"Invalid date '{value}' for {option}. Expected {DateFormat}.");

   private static string ReadValue(string[] tokens, ref int index, string option, HashSet<string> seen) {
      if(!seen.Add(option))
         throw new ArgumentException($"Duplicate option '{option}'.");
      if(++index >= tokens.Length || string.IsNullOrEmpty(tokens[index]))
         throw new ArgumentException($"Missing value for option '{option}'.");
      return tokens[index];
   }

   public static CommandLineOptions? Parse(IEnumerable<string> args) {
      string[] tokens = [.. args];
      if(tokens.Contains(HelpSwitch))
         return null;
      string? accountCode = null;
      DateOnly? from = null;
      DateOnly? to = null;
      DateOnly? invoiceDate = null;
      string? settingsPath = null;
      HashSet<string> seen = [];
      for(int i = 0; i < tokens.Length; i++) {
         string token = tokens[i];
         switch(token) {
            case AccountSwitch: accountCode = ReadValue(tokens, ref i, token, seen); break;
            case FromSwitch: from = ParseDate(ReadValue(tokens, ref i, token, seen), token); break;
            case ToSwitch: to = ParseDate(ReadValue(tokens, ref i, token, seen), token); break;
            case DateSwitch: invoiceDate = ParseDate(ReadValue(tokens, ref i, token, seen), token); break;
            case SettingsSwitch: settingsPath = ReadValue(tokens, ref i, token, seen); break;
            default: throw new ArgumentException($"Unexpected argument '{token}'.");
         }
      }
      if(string.IsNullOrEmpty(accountCode))
         throw new ArgumentException($"Missing required option '{AccountSwitch}'.");
      return new CommandLineOptions(accountCode, from, to, invoiceDate, settingsPath ?? Path.Combine(Environment.CurrentDirectory, DefaultSettingsFileName));
   }
}
