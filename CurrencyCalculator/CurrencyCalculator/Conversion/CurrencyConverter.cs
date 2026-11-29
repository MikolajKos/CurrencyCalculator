using CurrencyCalculator.Models;

namespace CurrencyCalculator.Conversion
{
    public sealed class CurrencyConverter : ICurrencyConverter
    {
        public decimal Convert(decimal amount, Currency from, Currency to)
        {
            ArgumentNullException.ThrowIfNull(from);
            ArgumentNullException.ThrowIfNull(to);
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Kwota musi być dodatnia.");

            decimal result = amount * from.RatePerUnit / to.RatePerUnit;
            return Math.Round(result, 2, MidpointRounding.AwayFromZero);
        }
    }
}
