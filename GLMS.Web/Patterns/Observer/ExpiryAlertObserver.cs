using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Observer
{
    public class ExpiryAlertObserver : IContractObserver
    {
        private readonly ILogger<ExpiryAlertObserver> _logger;

        public ExpiryAlertObserver(ILogger<ExpiryAlertObserver> logger)
        {
            _logger = logger;
        }

        public void OnStatusChanged(Contract contract, ContractStatus oldStatus, ContractStatus newStatus)
        {
            if (newStatus == ContractStatus.Expired)
            {
                _logger.LogWarning(
                    "ALERT: Contract {ContractId} for Client {ClientId} has EXPIRED!",
                    contract.Id, contract.ClientId);
            }

            if (newStatus == ContractStatus.Active && contract.EndDate <= DateTime.UtcNow.AddDays(30))
            {
                _logger.LogWarning(
                    "ALERT: Contract {ContractId} is expiring within 30 days!",
                    contract.Id);
            }
        }
    }
}