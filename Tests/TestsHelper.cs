using System.Text;

namespace giraffesdoexist.tevton.Invoicing.Tests;

internal class TestsHelper {
   internal static string GetTestsRootDir() {
      return Path.GetDirectoryName(ProjectSourcePath.Value) ?? "";
   }

   internal static string GetFixturesDir() {
      return Path.Combine(GetTestsRootDir(), TestConstants.FixturesDir);
   }
   /**
    * returns full path to the fixture file or null if the file does not exist
    */
   internal static string? GetFixturePath(string fixtureFileName) {
      var result = Path.Combine(GetFixturesDir(), fixtureFileName);
      return File.Exists(result) ? result : null;
   }

   internal static string GetTextFileContents(string fileName) {
      StringBuilder sb = new();
      using(StreamReader reader = new(fileName)) {
         using(StringWriter writer = new(sb)) {
            writer.Write(reader.ReadToEnd());
            return sb.ToString();
         }
      }
   }
}
