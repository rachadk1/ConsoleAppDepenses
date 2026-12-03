using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDepenses.Events
{
    public class BudgetDepasseEventArgs : EventArgs
    {
        public double BudgetMaximal { get; }
        public double TotalDepenses { get; }
        public double MontantDepassement { get; }

        public BudgetDepasseEventArgs(double budgetMaximal,
                                     double totalDepenses)
        {
            BudgetMaximal = budgetMaximal;
            TotalDepenses = totalDepenses;
            MontantDepassement = totalDepenses - budgetMaximal;
        }
    }
}
