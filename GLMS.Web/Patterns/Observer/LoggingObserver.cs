using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Observer
{
    public class LoggingObserver : IContractObserver
    {
        private readonly ILogger<LoggingObserver> _logger;

        public LoggingObserver(ILogger<LoggingObserver> logger)
        {
            _logger = logger;
        }

        public void OnStatusChanged(Contract contract, ContractStatus oldStatus, ContractStatus newStatus)
        {
            _logger.LogInformation(
                "Contract {ContractId} status changed from {OldStatus} to {NewStatus} at {Time}",
                contract.Id, oldStatus, newStatus, DateTime.UtcNow);
        }
    }
}