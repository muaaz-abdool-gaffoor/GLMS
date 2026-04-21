using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Strategy
{
    public class DateRangeValidationStrategy : IValidationStrategy
    {
        public string ErrorMessage => "Service requests cannot be created for contracts outside their active date range.";

        public bool Validate(Contract contract)
        {
            var today = DateTime.UtcNow;
            return contract.StartDate <= today && contract.EndDate >= today;
        }
    }
}