namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public class TestsHelperTests {
   [TestMethod]
   public void GetTestsDir() {
      var dir = TestsHelper.GetTestsRootDir();
      Assert.Contains("\\Tests", dir);
      Assert.DoesNotContain("\\debug", dir.ToLower());
      Assert.DoesNotContain("\\bin", dir.ToLower());
   }

   [TestMethod]
   public void GetFixturesDir() {
      var dir = TestsHelper.GetFixturesDir();
      Assert.Contains(TestConstants.FixturesDir, dir);
      Assert.DoesNotContain("\\debug", dir.ToLower());
      Assert.DoesNotContain("\\bin", dir.ToLower());
      Assert.IsTrue(Directory.Exists(dir));
   }

   [TestMethod]
   public void GetFixtureFileName() {
      var filename = TestsHelper.GetFixturePath(Path.ChangeExtension(TestConstants.TestBookName, TestConstants.GnuCashFileExtension));
      Assert.IsNotNull(filename);
      Assert.Contains(TestConstants.TestBookName, filename);
      Assert.IsTrue(File.Exists(filename));
      filename = TestsHelper.GetFixturePath("non-existing fixture name");
      Assert.IsNull(filename);
   }

   [TestMethod]
   public void GetTextFileContents() {
      var fileName = TestsHelper.GetFixturePath(TestConstants.SingleAccountBookXmlFixtureName);
      if(fileName == null)
         throw new FileNotFoundException("File not found", fileName);
      string contents = TestsHelper.GetTextFileContents(fileName);
      Assert.Contains(TestConstants.AccountId, contents);
   }
}