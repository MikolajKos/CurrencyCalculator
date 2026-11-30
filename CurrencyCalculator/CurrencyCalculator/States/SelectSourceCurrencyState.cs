namespace CurrencyCalculator.States
{
    public sealed class SelectSourceCurrencyState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            Console.Write("Podaj walutę źródłową (np. USD, '?' – lista walut, 'q' – wyjście): ");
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

            context.Source = currency;
            context.TransitionTo(new EnterAmountState());
        }
    }
}
