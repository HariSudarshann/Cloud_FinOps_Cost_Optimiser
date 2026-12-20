using System;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using CloudFinOpsCostOptimiserApp.Services;
using Moq;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class CostServiceTests
    {
        private static readonly DateTime Day = new DateTime(2024, 3, 10);

        private CostTestContext _ctx;

        [SetUp]
        public void SetUp() => _ctx = new CostTestContext();

        public void Constructor_NullBudgetService_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new CostService(_ctx.CostDao.Object, _ctx.ReportDao.Object, _ctx.ResourceService.Object,
                                _ctx.TeamService.Object, null));

        public void Constructor_NullCostDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new CostService(null, _ctx.ReportDao.Object, _ctx.ResourceService.Object,
                                _ctx.TeamService.Object, _ctx.Budgets));

        public void AddCostRecord_UnknownResource_IsRejected()
        {
            _ctx.ResourceService.Setup(s => s.GetResourceById(999))
                                .Throws(new RecordNotFoundException("Resource", 999));

            Assert.Throws<RecordNotFoundException>(() => _ctx.Costs.AddCostRecord(999, Day, 10m, 10m));
        }

        public void AddCostRecord_DuplicateDay_IsRejectedAndNothingSaved()
        {
            _ctx.ArrangePaymentsTeam();
            _ctx.CostDao.Setup(d => d.CostRecordExists(2, Day)).Returns(true);

            Assert.Throws<DuplicateCostRecordException>(() => _ctx.Costs.AddCostRecord(2, Day, 100m, 50m));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()), Times.Never);
        }

        public void AddCostRecord_UntaggedResource_SavedUnderUnallocated()
        {
            _ctx.ArrangeUntaggedResource();

            BudgetStatus status = _ctx.Costs.AddCostRecord(5, Day, 64.20m, 4.50m);

            Assert.That(status.TeamName, Is.EqualTo("Unallocated"));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), null), Times.Once);
        }

        [Test]
        public void AddCostRecord_TeamWithoutBudget_SavesCostWithoutAlert()
        {
            _ctx.ArrangePaymentsTeam(budgetExists: false);

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 100m, 50m);

            Assert.That(status.TeamName, Is.EqualTo("Payments"));
            Assert.That(status.BudgetAmount, Is.EqualTo(0m));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), null), Times.Once);
        }

        public void AddCostRecord_BelowThreshold_SavesWithoutAlert()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 100m);

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 100m, 50m);

            Assert.That(status.ConsumedPct, Is.EqualTo(20m));
            Assert.That(status.AlertRaised, Is.False);
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), null), Times.Once);
        }

        public void AddCostRecord_CrossingThreshold_SavesAlertAndRaisesEvent()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 700m);
            Alert savedAlert = null;
            int events = 0;
            _ctx.CostDao.Setup(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()))
                        .Callback<DailyCostRecord, Alert>((r, a) => savedAlert = a);
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => events++;

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 200m, 40m);

            Assert.That(savedAlert, Is.Not.Null);
            Assert.That(events, Is.EqualTo(1));
            Assert.That(status.AlertRaised, Is.True);
        }

        public void AddCostRecord_AlertAlreadySaved_StatusStillShowsAlertRaised_NoEvent()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 900m);
            _ctx.BudgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);
            int events = 0;
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => events++;

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 50m, 40m);

            Assert.That(status.AlertRaised, Is.True);
            Assert.That(events, Is.EqualTo(0));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), null), Times.Once);
        }

        public void AddCostRecord_OverBudget_ReportsConsumedAbove100()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 1000m);
            _ctx.BudgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 250m, 40m);

            Assert.That(status.ConsumedPct, Is.EqualTo(125m));
        }

        public void AddCostRecord_SaveFails_EventIsNotRaised()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 700m);
            _ctx.CostDao.Setup(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()))
                        .Throws(new InvalidOperationException("database unavailable"));
            int events = 0;
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => events++;

            Assert.Throws<InvalidOperationException>(() => _ctx.Costs.AddCostRecord(2, Day, 200m, 40m));
            Assert.That(events, Is.EqualTo(0));
        }
    }
}