using System.Runtime.CompilerServices;

namespace giraffesdoexist.tevton.Invoicing.Tests;

///<summary>
///Provides the full path to the source directory of the current project.<br/>
///(Only meaningful on the machine where this code was compiled.)<br/>
///From <a href="https://stackoverflow.com/a/66285728/773113"/>
///</summary>
internal static class ProjectSourcePath {
   private const string myRelativePath = nameof(ProjectSourcePath) + ".cs";
   private static string? lazyValue;

   ///<summary>
   ///The full path to the source directory of the current project.
   ///</summary>
   public static string Value => lazyValue ??= Calculate();

   private static string Calculate([CallerFilePath] string? path = null) {
      if(path == null || !path.EndsWith(myRelativePath, StringComparison.Ordinal))
         throw new Exception("Path cannot be calculated");
      return path[..^myRelativePath.Length];
   }
}
