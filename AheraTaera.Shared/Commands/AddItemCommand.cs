using AheraTaera.Domain;
using AheraTaera.Infrastructure.Services;

namespace AheraTaera.Shared.Commands
{
    public class AddItemCommand : ICommand
    {
        private readonly CartService _cart;
        private readonly Product _product;
        private readonly int _qty;

        public AddItemCommand(CartService cart, Product product, int qty)
        {
            _cart = cart;
            _product = product;
            _qty = qty;
        }

        public void Execute() => _cart.Add(_product, _qty);

        public void Undo() => _cart.Remove(_product);
    }
}
