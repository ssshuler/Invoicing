namespace giraffesdoexist.tevton.Invoicing.Tests;
using giraffesdoexist.tevton.Invoicing.Cli;

/**
 * TODO:
 * --help is untested: HelpSwitch ("--help") is defined and Parse returns CommandLineOptions?, which implies --help returns null, 
 * yet ParseCases never tests --help (alone or alongside other flags).
 * Missing basic negative/edge cases: No tests for duplicate switches (e.g., two --account args), empty option values ("--account", ""), 
 * invalid dates on --to / --date, or --from after --to (if validated here or deferred to InvoicePeriod.Resolve).
 * */
[TestClass]
public sealed class CommandLineOptionsTests {
   private static readonly string DefaultSettingsPath = Path.Combine(Environment.CurrentDirectory, TestConstants.SettingsFileName);

   public sealed record ParseCase(string[] Args, CommandLineOptions Expected);

   public sealed record InvalidCase(string[] Args);

   private static IEnumerable<ParseCase> ParseCases => [
      new ParseCase([CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode], new CommandLineOptions(TestConstants.BillCooperAccountCode, null, null, null, DefaultSettingsPath)),//settings default to settings.json in the working directory
      new ParseCase([CommandLineOptions.AccountSwitch, TestConstants.JohnDoeAccountCode, CommandLineOptions.FromSwitch, "2026-03-01", CommandLineOptions.ToSwitch, "2026-03-31", CommandLineOptions.DateSwitch, "2026-04-01", CommandLineOptions.SettingsSwitch, @"C:\invoicing\my-settings.json"],
         new CommandLineOptions(TestConstants.JohnDoeAccountCode, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), new DateOnly(2026, 4, 1), @"C:\invoicing\my-settings.json")),
      new ParseCase([CommandLineOptions.ToSwitch, "2026-03-31", CommandLineOptions.AccountSwitch, TestConstants.JohnDoeAccountCode], new CommandLineOptions(TestConstants.JohnDoeAccountCode, null, new DateOnly(2026, 3, 31), null, DefaultSettingsPath)),//option order does not matter
   ];

   private static IEnumerable<InvalidCase> InvalidCases => [
      new InvalidCase([]),//account is required
      new InvalidCase([CommandLineOptions.AccountSwitch]),//option without a value
      new InvalidCase([CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode, "--bogus", "x"]),//unknown option
      new InvalidCase([CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode, CommandLineOptions.FromSwitch, "31/03/2026"]),//dates are yyyy-MM-dd
      new InvalidCase([TestConstants.BillCooperAccountCode]),//value without an option
      new InvalidCase([CommandLineOptions.AccountSwitch, ""]),
      new InvalidCase([CommandLineOptions.AccountSwitch, TestConstants.JohnDoeAccountCode, CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode]),
      new InvalidCase([CommandLineOptions.AccountSwitch, TestConstants.BillCooperAccountCode, CommandLineOptions.ToSwitch, "31/03/2026"]),
   ];

   [TestMethod]
   public void SwitchConstants() {
      Assert.AreEqual("--account", CommandLineOptions.AccountSwitch);
      Assert.AreEqual("--from", CommandLineOptions.FromSwitch);
      Assert.AreEqual("--to", CommandLineOptions.ToSwitch);
      Assert.AreEqual("--help", CommandLineOptions.HelpSwitch);
      Assert.AreEqual("--date", CommandLineOptions.DateSwitch);
      Assert.AreEqual("--settings", CommandLineOptions.SettingsSwitch);
   }

   [TestMethod]
   [DynamicData(nameof(ParseCases))]
   public void Parse_ReadsOptions(ParseCase expected) => Assert.AreEqual(expected.Expected, CommandLineOptions.Parse(expected.Args));

   [TestMethod]
   [DynamicData(nameof(InvalidCases))]
   public void Parse_InvalidArguments_ThrowsArgumentException(InvalidCase invalid) => Assert.Throws<ArgumentException>(() => CommandLineOptions.Parse(invalid.Args));

   // Tests/CommandLineOptionsTests.cs — cover --help returning null and missing invalid cases
   [TestMethod]
   public void Parse_HelpSwitch_ReturnsNull() =>
      Assert.IsNull(CommandLineOptions.Parse([CommandLineOptions.HelpSwitch]));
}