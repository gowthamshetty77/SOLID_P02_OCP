using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_OCP.OCP_Solution
{
    // Abstraction → Open for extension
    public interface IDiscount
    {
        double ApplyDiscount(double amount);
    }
}
