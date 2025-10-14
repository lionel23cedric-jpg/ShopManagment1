using AheraTaera.Domain;

namespace AheraTaera.Shared.Discounts
{
    public class WeekendDiscount : IDiscountStrategy
    {
        public int Apply(int subtotalCents, Customer? customer, DateTime now)
        {
            if (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
            {
                return (int)(subtotalCents * 0.02); // 2%
            }
            return 0;
        }
    }
}
