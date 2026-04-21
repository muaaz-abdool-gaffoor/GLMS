using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Strategy
{
    public interface IValidationStrategy
    {
        bool Validate(Contract contract);
        string ErrorMessage { get; }
    }
}