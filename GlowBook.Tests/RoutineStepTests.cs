
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class RoutineStepTests
    {
        [TestMethod]
        public void RoutineStep_CanStoreStepDetails()
        {
            RoutineStep step = new RoutineStep
            {
                StepId = 1,
                RoutineId = 1,
                StepNumber = 1,
                StepName = "Cleanse Face",
                ProductName = "CeraVe Cleanser",
                Category = "Cleanser",
                Instructions = "Apply gently and rinse."
            };

            Assert.AreEqual(1, step.StepId);
            Assert.AreEqual("Cleanse Face", step.StepName);
            Assert.AreEqual("CeraVe Cleanser", step.ProductName);
        }

        [TestMethod]
        public void RoutineStep_IsCompleted_DefaultsToFalse()
        {
            RoutineStep step = new RoutineStep();

            Assert.IsFalse(step.IsCompleted);
        }

        [TestMethod]
        public void RoutineStep_IsCompleted_CanBeUpdated()
        {
            RoutineStep step = new RoutineStep
            {
                IsCompleted = true
            };

            Assert.IsTrue(step.IsCompleted);
        }
    }
}
