namespace P02_OCP.OCP_Solution
{
    // Premium customer discount
    public class PremiumDiscount : IDiscount
    {
        public double ApplyDiscount(double amount)
        {
            return amount - (amount * 0.20); // 20%
        }
    }
}
