using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCalculator.States
{
    public class ShowResultState : IConverterState
    {
        public void Handle(ConverterContext context)
        {
            decimal result = context.Converter.Convert(context.Amount, context.Source!, context.Target!);

            Console.WriteLine($"{context.Amount:N2} {context.Source!.Code} = {result:N2} {context.Target!.Code} " +
                  $"(tabela {context.Rates.Table.TableNumber})");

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
                Console.WriteLine("Wpisz 't' lub 'n'.");
            }
        }
    }
}
