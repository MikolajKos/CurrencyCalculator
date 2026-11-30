using CurrencyCalculator.Collections;

namespace CurrencyCalculator.States
{
    public static class CurrencyListPrinter
    {
        public static void Print(ICurrencyAggregate currencies)
        {
            ArgumentNullException.ThrowIfNull(currencies);

            var it = currencies.CreateIterator();
            while (it.HasNext())
                Console.WriteLine(it.Next());
        }
    }
}
