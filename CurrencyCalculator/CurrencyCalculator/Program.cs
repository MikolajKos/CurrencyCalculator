using CurrencyCalculator.Conversion;
using CurrencyCalculator.Observers;
using CurrencyCalculator.Providers;
using CurrencyCalculator.States;
using CurrencyCalculator.Validation;

namespace CurrencyCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var parser = new NbpXmlParser();
            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var provider = new FallbackRateProvider(new IExchangeRateProvider[]
            {
                new NbpWebRateProvider(httpClient, parser),
                new LocalFileRateProvider(parser, Path.Combine(AppContext.BaseDirectory, "kurs_walut.xml"))
            });

            var repository = new RateRepository(provider);
            repository.Attach(new RatesInfoView());

            try
            {
                repository.Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nie udało się wczytać kursów: {ex.Message}");
                return;
            }

            var context = new ConverterContext(
                repository,
                new CurrencyConverter(),
                new AmountValidator(),
                new CurrencyCodeValidator(repository.Table.Currencies),
                new SelectSourceCurrencyState());

            context.Run();
        }
    }
}
