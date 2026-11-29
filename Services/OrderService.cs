using ProductStore.TestWork;

namespace ProductStore.Services
{
    public class OrderService(IEmailService email)
    {
        public async Task<bool> CheckOutAsync(ShoppingCart cart , string customerEmail)
        {
            if (cart.Items.Count == 0)
                return false;
            var total = cart.GetTotal();
            await email.SendAsync(customerEmail, "Order Received");
            return true;
        }
    }
}
