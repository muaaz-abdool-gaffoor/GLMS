using GLMS.Web.Models;
using GLMS.Web.Patterns.Strategy;

namespace GLMS.Web.Services
{
    public class ContractValidationService
    {
        public (bool IsValid, string ErrorMessage) ValidateForServiceRequest(Contract contract)
        {
            var context = new ContractValidationContext();
            context.AddStrategy(new ActiveContractValidationStrategy());
            context.AddStrategy(new DateRangeValidationStrategy());

            return context.Validate(contract);
        }
    }
}