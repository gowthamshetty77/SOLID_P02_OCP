namespace P02_OCP.OCP_Solution
{
    // Regular customer discount → Single responsibility
    public class RegularDiscount : IDiscount
    {
        public double ApplyDiscount(double amount)
        {
            return amount - (amount * 0.10); // 10%
        }
    }
}
