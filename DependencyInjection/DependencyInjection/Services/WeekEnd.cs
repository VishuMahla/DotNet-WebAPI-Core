namespace DependencyInjection.Services
{
    public class WeekEnd : IDiscount
    {
        public double DiscountAmount(double amount)
        {
            return amount * 0.2;
        }

        public double DiscountAmount2(double amount)
        {
            throw new NotImplementedException();
        }
    }
}
