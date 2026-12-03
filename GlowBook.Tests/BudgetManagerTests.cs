
using System;
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class BudgetManagerTests
    {
        private BudgetManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new BudgetManager();
        }

        [TestMethod]
        public void AddBudget_ValidBudget_ReturnsTrue()
        {
            Budget budget = new Budget
            {
                BudgetId = 1,
                BudgetMonth = DateTime.Today,
                MonthlyLimit = 500,
                AmountSpent = 0
            };

            bool result = manager.AddBudget(budget);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Budgets.Count);
        }

        [TestMethod]
        public void AddBudget_NegativeLimit_ReturnsFalse()
        {
            Budget budget = new Budget
            {
                BudgetId = 1,
                MonthlyLimit = -100
            };

            bool result = manager.AddBudget(budget);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UpdateSpending_ValidAmount_UpdatesBudget()
        {
            Budget budget = new Budget
            {
                BudgetId = 1,
                MonthlyLimit = 500,
                AmountSpent = 0
            };

            manager.AddBudget(budget);

            bool result = manager.UpdateSpending(1, 150);

            Assert.IsTrue(result);
            Assert.AreEqual(150, budget.AmountSpent);
        }

        [TestMethod]
        public void GetRemainingBudget_ReturnsCorrectAmount()
        {
            Budget budget = new Budget
            {
                BudgetId = 1,
                MonthlyLimit = 500,
                AmountSpent = 150
            };

            manager.AddBudget(budget);

            decimal remaining = manager.GetRemainingBudget(1);

            Assert.AreEqual(350m, remaining);
        }

        [TestMethod]
        public void IsOverBudget_WhenSpendingExceedsLimit_ReturnsTrue()
        {
            Budget budget = new Budget
            {
                BudgetId = 1,
                MonthlyLimit = 500,
                AmountSpent = 600
            };

            manager.AddBudget(budget);

            Assert.IsTrue(manager.IsOverBudget(1));
        }
    }
}
