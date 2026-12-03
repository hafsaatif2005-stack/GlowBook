
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class RoutineTests
    {
        [TestMethod]
        public void Validate_ValidRoutine_ReturnsNoErrors()
        {
            Routine routine = new Routine
            {
                RoutineName = "Morning Routine",
                RoutineType = "Morning"
            };

            var errors = routine.Validate();

            Assert.AreEqual(0, errors.Count);
        }

        [TestMethod]
        public void Validate_EmptyRoutineName_ReturnsError()
        {
            Routine routine = new Routine
            {
                RoutineName = "",
                RoutineType = "Morning"
            };

            var errors = routine.Validate();

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void Validate_EmptyRoutineType_ReturnsError()
        {
            Routine routine = new Routine
            {
                RoutineName = "Morning Routine",
                RoutineType = ""
            };

            var errors = routine.Validate();

            Assert.IsTrue(errors.Count > 0);
        }
    }
}
