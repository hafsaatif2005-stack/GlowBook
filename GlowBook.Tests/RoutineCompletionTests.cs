
using System;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class RoutineCompletionTests
    {
        [TestMethod]
        public void RoutineCompletion_CanStoreCompletionDetails()
        {
            RoutineCompletion completion = new RoutineCompletion
            {
                CompletionId = 1,
                StepId = 5,
                CompletionDate = DateTime.Today,
                IsCompleted = true
            };

            Assert.AreEqual(1, completion.CompletionId);
            Assert.AreEqual(5, completion.StepId);
            Assert.AreEqual(DateTime.Today, completion.CompletionDate);
            Assert.IsTrue(completion.IsCompleted);
        }

        [TestMethod]
        public void RoutineCompletion_DefaultIsCompletedIsFalse()
        {
            RoutineCompletion completion = new RoutineCompletion();

            Assert.IsFalse(completion.IsCompleted);
        }
    }
}
