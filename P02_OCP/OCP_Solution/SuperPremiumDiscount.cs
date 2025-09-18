namespace P02_OCP.OCP_Solution
{
    // Super Premium discount → Added later WITHOUT modifying existing code
    public class SuperPremiumDiscount : IDiscount
    {
        public double ApplyDiscount(double amount)
        {
            return amount - (amount * 0.30); // 30%
        }
    }
}
