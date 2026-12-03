
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class BudgetManager
    {
        private readonly List<Budget> budgets =
            new List<Budget>();

        public IReadOnlyList<Budget> Budgets
        {
            get { return budgets.AsReadOnly(); }
        }

        public bool AddBudget(Budget budget)
        {
            if (budget == null || budget.MonthlyLimit < 0)
                return false;

            budgets.Add(budget);
            return true;
        }

        public Budget GetBudget(int budgetId)
        {
            return budgets.FirstOrDefault(
                b => b.BudgetId == budgetId);
        }

        public bool UpdateSpending(int budgetId, decimal amount)
        {
            Budget budget = GetBudget(budgetId);

            if (budget == null || amount < 0)
                return false;

            budget.AmountSpent += amount;
            return true;
        }

        public decimal GetRemainingBudget(int budgetId)
        {
            Budget budget = GetBudget(budgetId);

            return budget == null
                ? 0
                : budget.RemainingAmount;
        }

        public bool IsOverBudget(int budgetId)
        {
            Budget budget = GetBudget(budgetId);

            return budget != null && budget.IsOverBudget;
        }
    }
}
