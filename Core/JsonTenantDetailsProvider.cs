using System.Text.Json;

namespace giraffesdoexist.tevton.Invoicing.Core;

public sealed class JsonTenantDetailsProvider: ITenantDetailsProvider {
   private const string EmptyFileMessage = "Tenant details file is empty.";
   private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
   private readonly Dictionary<string, TenantDetails> tenants;

   private sealed record TenantEntry(string Name, string[] BillingAddress, string PropertyAddress, string Email);

   public JsonTenantDetailsProvider(string filePath) {
      Dictionary<string, TenantEntry> entries = JsonSerializer.Deserialize<Dictionary<string, TenantEntry>>(File.ReadAllText(filePath), JsonOptions) ?? 
         throw new InvalidDataException(EmptyFileMessage);
      tenants = entries.ToDictionary(e => e.Key, e => ToTenantDetails(e.Value));
   }

   // billing address lines are joined with the OS line separator, the renderer splits them back into lines
   private static TenantDetails ToTenantDetails(TenantEntry entry) => 
      new(entry.Name, string.Join(Environment.NewLine, entry.BillingAddress), entry.PropertyAddress, entry.Email);

   public TenantDetails Get(string accountCode) => tenants[accountCode];
}