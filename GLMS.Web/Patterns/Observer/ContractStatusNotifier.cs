using GLMS.Web.Models;

namespace GLMS.Web.Patterns.Observer
{
    public class ContractStatusNotifier
    {
        private readonly List<IContractObserver> _observers = new();

        public void Subscribe(IContractObserver observer)
        {
            _observers.Add(observer);
        }

        public void Unsubscribe(IContractObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(Contract contract, ContractStatus oldStatus, ContractStatus newStatus)
        {
            foreach (var observer in _observers)
            {
                observer.OnStatusChanged(contract, oldStatus, newStatus);
            }
        }
    }
}