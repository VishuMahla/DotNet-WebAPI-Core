namespace DependencyInjection.Services
{
    public class WeekDays : IDiscount
    {
        public double DiscountAmount(double amount)
        {
            return 0;
        }

        public double DiscountAmount2(double amount)
        {
            throw new NotImplementedException();
        }
    }

}
