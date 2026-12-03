
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class BudgetTests
    {
        [TestMethod]
        public void RemainingAmount_CalculatesCorrectly()
        {
            Budget budget = new Budget
            {
                MonthlyLimit = 500,
                AmountSpent = 200
            };

            Assert.AreEqual(300, budget.RemainingAmount);
        }

        [TestMethod]
        public void IsOverBudget_WhenSpendingExceedsLimit_ReturnsTrue()
        {
            Budget budget = new Budget
            {
                MonthlyLimit = 500,
                AmountSpent = 600
            };

            Assert.IsTrue(budget.IsOverBudget);
        }

        [TestMethod]
        public void IsOverBudget_WhenSpendingWithinLimit_ReturnsFalse()
        {
            Budget budget = new Budget
            {
                MonthlyLimit = 500,
                AmountSpent = 300
            };

            Assert.IsFalse(budget.IsOverBudget);
        }
    }
}
