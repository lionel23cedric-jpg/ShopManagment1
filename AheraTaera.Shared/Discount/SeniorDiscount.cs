using AheraTaera.Domain;

namespace AheraTaera.Shared.Discounts
    {
        public class SeniorDiscount : IDiscountStrategy
        {
            public int Apply(int subtotalCents, Customer? customer, DateTime now)
            {
                if (customer != null && customer.Age > 60)
                {
                    return (int)(subtotalCents * 0.10); // 10%
                }
                return 0; 
            }
        }
    }

