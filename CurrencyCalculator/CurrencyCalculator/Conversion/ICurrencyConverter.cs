using CurrencyCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCalculator.Conversion
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, Currency from, Currency to);
    }
}
