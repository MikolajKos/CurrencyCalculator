using CurrencyCalculator.Conversion;
using CurrencyCalculator.Models;
using CurrencyCalculator.Observers;
using CurrencyCalculator.Validation;

namespace CurrencyCalculator.States
{
    public sealed class ConverterContext
    {
        private IConverterState _state;

        // --- zależności ---
        public RateRepository Rates { get; }
        public ICurrencyConverter Converter { get; }
        public IInputValidator<decimal> AmountValidator { get; }
        public IInputValidator<Currency> CurrencyValidator { get; }

        // --- dane sesji (ustawiane przez stany) ---
        public Currency? Source { get; set; }
        public decimal Amount { get; set; }
        public Currency? Target { get; set; }

        public bool IsRunning { get; private set; } = true;

        public ConverterContext(RateRepository rates, ICurrencyConverter converter,
            IInputValidator<decimal> amountValidator, IInputValidator<Currency> currencyValidator,
            IConverterState initialState)
        {
            ArgumentNullException.ThrowIfNull(rates);
            ArgumentNullException.ThrowIfNull(converter);
            ArgumentNullException.ThrowIfNull(amountValidator);
            ArgumentNullException.ThrowIfNull(currencyValidator);
            ArgumentNullException.ThrowIfNull(initialState);

            Rates = rates;
            Converter = converter;
            AmountValidator = amountValidator;
            CurrencyValidator = currencyValidator;
            _state = initialState;
        }

        public void TransitionTo(IConverterState next)
        {
            ArgumentNullException.ThrowIfNull(next);
            _state = next;
        }

        public void Run()
        {
            while (IsRunning)
                _state.Handle(this);
        }

        public void Stop() => IsRunning = false;

        public void ResetSession()
        {
            Source = null;
            Amount = 0;
            Target = null;
        }
    }
}
