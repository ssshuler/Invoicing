using System.Text.Json;
namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed record Settings {

   private sealed record TenantEntry(string Name, string[] BillingAddress, string PropertyAddress, string Email);
   private sealed record SettingsStructure(
      string BookPath, string TemplatePath, string OutputDirectory, string? TimeZone, Dictionary<string, TenantEntry> Tenants
   );
   private const string InvalidFileMessage = "Invalid settings file";
   private const string DefaultTimeZoneId = "Europe/London";
   private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
   private Dictionary<string, TenantDetails> Tenants { get; set; }
   public TenantDetails Get(string accountCode) => Tenants[accountCode];

   public string BookPath { get; private set; }

   public string TemplatePath { get; private set; }

   public string OutputDirectory { get; init; }

   public TimeZoneInfo TimeZone { get; init; }

   public Settings(string bookPath, string templatePath, string outputDirectory, TimeZoneInfo timeZone, Dictionary<string, TenantDetails> tenants) {
      BookPath = bookPath;
      TemplatePath = templatePath;
      OutputDirectory = outputDirectory;
      TimeZone = timeZone;
      Tenants = tenants;
   }

   // billing address lines are joined with the OS line separator, the renderer splits them back into lines
   private static TenantDetails ToTenantDetails(TenantEntry entry) => 
      new(entry.Name, string.Join(Environment.NewLine, entry.BillingAddress), entry.PropertyAddress, entry.Email);

   public static Settings Load(string filePath) {
      SettingsStructure settings = JsonSerializer.Deserialize<SettingsStructure>(File.ReadAllText(filePath), JsonOptions) ??
         throw new InvalidDataException(InvalidFileMessage);
      string baseDir = Path.GetDirectoryName(Path.GetFullPath(filePath))!;
      string bookPath = Path.GetFullPath(settings.BookPath, baseDir);
      string templatePath = Path.GetFullPath(settings.TemplatePath, baseDir);
      string outputDirectory = Path.GetFullPath(settings.OutputDirectory, baseDir);
      TimeZoneInfo? info = null;
      if(!string.IsNullOrWhiteSpace(settings.TimeZone))
         TimeZoneInfo.TryFindSystemTimeZoneById(settings.TimeZone, out info);
      TimeZoneInfo timeZone = info ?? TimeZoneInfo.FindSystemTimeZoneById(DefaultTimeZoneId);
      var tenants = settings.Tenants.ToDictionary(e => e.Key, e => ToTenantDetails(e.Value));
      return new Settings(bookPath, templatePath, outputDirectory, timeZone, tenants);
   }
}