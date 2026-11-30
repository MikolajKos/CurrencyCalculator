namespace CurrencyCalculator.States
{
    public sealed class AskRepeatState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            Console.Write("Przeliczyć ponownie? (t/n): ");
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "t")
            {
                context.ResetSession();
                context.TransitionTo(new SelectSourceCurrencyState());
            }
            else if (input is null || input == "n")
            {
                context.Stop();
            }
            else
            {
                // Zostajemy w tym stanie – pętla Run() zada tylko to pytanie ponownie.
                Console.WriteLine("Wpisz 't' lub 'n'.");
            }
        }
    }
}
