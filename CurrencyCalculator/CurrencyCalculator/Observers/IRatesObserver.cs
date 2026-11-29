using CurrencyCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCalculator.Observers
{
    public interface IRatesObserver
    {
        void Update(ExchangeRateTable table);
    }
}
