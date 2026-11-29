using ProductStore.Models;

namespace ProductStore.TestWork
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; } = new ();

        public void Add(string name, decimal price, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be more than 0");
            var item = new CartItem()
            {
                Name = name,
                Price = price,
                Quantity = quantity
            };
            Items.Add(item);
        }
        public decimal GetTotal()
        {
            var total = 0m;
            foreach(var item in Items)
            {
                total += item.Price * item.Quantity;
            }
            return total;
        }
    }
}
