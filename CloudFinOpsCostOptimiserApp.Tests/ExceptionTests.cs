using System;
using CloudFinOpsCostOptimiserApp.Exceptions;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class ExceptionTests
    {
        public void FinOpsException_KeepsMessage()
        {
            var ex = new FinOpsException("something failed");
            Assert.That(ex.Message, Is.EqualTo("something failed"));
        }

        public void FinOpsException_KeepsInnerException()
        {
            var inner = new InvalidOperationException("db down");
            var ex = new FinOpsException("wrapper", inner);
            Assert.That(ex.InnerException, Is.SameAs(inner));
        }

        public void RecordNotFoundException_IsFinOpsException_WithEntityAndId()
        {
            var ex = new RecordNotFoundException("Team", 42);
            Assert.That(ex, Is.InstanceOf<FinOpsException>());
            Assert.That(ex.Message, Is.EqualTo("Team with ID 42 was not found."));
        }

        public void DuplicateEntityException_KeepsMessage()
        {
            var ex = new DuplicateEntityException("already exists");
            Assert.That(ex, Is.InstanceOf<FinOpsException>());
            Assert.That(ex.Message, Is.EqualTo("already exists"));
        }

        public void DuplicateCostRecordException_MessageContainsResourceAndDate()
        {
            var ex = new DuplicateCostRecordException(2, new DateTime(2024, 3, 10));
            Assert.That(ex, Is.InstanceOf<FinOpsException>());
            Assert.That(ex.Message, Does.Contain("resource 2").And.Contain("2024-03-10"));
        }

        public void BudgetNotDefinedException_MessageContainsTeamAndMonth()
        {
            var ex = new BudgetNotDefinedException(3, new DateTime(2024, 3, 1));
            Assert.That(ex, Is.InstanceOf<FinOpsException>());
            Assert.That(ex.Message, Does.Contain("team 3").And.Contain("2024"));
        }

        public void InvalidRecommendationStateException_KeepsMessage()
        {
            var ex = new InvalidRecommendationStateException("Only Open recommendations can be accepted.");
            Assert.That(ex, Is.InstanceOf<FinOpsException>());
            Assert.That(ex.Message, Does.Contain("Open"));
        }
    }
}