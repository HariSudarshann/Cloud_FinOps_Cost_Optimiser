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
    public class BudgetServiceTests
    {
        private Mock<IBudgetDao> _budgetDao;
        private Mock<IReportDao> _reportDao;
        private Mock<ITeamService> _teamService;
        private BudgetService _service;

        [SetUp]
        public void SetUp()
        {
            _budgetDao = new Mock<IBudgetDao>();
            _reportDao = new Mock<IReportDao>();
            _teamService = new Mock<ITeamService>();
            _teamService.Setup(s => s.GetTeamById(1)).Returns(TestData.MakeTeam(1, "Payments"));
            _service = new BudgetService(_budgetDao.Object, _reportDao.Object, _teamService.Object);
        }

        public void Constructor_NullBudgetDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new BudgetService(null, _reportDao.Object, _teamService.Object));

        public void Constructor_NullReportDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new BudgetService(_budgetDao.Object, null, _teamService.Object));

        public void Constructor_NullTeamService_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new BudgetService(_budgetDao.Object, _reportDao.Object, null));

        // ----- FR4: define budget -----

        public void DefineBudget_NormalisesDateToFirstOfMonth()
        {
            Budget saved = null;
            _budgetDao.Setup(d => d.AddBudget(It.IsAny<Budget>()))
                      .Callback<Budget>(b => saved = b)
                      .Returns(5);

            int id = _service.DefineBudget(1, new DateTime(2024, 3, 17), 1000m);

            Assert.That(id, Is.EqualTo(5));
            Assert.That(saved.BudgetMonth, Is.EqualTo(TestData.March2024));
            Assert.That(saved.TeamId, Is.EqualTo(1));
        }

        [Test]
        public void DefineBudget_SecondBudgetForSameMonth_IsRejected()
        {
            _budgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024)).Returns(TestData.MakeBudget());

            Assert.Throws<DuplicateEntityException>(() => _service.DefineBudget(1, new DateTime(2024, 3, 5), 1000m));
            _budgetDao.Verify(d => d.AddBudget(It.IsAny<Budget>()), Times.Never);
        }

        public void DefineBudget_UnknownTeam_IsRejected()
        {
            _teamService.Setup(s => s.GetTeamById(9)).Throws(new RecordNotFoundException("Team", 9));
            Assert.Throws<RecordNotFoundException>(() => _service.DefineBudget(9, TestData.March2024, 1000m));
        }

        public void DefineBudget_ZeroAmount_IsRejectedByEntity()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.DefineBudget(1, TestData.March2024, 0m));
            _budgetDao.Verify(d => d.AddBudget(It.IsAny<Budget>()), Times.Never);
        }

        // ----- Lookups -----

        public void GetBudgetForTeamAndMonth_LooksUpFirstOfMonth()
        {
            _budgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024)).Returns(TestData.MakeBudget());

            Assert.That(_service.GetBudgetForTeamAndMonth(1, new DateTime(2024, 3, 25)), Is.Not.Null);
        }

        public void GetBudgetForTeamAndMonth_NoBudget_ReturnsNull()
        {
            _budgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024)).Returns((Budget)null);
            Assert.That(_service.GetBudgetForTeamAndMonth(1, TestData.March2024), Is.Null);
        }

        public void GetAllBudgets_ReturnsDaoRows()
        {
            _budgetDao.Setup(d => d.GetAllBudgets()).Returns(new List<Budget> { TestData.MakeBudget() });
            Assert.That(_service.GetAllBudgets(), Has.Count.EqualTo(1));
        }

        public void GetAllAlerts_ReturnsDaoRows()
        {
            _budgetDao.Setup(d => d.GetAllAlerts()).Returns(new List<Alert>());
            Assert.That(_service.GetAllAlerts(), Is.Empty);
        }

        public void AlertExists_DelegatesWith80PercentThreshold()
        {
            _budgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);
            Assert.That(_service.AlertExists(1), Is.True);
        }

        // ----- Status (FR4 calculation) -----

        public void GetBudgetStatus_UnknownTeam_IsRejected()
        {
            _teamService.Setup(s => s.GetTeamById(9)).Throws(new RecordNotFoundException("Team", 9));
            Assert.Throws<RecordNotFoundException>(() => _service.GetBudgetStatus(9, new DateTime(2024, 3, 10)));
        }

        [Test]
        public void GetBudgetStatus_NoBudgetDefined_ThrowsBudgetNotDefined()
        {
            _budgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024)).Returns((Budget)null);

            Assert.Throws<BudgetNotDefinedException>(() => _service.GetBudgetStatus(1, new DateTime(2024, 3, 10)));
        }

        [Test]
        public void GetBudgetStatus_ReturnsConsumedForecastAndAlertFlag()
        {
            _budgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024)).Returns(TestData.MakeBudget());
            _reportDao.Setup(r => r.GetMonthToDateCostForTeam("Payments", TestData.March2024, new DateTime(2024, 3, 10)))
                      .Returns(800m);
            _budgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);

            BudgetStatus status = _service.GetBudgetStatus(1, new DateTime(2024, 3, 10));

            Assert.That(status.ConsumedPct, Is.EqualTo(80m));
            Assert.That(status.ForecastMonthEnd, Is.EqualTo(2480m));   // 800 / 10 days * 31 days
            Assert.That(status.AlertRaised, Is.True);
        }

        public void BuildStatus_NullBudget_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                _service.BuildStatus("Payments", null, 100m, new DateTime(2024, 3, 10), false));

        // ----- BR3: alert creation -----

        public void CreateAlert_NullBudget_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => _service.CreateAlertIfThresholdCrossed(null, 100m));

        [Test]
        public void CreateAlert_BelowThreshold_ReturnsNull()
        {
            Assert.That(_service.CreateAlertIfThresholdCrossed(TestData.MakeBudget(), 799m), Is.Null);
        }

        [Test]
        public void CreateAlert_ExactlyAtThreshold_ReturnsAlert()
        {
            Alert alert = _service.CreateAlertIfThresholdCrossed(TestData.MakeBudget(), 800m);

            Assert.That(alert, Is.Not.Null);
            Assert.That(alert.ThresholdPct, Is.EqualTo(80m));
            Assert.That(alert.ConsumedPct, Is.EqualTo(80m));
            Assert.That(alert.BudgetId, Is.EqualTo(1));
        }

        [Test]
        public void CreateAlert_AlertAlreadySaved_ReturnsNull()
        {
            _budgetDao.Setup(d => d.AlertExists(1, 80m)).Returns(true);
            Assert.That(_service.CreateAlertIfThresholdCrossed(TestData.MakeBudget(), 950m), Is.Null);
        }

        // ----- Event -----

        public void RaiseBudgetThresholdCrossed_NullAlert_DoesNotRaiseEvent()
        {
            int events = 0;
            _service.BudgetThresholdCrossed += (s, e) => events++;

            _service.RaiseBudgetThresholdCrossed("Payments", TestData.MakeBudget(), null, 900m);

            Assert.That(events, Is.EqualTo(0));
        }

        public void RaiseBudgetThresholdCrossed_WithAlert_RaisesEventOnceWithDetails()
        {
            var alert = new Alert(0, 1, 80m, 90m, DateTime.Now);
            BudgetAlertEventArgs received = null;
            object sender = null;
            int events = 0;
            _service.BudgetThresholdCrossed += (s, e) => { events++; sender = s; received = e; };

            _service.RaiseBudgetThresholdCrossed("Payments", TestData.MakeBudget(), alert, 900m);

            Assert.That(events, Is.EqualTo(1));
            Assert.That(sender, Is.SameAs(_service));
            Assert.That(received.TeamName, Is.EqualTo("Payments"));
            Assert.That(received.ConsumedPct, Is.EqualTo(90m));
            Assert.That(received.BudgetAmount, Is.EqualTo(1000m));
            Assert.That(received.MonthToDate, Is.EqualTo(900m));
        }

        public void RaiseBudgetThresholdCrossed_NoSubscribers_DoesNotThrow()
        {
            var alert = new Alert(0, 1, 80m, 90m, DateTime.Now);
            Assert.DoesNotThrow(() =>
                _service.RaiseBudgetThresholdCrossed("Payments", TestData.MakeBudget(), alert, 900m));
        }

        public void RaiseBudgetThresholdCrossed_NullBudget_IsRejected()
        {
            var alert = new Alert(0, 1, 80m, 90m, DateTime.Now);
            Assert.Throws<ArgumentNullException>(() =>
                _service.RaiseBudgetThresholdCrossed("Payments", null, alert, 900m));
        }
    }
}