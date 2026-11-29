using System.Diagnostics.CodeAnalysis;

namespace CurrencyCalculator.Validation
{
    public interface IInputValidator<T>
    {
        /// <summary>
        /// Sprawdza tekst wpisany przez użytkownika.
        /// Zwraca true i poprawną wartość albo false i komunikat błędu.
        /// </summary>
        bool TryValidate(string? input, [MaybeNullWhen(false)] out T value, out string error);
    }
}
