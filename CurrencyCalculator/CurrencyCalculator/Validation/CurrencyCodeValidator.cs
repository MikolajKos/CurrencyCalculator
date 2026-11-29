using System.Diagnostics.CodeAnalysis;
using CurrencyCalculator.Collections;
using CurrencyCalculator.Models;

namespace CurrencyCalculator.Validation
{
    public sealed class CurrencyCodeValidator : IInputValidator<Currency>
    {
        private readonly CurrencyCollection _currencies;

        public CurrencyCodeValidator(CurrencyCollection currencies)
        {
            ArgumentNullException.ThrowIfNull(currencies);
            _currencies = currencies;
        }

        public bool TryValidate(string? input, [MaybeNullWhen(false)] out Currency value, out string error)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Kod waluty nie może być pusty.";
                return false;
            }

            string code = input.Trim();
            if (code.Length != 3 || !code.All(char.IsLetter))
            {
                error = "Kod waluty musi składać się z 3 liter, np. USD.";
                return false;
            }

            Currency? currency = _currencies.FindByCode(code);
            if (currency is null)
            {
                error = $"Nieznana waluta: {code.ToUpperInvariant()}.";
                return false;
            }

            value = currency;
            error = string.Empty;
            return true;
        }
    }
}
