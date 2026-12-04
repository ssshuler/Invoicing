using System.Text.Json;
using giraffesdoexist.tevton.Invoicing.Cli;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class ProgramTests: BaseTests {
   private string tempDirectory = null!;
   private string outputDirectory = null!;
   private string settingsPath = null!;
   private static readonly Lock lockobj = new();

   [TestInitialize]
   public void Setup() {
      tempDirectory = GetRunDirectory();
      outputDirectory = Path.Combine(tempDirectory, "invoices");
      settingsPath = Path.Combine(tempDirectory, TestConstants.SettingsFileName);
      lock(lockobj)
         if(!File.Exists(settingsPath)) {
            string fixturesSettings = File.ReadAllText(TestsHelper.GetSettingsFileName());
            Dictionary<string, object?> updated = JsonSerializer.Deserialize<Dictionary<string, object?>>(fixturesSettings)!;
            updated["bookPath"] = Path.Combine(TestsHelper.GetFixturesDir(), TestConstants.BookFileName);
            updated["templatePath"] = Path.Combine(TestsHelper.GetFixturesDir(), TestConstants.InvoiceTemplateFileName);
            updated["outputDirectory"] = outputDirectory;
            File.WriteAllText(settingsPath, JsonSerializer.Serialize(updated));
         }
   }

   [TestCleanup]
   public void Cleanup() {
      //if(Directory.Exists(tempDirectory))
      //   Directory.Delete(tempDirectory, recursive: true);
   }

   private static (int ExitCode, string Stdout, string Stderr) Invoke(params string[] args) {
      using StringWriter stdout = new();
      using StringWriter stderr = new();
      int code = Program.Run(args, stdout, stderr);
      return (code, stdout.ToString(), stderr.ToString());
   }

   [TestMethod]
   public void Run_HelpSwitch_PrintsUsageAndReturnsZero() {
      var (code, stdout, stderr) = Invoke(CommandLineOptions.HelpSwitch);
      Assert.AreEqual(0, code);
      Assert.Contains(CommandLineOptions.AccountSwitch, stdout);
      Assert.Contains(CommandLineOptions.SettingsSwitch, stdout);
      Assert.AreEqual(string.Empty, stderr);
   }

   [TestMethod]
   public void Run_ValidArguments_GeneratesInvoicePdfAndPrintsPath() {
      var (code, stdout, stderr) = Invoke(
         CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode,
         CommandLineOptions.DateSwitch, "2026-11-30",
         CommandLineOptions.SettingsSwitch, settingsPath);
      Assert.AreEqual(0, code);
      Assert.AreEqual(string.Empty, stderr);
      string expectedPath = Path.Combine(outputDirectory, "11-2026-002BCOO_2026-11-30.pdf");
      Assert.AreEqual(expectedPath, stdout.Trim());
      Assert.IsTrue(File.Exists(expectedPath));
   }

   [TestMethod]
   public void Run_InvalidArguments_PrintsErrorAndUsageToStderrAndReturnsOne() {
      var (code, stdout, stderr) = Invoke("--bogus", "value");
      Assert.AreEqual(1, code);
      Assert.AreEqual(string.Empty, stdout);
      Assert.Contains("Usage:", stderr);
   }

   [TestMethod]
   public void Run_NothingNewToInvoice_PrintsErrorToStderrAndReturnsOne() {
      string[] args = [
         CommandLineOptions.AccountSwitch, TestConstants.JohnDoeAccountCode,
         CommandLineOptions.ToSwitch, "2026-11-28",
         CommandLineOptions.DateSwitch, "2026-11-30",
         CommandLineOptions.SettingsSwitch, settingsPath
      ];
      Assert.AreEqual(0, Invoke(args).ExitCode);
      var (code, stdout, stderr) = Invoke(args);
      Assert.AreEqual(1, code);
      Assert.AreEqual(string.Empty, stdout);
      Assert.IsFalse(string.IsNullOrWhiteSpace(stderr));
   }

   [TestMethod]
   public void Run_UnknownAccount_PrintsErrorToStderrAndReturnsOne() {
      var (code, stdout, stderr) = Invoke(
         CommandLineOptions.AccountSwitch, "UNKNOWN",
         CommandLineOptions.SettingsSwitch, settingsPath);
      Assert.AreEqual(1, code);
      Assert.AreEqual(string.Empty, stdout);
      Assert.Contains("UNKNOWN", stderr);
   }

   [TestMethod]
   public void Run_MissingSettingsFile_PrintsErrorToStderrAndReturnsOne() {
      var (code, stdout, stderr) = Invoke(
         CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode,
         CommandLineOptions.SettingsSwitch, Path.Combine(tempDirectory, "missing.json"));
      Assert.AreEqual(1, code);
      Assert.AreEqual(string.Empty, stdout);
      Assert.IsFalse(string.IsNullOrWhiteSpace(stderr));
   }
}
