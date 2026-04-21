using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Observer
{
    public interface IContractObserver
    {
        void OnStatusChanged(Contract contract, ContractStatus oldStatus, ContractStatus newStatus);
    }
}