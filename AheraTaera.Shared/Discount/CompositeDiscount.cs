using System.Collections.Generic;
using AheraTaera.Domain;

namespace AheraTaera.Shared.Discounts
{
    public class CompositeDiscount : IDiscountStrategy
    {
        private readonly IDiscountStrategy[] _discounts;

        public CompositeDiscount(params IDiscountStrategy[] discounts)
        {
            _discounts = discounts;
        }

        public int Apply(int subtotalCents, Customer? customer, DateTime now)
        {
            int totalDiscount = 0;
            foreach (var d in _discounts)
            {
                totalDiscount += d.Apply(subtotalCents, customer, now);
            }
            return totalDiscount;
        }
    }
}
