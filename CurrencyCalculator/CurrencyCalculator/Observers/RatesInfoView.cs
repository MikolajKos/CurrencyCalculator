using CurrencyCalculator.Models;

namespace CurrencyCalculator.Observers
{
    public sealed class RatesInfoView : IRatesObserver
    {
        public void Update(ExchangeRateTable table)
        {
            ArgumentNullException.ThrowIfNull(table);

            Console.WriteLine(
                $"Wczytano tabelę {table.TableNumber} z dnia {table.PublicationDate:dd.MM.yyyy} " +
                $"(liczba walut: {table.Currencies.Count}).");
        }
    }
}
