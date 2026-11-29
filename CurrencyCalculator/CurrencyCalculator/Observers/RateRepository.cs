using CurrencyCalculator.Models;
using CurrencyCalculator.Providers;

namespace CurrencyCalculator.Observers
{
    public sealed class RateRepository : IRatesSubject
    {
        private readonly IExchangeRateProvider _provider;
        private readonly List<IRatesObserver> _observers = new();
        private ExchangeRateTable? _table;

        public RateRepository(IExchangeRateProvider provider)
        {
            ArgumentNullException.ThrowIfNull(provider);
            _provider = provider;
        }

        public ExchangeRateTable Table =>
            _table ?? throw new InvalidOperationException("Kursy nie zostały jeszcze wczytane.");

        public void Refresh()
        {
            _table = _provider.LoadRates();
            Notify();
        }

        public void Attach(IRatesObserver observer)
        {
            ArgumentNullException.ThrowIfNull(observer);

            if (!_observers.Contains(observer)) 
            {
                _observers.Add(observer);
            }
        }

        public void Detach(IRatesObserver observer) => _observers.Remove(observer);

        public void Notify()
        {
            if (_table is null)
                return;

            foreach (var observer in _observers)
            {
                observer.Update(_table);
            }
        }
    }
}
