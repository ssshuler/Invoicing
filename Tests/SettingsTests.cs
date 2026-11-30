using System.Text.Json;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class SettingsTests: BaseTests {
   private static readonly string outputDirectoryPath = TestsHelper.GetInvoicesDir();

   public sealed record TenantDetailsCase(string AccountCode, TenantDetails Expected);

   private static IEnumerable<TenantDetailsCase> TenantDetailsCases => [
      new TenantDetailsCase(TestConstants.JohnDoeAccountCode, new TenantDetails(
         TestConstants.JohnDoeAccountName, TestConstants.JohnDoeBillingAddress, TestConstants.JohnDoePropertyAddress, TestConstants.JohnDoeEmail)),
      new TenantDetailsCase(TestConstants.BillCooperAccountCode, new TenantDetails(
         TestConstants.BillCooperAccountName, TestConstants.BillCooperBillingAddress, TestConstants.BillCooperPropertyAddress, TestConstants.BillCooperEmail))
   ];

   private static Settings LoadFixture() => Settings.Load(TestsHelper.GetFixturePath(TestConstants.SettingsFileName)!);

   [TestMethod]
   public void Load_RelativePaths_AreResolvedAgainstSettingsFileDirectory() {
      Settings settings = LoadFixture();
      Assert.AreEqual(Path.Combine(TestsHelper.GetFixturesDir(), TestConstants.BookFileName), settings.BookPath);
      Assert.AreEqual(Path.Combine(TestsHelper.GetFixturesDir(), TestConstants.InvoiceTemplateFileName), settings.TemplatePath);
      Assert.AreEqual(TestsHelper.GetInvoicesDir(), settings.OutputDirectory);
   }

   [TestMethod]
   public void Load_AbsolutePath_IsKept() {
      string directory = Path.Combine(Logger.LogsDirectory, Guid.NewGuid().ToString());
      Directory.CreateDirectory(directory);
      string bookPath = Path.Combine(directory, "elsewhere", TestConstants.BookFileName);
      string settingsPath = Path.Combine(directory, TestConstants.SettingsFileName);
      File.WriteAllText(settingsPath, JsonSerializer.Serialize(
         new { bookPath, templatePath = TestConstants.InvoiceTemplateFileName, outputDirectory = TestsHelper.GetInvoicesDir(), tenants = new { } }));
      Settings settings = Settings.Load(settingsPath);
      Assert.AreEqual(bookPath, settings.BookPath);
      Assert.AreEqual(Path.Combine(directory, TestConstants.InvoiceTemplateFileName), settings.TemplatePath);
   }

   [TestMethod]
   [DynamicData(nameof(TenantDetailsCases))]
   public void Get_ReturnsDetailsOfTheTenantWithAccountCode(TenantDetailsCase expected) =>
      Assert.AreEqual(expected.Expected, LoadFixture().Get(expected.AccountCode));
}