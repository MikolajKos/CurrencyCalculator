namespace CurrencyCalculator.States
{
    public interface IConverterState
    {
        void Handle(ConverterContext context);
    }
}
