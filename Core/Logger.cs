using System.Globalization;
using System.Text;
using System.Text.Json;

namespace giraffesdoexist.tevton.Invoicing.Core;

public class Logger {
   private const string LogFileName = "log.txt";
   private const string LogLineTimestampFormat = "HH:mm:ss.fff";
   private const string LogLineFormat = "{0} {1}";
   private const string GeneratedNameFormat = "{0:D3}-{1}{2}";
   private const string UniqueNameFormat = "{0} ({1}){2}";
   private const string TextExtension = ".txt";
   private const string BinaryExtension = ".bin";
   private const string JsonExtension = ".json";
   private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
   private readonly Lock @lock = new();
   private int savedCount;
   private readonly string logsDirectory;
   public string LogsDirectory { get => logsDirectory; }

   public Logger(string logsDirectory) {
      this.logsDirectory = logsDirectory;
      Directory.CreateDirectory(logsDirectory);
   }

   private static string DefaultExtension(object value) => value switch { string => TextExtension, byte[] => BinaryExtension, _ => JsonExtension };

   private static byte[] Serialize(object value) => value switch { string text => Encoding.UTF8.GetBytes(text), byte[] bytes => bytes, _ => JsonSerializer.SerializeToUtf8Bytes(value, JsonOptions) };

   // tests that start within the same second share one run directory, so an existing file is never overwritten
   private string UniquePath(string fileName) {
      string name = Path.GetFileNameWithoutExtension(fileName);
      string extension = Path.GetExtension(fileName);
      string? fileDir = Path.GetDirectoryName(fileName);
      if(string.IsNullOrEmpty(fileDir))
         fileDir = LogsDirectory;
      string path = Path.Combine(fileDir, fileName);
      for(int attempt = 2; File.Exists(path); attempt++)
         path = Path.Combine(fileDir, string.Format(UniqueNameFormat, name, attempt, extension));
      return path;
   }

   public void Log(string message) {
      lock(@lock)
         File.AppendAllText(Path.Combine(LogsDirectory, LogFileName), 
            string.Format(LogLineFormat, DateTime.Now.ToString(LogLineTimestampFormat, CultureInfo.InvariantCulture), message) + Environment.NewLine);
   }

   public string Save(object value, string? fileName = null) {
      lock(@lock) {
         string name = fileName ?? string.Format(GeneratedNameFormat, ++savedCount, value.GetType().Name, DefaultExtension(value));
         string path = UniquePath(Path.HasExtension(name) ? name : name + DefaultExtension(value));
         File.WriteAllBytes(path, Serialize(value));
         return path;
      }
   }
}