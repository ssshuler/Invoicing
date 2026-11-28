using System.IO.Compression;
using System.Text;

namespace giraffesdoexist.tevton.Invoicing.Tests;

public sealed class GnuCashFixtureFile: IDisposable {
   public string FilePath { get; }

   public GnuCashFixtureFile(string xml) {
      FilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}{TestConstants.GnuCashFileExtension}");
      using FileStream file = File.Create(FilePath);
      using GZipStream gzip = new(file, CompressionMode.Compress);
      gzip.Write(Encoding.UTF8.GetBytes(xml));
   }

   public void Dispose() => File.Delete(FilePath);
}