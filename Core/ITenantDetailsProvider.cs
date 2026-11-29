namespace giraffesdoexist.tevton.Invoicing.Core;

public interface ITenantDetailsProvider {
   TenantDetails Get(string accountCode);
}