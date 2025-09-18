using P02_OCP.OCP_Problem;
using P02_OCP.OCP_Solution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_OCP
{
    public class Program
    {
        static void Main(string[] args)
        {
            // OCP Problem 
            //OCP_Problem_Main.OCP_Problem_MainMethod();

            // OCP Solution
            OCP_Solution_MainMethod();
        }

        public static void OCP_Solution_MainMethod()
        {
            List<InvoiceSolution> invoices = new List<InvoiceSolution>
            {
                new InvoiceSolution(new RegularDiscount()),
                new InvoiceSolution(new PremiumDiscount()),
                new InvoiceSolution(new SuperPremiumDiscount()) // Added later
            };

            double amount = 1000;

            Console.WriteLine($"Regular Customer: {invoices[0].GetFinalAmount(amount)}");
            Console.WriteLine($"Premium Customer: {invoices[1].GetFinalAmount(amount)}");
            Console.WriteLine($"Super Premium Customer: {invoices[2].GetFinalAmount(amount)}");
        }
    }
}
