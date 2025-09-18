using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_OCP.OCP_Problem
{
    public class InvoiceProblem
    {
        public double GetDiscount(string customerType, double amount)
        {
            if (customerType == "Regular")
            {
                return amount - (amount * 0.10); // 10% discount
            }
            else if (customerType == "Premium")
            {
                return amount - (amount * 0.20); // 20% discount
            }
            else
            {
                return amount; // No discount
            }
        }
    }
}
