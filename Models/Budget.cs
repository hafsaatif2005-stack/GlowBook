
using System;

namespace glowbook.Models
{
    public class Budget
    {
        public int BudgetId { get; set; }

        public DateTime BudgetMonth { get; set; }

        public decimal MonthlyLimit { get; set; }

        public decimal AmountSpent { get; set; }

        public decimal RemainingAmount
        {
            get { return MonthlyLimit - AmountSpent; }
        }

        public bool IsOverBudget
        {
            get { return AmountSpent > MonthlyLimit; }
        }
    }
}
