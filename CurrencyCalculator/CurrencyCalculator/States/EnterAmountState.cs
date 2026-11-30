namespace CurrencyCalculator.States
{
    public sealed class EnterAmountState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            Console.Write($"Podaj kwotę w {context.Source?.Code} ('q' – wyjście): ");
            string? input = Console.ReadLine();

            if (input is null || input.Trim().ToLower() == "q")
            {
                context.Stop();
                return;
            }

            if (!context.AmountValidator.TryValidate(input, out decimal value, out string error))
            {
                Console.WriteLine(error);
                return;
            }

            context.Amount = value;
            context.TransitionTo(new SelectTargetCurrencyState());
        }
    }
}
