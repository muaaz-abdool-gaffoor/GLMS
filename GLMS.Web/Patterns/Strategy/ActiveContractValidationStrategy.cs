using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Strategy
{
    public class ActiveContractValidationStrategy : IValidationStrategy
    {
        public string ErrorMessage => "Service requests can only be created for Active contracts.";

        public bool Validate(Contract contract)
        {
            return contract.Status == ContractStatus.Active;
        }
    }
}