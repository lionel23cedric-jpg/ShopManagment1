using System.Collections.Generic;
using System.Linq;
using AheraTaera.Domain;
using AheraTaera.Infrastructure.Services;
namespace AheraTaera.Infrastructure.Services
{
    public class CartItem
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public int LineTotalCents => Product.PriceCents * Quantity;
    }

    public class CartService
    {
        private static CartService? _inst;
        public static CartService Instance => _inst ??= new CartService();
        private readonly List<CartItem> _items = new();

        public IEnumerable<CartItem> GetItems() => _items.Select(i => new CartItem { Product = i.Product, Quantity = i.Quantity });

        public void Add(Product p, int qty)
        {
            var ex = _items.FirstOrDefault(x => x.Product.ProductId == p.ProductId);
            if (ex == null) _items.Add(new CartItem { Product = p, Quantity = qty });
            else ex.Quantity += qty;
        }

        public void Remove(Product p)
        {
            var ex = _items.FirstOrDefault(x => x.Product.ProductId == p.ProductId);
            if (ex != null) _items.Remove(ex);
        }

        public void Clear() => _items.Clear();

        public int SubtotalCents => _items.Sum(i => i.LineTotalCents);
    }
}
