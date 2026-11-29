namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public class LoggerTests: BaseTests {
   const string fileName = "test.txt";

   [TestMethod]
   public void RunDirectoryCreated() {
      string directory = Logger.LogsDirectory;
      Assert.IsTrue(Directory.Exists(directory));
      Assert.Contains("Run", directory);
      Assert.DoesNotContain("\\debug", directory.ToLower());
      Assert.DoesNotContain("\\bin", directory.ToLower());
   }

   [TestMethod]
   public void FileNamesAreUnique() {   
      string testDir = GetTestDirectory();
      int saveCount = 10;
      for(int i = 0; i < saveCount; i++)
         Logger.Save(i.ToString(), Path.Combine(testDir, fileName));
      Assert.HasCount(saveCount, Directory.GetFiles(testDir, Path.GetFileNameWithoutExtension(fileName) + "*" + Path.GetExtension(fileName)));
   }

   [TestMethod]
   public void FilesSavedToLogsDir() {
      string testDir = GetTestDirectory();
      string runDir = GetRunDirectory();
      string saved = Logger.Save("", fileName);
      Assert.Contains(runDir, saved);//Plain fileName without path should be saved to Logger.LogDirectory (set to RunDirectory in TestInitialize)
      Assert.DoesNotContain(testDir, saved);
      saved = Logger.Save("", Path.Combine(testDir, fileName));
      Assert.Contains(testDir, saved);
   }
}
