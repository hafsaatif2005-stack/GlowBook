
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class RoutineManagerTests
    {
        private RoutineManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new RoutineManager();
        }

        [TestMethod]
        public void AddRoutine_ValidRoutine_ReturnsTrue()
        {
            Routine routine = new Routine
            {
                RoutineId = 1,
                RoutineName = "Morning Routine",
                RoutineType = "Morning"
            };

            bool result = manager.AddRoutine(routine);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Routines.Count);
        }

        [TestMethod]
        public void AddStep_ValidStep_ReturnsTrue()
        {
            Routine routine = new Routine
            {
                RoutineId = 1,
                RoutineName = "Morning Routine",
                RoutineType = "Morning"
            };

            manager.AddRoutine(routine);

            RoutineStep step = new RoutineStep
            {
                RoutineId = 1,
                StepNumber = 1,
                StepName = "Cleanse",
                ProductName = "CeraVe Cleanser"
            };

            bool result = manager.AddStep(step);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Steps.Count);
        }
    }
}
