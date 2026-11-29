namespace CurrencyCalculator.Observers
{
    public interface IRatesSubject
    {
        void Attach(IRatesObserver observer);
        void Detach(IRatesObserver observer);
        void Notify();
    }
}
