using System.Globalization;

namespace CurrencyCalculator.Validation
{
    public sealed class AmountValidator : IInputValidator<decimal>
    {
        public const decimal MaxAmount = 1_000_000_000m;
        private const int MaxDecimalPlaces = 2;

        private static readonly CultureInfo PolishCulture = CultureInfo.GetCultureInfo("pl-PL");

        public bool TryValidate(string? input, out decimal value, out string error)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Kwota nie może być pusta.";
                return false;
            }

            // Akceptujemy zarówno "100,50", jak i "100.50".
            string normalized = input.Trim().Replace('.', ',');

            if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, PolishCulture, out decimal amount))
            {
                error = "Kwota musi być liczbą, np. 100 lub 99,99.";
                return false;
            }

            if (amount <= 0)
            {
                error = "Kwota musi być większa od zera.";
                return false;
            }

            if (amount.Scale > MaxDecimalPlaces)
            {
                error = $"Kwota może mieć maksymalnie {MaxDecimalPlaces} miejsca po przecinku.";
                return false;
            }

            if (amount > MaxAmount)
            {
                error = $"Kwota nie może przekraczać {MaxAmount.ToString("N0", PolishCulture)}.";
                return false;
            }

            value = amount;
            error = string.Empty;
            return true;
        }
    }
}
