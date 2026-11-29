namespace ProductStore.TestWork
{
    public class PriceCalculator
    {
        public decimal ApplyDiscount(decimal price,int percent)
        {
            if (price < 0) // 0.00000001
                throw new ArgumentException("Price cant be negative");
            if (percent < 0 || percent > 100) // 0 to 100
                throw new ArgumentException("percent must be between 0 and 100");
            return price - price * percent / 100;
        }
    }
}
