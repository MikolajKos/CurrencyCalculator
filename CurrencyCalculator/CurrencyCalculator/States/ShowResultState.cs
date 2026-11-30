namespace CurrencyCalculator.States
{
    public sealed class ShowResultState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            decimal result = context.Converter.Convert(context.Amount, context.Source!, context.Target!);

            Console.WriteLine($"{context.Amount:N2} {context.Source!.Code} = {result:N2} {context.Target!.Code} " +
                  $"(tabela {context.Rates.Table.TableNumber})");

            context.TransitionTo(new AskRepeatState());
        }
    }
}
