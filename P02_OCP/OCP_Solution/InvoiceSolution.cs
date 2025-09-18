namespace P02_OCP.OCP_Solution
{
    // Invoice class → Uses abstraction, not concrete types
    public class InvoiceSolution
    {
        private readonly IDiscount discount;

        public InvoiceSolution(IDiscount discount)
        {
            this.discount = discount;
        }

        public double GetFinalAmount(double amount)
        {
            return discount.ApplyDiscount(amount);
        }
    }
}
