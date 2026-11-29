using giraffesdoexist.tevton.Invoicing.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace giraffesdoexist.tevton.Invoicing.Tests;

[TestClass]
public sealed class JsonTenantDetailsProviderTests {
   private const string TenantsFixtureName = "tenants.json";
   public sealed record TenantDetailsCase(string AccountCode, TenantDetails Expected);

   private static IEnumerable<TenantDetailsCase> TenantDetailsCases => [
      new TenantDetailsCase("001JDOE", 
         new TenantDetails("John Doe", string.Join(Environment.NewLine, "1 Example Road", "London", "E1 1AA"), 
            "Garage 1 adjacent to 10 Downing Street SW1A 2AA", "john.doe@giraffesdoexist.com")),
      new TenantDetailsCase("002BCOO", 
         new TenantDetails("Bill Cooper", string.Join(Environment.NewLine, "2 Sample Street", "Barking", "IG11 1AA"), 
            "Garage 2 adjacent to Buckingham Palace SW1A 1AA", "bill.cooper@giraffesdoexist.com")),
   ];

   [TestMethod]
   [DynamicData(nameof(TenantDetailsCases))]
   public void Get_ReturnsDetailsOfTheTenantWithAccountCode(TenantDetailsCase expected) {
      ITenantDetailsProvider provider = new JsonTenantDetailsProvider(TestsHelper.GetFixturePath(TenantsFixtureName)!);
      Assert.AreEqual(expected.Expected, provider.Get(expected.AccountCode));
   }
}