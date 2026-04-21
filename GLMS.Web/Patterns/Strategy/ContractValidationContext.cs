using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Strategy
{
    public class ContractValidationContext
    {
        private readonly List<IValidationStrategy> _strategies = new();

        public void AddStrategy(IValidationStrategy strategy)
        {
            _strategies.Add(strategy);
        }

        public (bool IsValid, string ErrorMessage) Validate(Contract contract)
        {
            foreach (var strategy in _strategies)
            {
                if (!strategy.Validate(contract))
                {
                    return (false, strategy.ErrorMessage);
                }
            }
            return (true, string.Empty);
        }
    }
}