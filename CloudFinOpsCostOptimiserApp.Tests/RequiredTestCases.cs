using System;
using System.Collections.Generic;
using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using CloudFinOpsCostOptimiserApp.Services;
using Moq;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class RequiredTestCases
    {
        private static readonly DateTime Day = new DateTime(2024, 3, 10);

        private CostTestContext _ctx;
        private Mock<IRecommendationDao> _recommendationDao;
        private Mock<IResourceService> _recommendationResources;
        private RecommendationService _recommendations;
        private ReportService _reports;

        [SetUp]
        public void SetUp()
        {
            _ctx = new CostTestContext();
            _recommendationDao = new Mock<IRecommendationDao>();
            _recommendationResources = new Mock<IResourceService>();
            _recommendations = new RecommendationService(_recommendationDao.Object, _recommendationResources.Object);
            _reports = new ReportService(_ctx.ReportDao.Object);
        }

        // ================= TC01: BR1, duplicate cost record =================

        [Test, Category("TC01")]
        public void TC01_BR1_CostForAnotherDay_IsAllowedAndSaved()
        {
            _ctx.ArrangePaymentsTeam();
            _ctx.CostDao.Setup(d => d.CostRecordExists(2, Day)).Returns(false);

            _ctx.Costs.AddCostRecord(2, Day, 100m, 60m);

            _ctx.CostDao.Verify(d => d.SaveCostRecord(
                It.Is<DailyCostRecord>(r => r.ResourceId == 2 && r.CostAmount == 100m), It.IsAny<Alert>()), Times.Once);
        }

        [Test, Category("TC01")]
        public void TC01_BR1_SecondCostForSameResourceAndDay_IsRejectedWithException()
        {
            _ctx.ArrangePaymentsTeam();
            _ctx.CostDao.Setup(d => d.CostRecordExists(2, Day)).Returns(true);

            Assert.Throws<DuplicateCostRecordException>(() => _ctx.Costs.AddCostRecord(2, Day, 100m, 60m));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()), Times.Never);
        }

        // ================= TC02: BR2, untagged resource goes to Unallocated =================

        [Test, Category("TC02")]
        public void TC02_BR2_UntaggedResource_IsAllowed_AndSavedUnderUnallocated()
        {
            _ctx.ArrangeUntaggedResource();

            BudgetStatus status = _ctx.Costs.AddCostRecord(5, Day, 64.20m, 4.50m);

            Assert.That(status.TeamName, Is.EqualTo("Unallocated"));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.Is<DailyCostRecord>(r => r.ResourceId == 5), null), Times.Once);
            _ctx.BudgetDao.Verify(d => d.GetBudgetByTeamAndMonth(It.IsAny<int>(), It.IsAny<DateTime>()), Times.Never);
        }

        [Test, Category("TC02")]
        public void TC02_BR2_TeamTagWithoutTeam_IsRejectedWithException()
        {
            // A 'team' tag with no team would leave its costs without an owner, so the tag itself is refused.
            Assert.Throws<ArgumentException>(() => new Tag(1, "team", "Payments", null));
        }

        // ================= TC03: BR3, one alert per threshold per budget =================

        [Test, Category("TC03")]
        public void TC03_BR3_FirstCrossingOf80Percent_SavesAlertAndRaisesEventOnce()
        {
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 700m);
            Alert savedAlert = null;
            int events = 0;
            _ctx.CostDao.Setup(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()))
                        .Callback<DailyCostRecord, Alert>((r, a) => savedAlert = a);
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => events++;

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 200m, 40m);

            Assert.That(savedAlert, Is.Not.Null);
            Assert.That(savedAlert.ConsumedPct, Is.EqualTo(90m));
            Assert.That(events, Is.EqualTo(1));
            Assert.That(status.AlertRaised, Is.True);
        }

        [Test, Category("TC03")]
        public void TC03_BR3_SecondCrossingInSameMonth_IsSuppressed_NoAlertAndNoEvent()
        {
            // BR3 suppresses the repeat quietly. A repeat notification is not a user error, and
            // rejecting it would also reject a valid cost record.
            _ctx.ArrangePaymentsTeam(monthToDateBefore: 900m);
            _ctx.BudgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);
            Alert savedAlert = null;
            int events = 0;
            _ctx.CostDao.Setup(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()))
                        .Callback<DailyCostRecord, Alert>((r, a) => savedAlert = a);
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => events++;

            BudgetStatus status = _ctx.Costs.AddCostRecord(2, Day, 100m, 40m);

            Assert.That(savedAlert, Is.Null);
            Assert.That(events, Is.EqualTo(0));
            Assert.That(status.AlertRaised, Is.True);
        }

        // ================= TC04: BR4, apply only after accept =================

        [Test, Category("TC04")]
        public void TC04_BR4_AcceptedRecommendation_CanBeApplied()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Accepted, estimated: 300m);
            _recommendationDao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _recommendations.ApplyRecommendation(1, 120m);

            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Applied));
            Assert.That(rec.RealisedSaving, Is.EqualTo(120m));
            _recommendationDao.Verify(d => d.UpdateRecommendation(rec), Times.Once);
        }

        [Test, Category("TC04")]
        public void TC04_BR4_OpenRecommendation_CannotBeApplied_ThrowsInvalidState()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open);
            _recommendationDao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            Assert.Throws<InvalidRecommendationStateException>(() => _recommendations.ApplyRecommendation(1, 120m));
            _recommendationDao.Verify(d => d.UpdateRecommendation(It.IsAny<Recommendation>()), Times.Never);
        }

        // ================= TC05: lifecycle and calculation with two sets of values =================

        [Test, Category("TC05")]
        public void TC05_Lifecycle_OpenToAcceptedToApplied_ChangesStatusAtEachStep()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open, estimated: 300m);
            _recommendationDao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _recommendations.AcceptRecommendation(1);
            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Accepted));

            _recommendations.ApplyRecommendation(1, 300m);
            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Applied));
            Assert.That(rec.RealisedSaving, Is.EqualTo(300m));
        }

        [Test, Category("TC05")]
        public void TC05_Lifecycle_OpenToRejected_CannotBeAcceptedAfterwards()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open);
            _recommendationDao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _recommendations.RejectRecommendation(1);
            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Rejected));

            Assert.Throws<InvalidRecommendationStateException>(() => _recommendations.AcceptRecommendation(1));
        }

        [TestCase(2025, 6, 10, 1000, 500, 50.00, 1500.00)]    // June has 30 days
        [TestCase(2024, 3, 15, 2000, 1200, 60.00, 2480.00)]   // March has 31 days
        [Category("TC05")]
        public void TC05_Calculation_ConsumedPercentAndForecast_TwoDataSets(
            int year, int month, int day, decimal budgetAmount, decimal monthToDate,
            decimal expectedConsumed, decimal expectedForecast)
        {
            var budget = new Budget(1, 1, new DateTime(year, month, 1), budgetAmount);

            BudgetStatus status = _ctx.Budgets.BuildStatus("Payments", budget, monthToDate,
                                                           new DateTime(year, month, day), true);

            Assert.That(status.ConsumedPct, Is.EqualTo(expectedConsumed));
            Assert.That(status.ForecastMonthEnd, Is.EqualTo(expectedForecast));
        }

        // ================= TC06: reports R1 to R3 =================

        [Test, Category("TC06")]
        public void TC06_R1_MonthToDatePerTeam_ReturnsSampleRows()
        {
            var sample = new List<TeamCostSummary>
            {
                new TeamCostSummary { TeamName = "Platform", MonthToDateCost = 938.25m },
                new TeamCostSummary { TeamName = "Data Science", MonthToDateCost = 633.90m }
            };
            _ctx.ReportDao.Setup(d => d.GetMonthToDateCostPerTeam(new DateTime(2024, 3, 1), new DateTime(2024, 3, 3)))
                          .Returns(sample);

            List<TeamCostSummary> rows = _reports.GetMonthToDateCostPerTeam(new DateTime(2024, 3, 3));

            Assert.That(rows, Has.Count.EqualTo(2));
            Assert.That(rows[0].TeamName, Is.EqualTo("Platform"));
            Assert.That(rows[0].MonthToDateCost, Is.EqualTo(938.25m));
        }

        [Test, Category("TC06")]
        public void TC06_R2_TopResources_RequestsTen_AndReturnsRankedRows()
        {
            var sample = new List<ResourceCostSummary>
            {
                new ResourceCostSummary { ResourceName = "platform-cluster", AccountName = "GCP-Platform",
                                          TeamName = "Platform", TotalCost = 938.25m, AvgUtilisationPct = 79.60m },
                new ResourceCostSummary { ResourceName = "ds-notebook-vm", AccountName = "Azure-Analytics",
                                          TeamName = "Data Science", TotalCost = 633.90m, AvgUtilisationPct = 44.73m }
            };
            _ctx.ReportDao.Setup(d => d.GetTopExpensiveResources(10)).Returns(sample);

            List<ResourceCostSummary> rows = _reports.GetTopExpensiveResources(10);

            Assert.That(rows[0].ResourceName, Is.EqualTo("platform-cluster"));
            Assert.That(rows[0].TotalCost, Is.GreaterThan(rows[1].TotalCost));
        }

        [Test, Category("TC06")]
        public void TC06_R3_SavingsIdentifiedVersusRealised_MatchesSampleData()
        {
            // Identified: 1500 + 600 + 2500 + 300 (Rejected 400 excluded) = 4900.
            // Realised:   1450 + 280 (Applied only) = 1730.
            _ctx.ReportDao.Setup(d => d.GetSavingsSummary())
                          .Returns(new SavingsSummary { SavingsIdentified = 4900m, SavingsRealised = 1730m });

            SavingsSummary summary = _reports.GetSavingsSummary();

            Assert.That(summary.SavingsIdentified, Is.EqualTo(4900m));
            Assert.That(summary.SavingsRealised, Is.EqualTo(1730m));
        }

        // ================= TC07: not-found IDs raise RecordNotFoundException =================

        [Test, Category("TC07")]
        public void TC07_UnknownResource_ForCostRecord_RaisesRecordNotFound()
        {
            _ctx.ResourceService.Setup(s => s.GetResourceById(999)).Throws(new RecordNotFoundException("Resource", 999));

            var ex = Assert.Throws<RecordNotFoundException>(() => _ctx.Costs.AddCostRecord(999, Day, 10m, 10m));
            Assert.That(ex.Message, Does.Contain("999"));
        }

        [Test, Category("TC07")]
        public void TC07_UnknownRecommendation_RaisesRecordNotFound()
        {
            _recommendationDao.Setup(d => d.GetRecommendationById(999)).Returns((Recommendation)null);

            Assert.Throws<RecordNotFoundException>(() => _recommendations.AcceptRecommendation(999));
        }

        [Test, Category("TC07")]
        public void TC07_UnknownTeam_ForBudget_RaisesRecordNotFound()
        {
            _ctx.TeamService.Setup(s => s.GetTeamById(99)).Throws(new RecordNotFoundException("Team", 99));

            Assert.Throws<RecordNotFoundException>(() => _ctx.Budgets.DefineBudget(99, Day, 1000m));
        }

        // ================= TC08: empty or invalid input is rejected =================

        [Test, Category("TC08")]
        public void TC08_EmptyAccountName_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new CloudAccount(1, "", "AWS", DateTime.Now));

        [Test, Category("TC08")]
        public void TC08_UtilisationAbove100_IsRejected_AndNothingIsSaved()
        {
            _ctx.ArrangePaymentsTeam();

            Assert.Throws<ArgumentOutOfRangeException>(() => _ctx.Costs.AddCostRecord(2, Day, 10m, 150m));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsAny<Alert>()), Times.Never);
        }

        [Test, Category("TC08")]
        public void TC08_ZeroBudgetAmount_IsRejected()
        {
            _ctx.TeamService.Setup(s => s.GetTeamById(1)).Returns(TestData.MakeTeam());

            Assert.Throws<ArgumentOutOfRangeException>(() => _ctx.Budgets.DefineBudget(1, Day, 0m));
            _ctx.BudgetDao.Verify(d => d.AddBudget(It.IsAny<Budget>()), Times.Never);
        }

        [Test, Category("TC08")]
        public void TC08_BlankRecommendationReason_IsRejected()
        {
            _recommendationResources.Setup(s => s.GetResourceById(2)).Returns(TestData.MakeResource(2));

            Assert.Throws<ArgumentException>(() => _recommendations.RaiseRecommendation(2, "   ", 100m));
        }

        // ================= Demo scenarios (section 5.2) =================

        [Test, Category("A1")]
        public void A1_DuplicateCostRejected_AndUntaggedCostShownUnderUnallocated()
        {
            _ctx.ArrangeUntaggedResource();
            _ctx.CostDao.SetupSequence(d => d.CostRecordExists(5, Day)).Returns(false).Returns(true);

            BudgetStatus first = _ctx.Costs.AddCostRecord(5, Day, 64.20m, 4.50m);

            Assert.That(first.TeamName, Is.EqualTo("Unallocated"));
            Assert.Throws<DuplicateCostRecordException>(() => _ctx.Costs.AddCostRecord(5, Day, 64.20m, 4.50m));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), null), Times.Once);
        }

        [Test, Category("A2")]
        public void A2_CrossingEightyPercent_RaisesExactlyOneAlert()
        {
            _ctx.ArrangePaymentsTeam();
            // First call: 700 before, 900 after (90%), alert created.
            // Second call: 900 before, 950 after, alert already saved, so BR3 suppresses it.
            _ctx.ReportDao.SetupSequence(d => d.GetMonthToDateCostForTeam("Payments", TestData.March2024, It.IsAny<DateTime>()))
                          .Returns(700m)
                          .Returns(900m);
            _ctx.BudgetDao.SetupSequence(d => d.AlertExists(1, 80m))
                          .Returns(false)
                          .Returns(true);
            int alertEvents = 0;
            _ctx.Budgets.BudgetThresholdCrossed += (s, e) => alertEvents++;

            _ctx.Costs.AddCostRecord(2, new DateTime(2024, 3, 10), 200m, 40m);
            _ctx.Costs.AddCostRecord(2, new DateTime(2024, 3, 11), 50m, 40m);

            Assert.That(alertEvents, Is.EqualTo(1));
            _ctx.CostDao.Verify(d => d.SaveCostRecord(It.IsAny<DailyCostRecord>(), It.IsNotNull<Alert>()), Times.Once);
        }

        [Test, Category("A2")]
        public void A2_AcceptedRecommendation_IsThenApplied()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open, estimated: 250m);
            _recommendationDao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _recommendations.AcceptRecommendation(1);
            _recommendations.ApplyRecommendation(1, 250m);

            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Applied));
        }
    }
}