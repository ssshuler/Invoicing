using System.Text.Json;
namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Settings: ITenantDetailsProvider {

   private sealed record TenantEntry(string Name, string[] BillingAddress, string PropertyAddress, string Email);
   private sealed record SettingsStructure(
      string BookPath, string TemplatePath, string OutputDirectory, string TimeZone, Dictionary<string, TenantEntry> Tenants
   );
   private const string InvalidFileMessage = "Invalid settings file";
   private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
   private readonly Dictionary<string, TenantDetails> tenants;

   public string BookPath { get; private set; }

   public string TemplatePath { get; private set; }

   public string OutputDirectory { get; set; }//TODO: make Tests assembly friendly and limit set accessibility

   public TimeZoneInfo TimeZone { get; set; }

   public Settings(string filePath) {
      SettingsStructure settings = JsonSerializer.Deserialize<SettingsStructure>(File.ReadAllText(filePath), JsonOptions) ?? 
         throw new InvalidDataException(InvalidFileMessage);
      BookPath = settings.BookPath;
      TemplatePath = settings.TemplatePath;
      OutputDirectory = settings.OutputDirectory;
      TimeZoneInfo.TryFindSystemTimeZoneById(settings.TimeZone, out TimeZoneInfo? info);
      TimeZone = info ?? TimeZoneInfo.FindSystemTimeZoneById("Europe/London");//TODO: define constant
      tenants = settings.Tenants.ToDictionary(e => e.Key, e => ToTenantDetails(e.Value));
   }

   // billing address lines are joined with the OS line separator, the renderer splits them back into lines
   private static TenantDetails ToTenantDetails(TenantEntry entry) => 
      new(entry.Name, string.Join(Environment.NewLine, entry.BillingAddress), entry.PropertyAddress, entry.Email);

   public TenantDetails Get(string accountCode) => tenants[accountCode];

   public static Settings Load(string filePath) {
      return new Settings(filePath);
   }
}