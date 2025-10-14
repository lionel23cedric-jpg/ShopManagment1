using AheraTaera.Domain;

namespace AheraTaera.Shared.Discounts
{
    public class CityDiscount : IDiscountStrategy
    {
        private readonly string _city;
        public CityDiscount(string city) { _city = city; }

        public int Apply(int subtotalCents, Customer? customer, DateTime now)
        {
            if (!string.IsNullOrEmpty(_city) &&
                (_city.Equals("Auckland", StringComparison.OrdinalIgnoreCase) ||
                 _city.Equals("Wellington", StringComparison.OrdinalIgnoreCase)))
            {
                return (int)(subtotalCents * 0.01); 
            }
            return 0;
        }
    }
}
