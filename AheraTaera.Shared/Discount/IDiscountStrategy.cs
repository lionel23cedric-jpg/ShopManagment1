namespace AheraTaera.Shared.Discounts
{
    public interface IDiscountStrategy
    {
      
        int Apply(int subtotalCents, Domain.Customer? customer, DateTime when);
    }
}
