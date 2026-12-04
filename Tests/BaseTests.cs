using System.Diagnostics;
using System.Globalization;
using giraffesdoexist.tevton.Invoicing.Core;

namespace giraffesdoexist.tevton.Invoicing.Tests;

public class BaseTests {
   private static readonly Lock @lock = new();
   private static string? runDirectory;
   /**
    * returns unique directory for test class 
    */
   protected static string GetRunDirectory() {
      lock(@lock) {
         if(string.IsNullOrEmpty(runDirectory))
            runDirectory = Path.Combine(TestsHelper.GetTestsRootDir(), "logs", DateTime.Now.ToString(RunDirectoryDateFormat, CultureInfo.InvariantCulture));
         Directory.CreateDirectory(runDirectory);
      }
      return runDirectory;
   }
   private static Logger? logger = null;
   protected static Logger Logger {
      get {
         lock(@lock) {
            logger ??= new Logger(GetRunDirectory());
         }
         return logger;
      }
   }
   private const string RunDirectoryDateFormat = "Run dd-MM-yyyy-HH-mm-ss";
   
   /**
    * returns unique directory for test method that called this method
    */
   protected static string GetTestDirectory() {
      StackTrace stackTrace = new ();
      var method = stackTrace.GetFrame(1)?.GetMethod();
      string callerName = method?.Name ?? "";
      var testDirectory = Path.Combine(GetRunDirectory(), callerName);
      Directory.CreateDirectory(testDirectory);
      return testDirectory;
   }
}