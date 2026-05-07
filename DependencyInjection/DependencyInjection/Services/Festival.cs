namespace DependencyInjection.Services
{
    public class Festival : IDiscount
    {
        double discount = 0;
        public double DiscountAmount(double amount)
        {
            discount = (amount * 0.5);
            return discount;
        }

        public double DiscountAmount2(double amount)
        {
            return (discount + amount);
        }
    }
}
