namespace CurrencyCalculator.States
{
    public sealed class SelectTargetCurrencyState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            Console.Write("Podaj walutę docelową (np. EUR, '?' – lista walut, 'q' – wyjście): ");
            string? input = Console.ReadLine();

            if (input is null || input.Trim().ToLower() == "q")
            {
                context.Stop();
                return;
            }

            if (input.Trim() == "?")
            {
                CurrencyListPrinter.Print(context.Rates.Table.Currencies);
                return;
            }

            if (!context.CurrencyValidator.TryValidate(input, out var currency, out var error))
            {
                Console.WriteLine(error);
                return;
            }

            context.Target = currency;
            context.TransitionTo(new ShowResultState());
        }
    }
}
