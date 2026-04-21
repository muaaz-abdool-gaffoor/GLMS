using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Factory
{
    public class PremiumContractFactory : IContractFactory
    {
        public Contract CreateContract(int clientId, DateTime startDate, DateTime endDate)
        {
            return new Contract
            {
                ClientId = clientId,
                StartDate = startDate,
                EndDate = endDate,
                Status = ContractStatus.Draft,
                ServiceLevel = ServiceLevel.Premium
            };
        }
    }
}