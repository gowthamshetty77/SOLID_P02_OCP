using System;

namespace P02_OCP.OCP_Problem
{
    public class  OCP_Problem_Main
    {
        public static void OCP_Problem_MainMethod()
        {
            InvoiceProblem invoiceProblem = new InvoiceProblem();

            Console.WriteLine($"Regular Customer: {invoiceProblem.GetDiscount("Regular", 1000)}");
            Console.WriteLine($"Premium Customer: {invoiceProblem.GetDiscount("Premium", 1000)}");

            // Now, if we want to add a "Super Premium" customer with 30% discount,
            // we must MODIFY the existing GetDiscount() method
        }
    }
}
