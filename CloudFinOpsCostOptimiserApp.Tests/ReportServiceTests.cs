using System;
using System.Collections.Generic;
using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Services;
using Moq;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class ReportServiceTests
    {
        private Mock<IReportDao> _dao;
        private ReportService _service;

        [SetUp]
        public void SetUp()
        {
            _dao = new Mock<IReportDao>();
            _service = new ReportService(_dao.Object);
        }

        public void Constructor_NullDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => new ReportService(null));

        public void GetMonthToDateCostPerTeam_UsesFirstOfMonth()
        {
            var sample = new List<TeamCostSummary> { new TeamCostSummary { TeamName = "Platform", MonthToDateCost = 938.25m } };
            _dao.Setup(d => d.GetMonthToDateCostPerTeam(new DateTime(2024, 3, 1), new DateTime(2024, 3, 3)))
                .Returns(sample);

            List<TeamCostSummary> rows = _service.GetMonthToDateCostPerTeam(new DateTime(2024, 3, 3));

            Assert.That(rows, Has.Count.EqualTo(1));
            Assert.That(rows[0].MonthToDateCost, Is.EqualTo(938.25m));
        }

        public void GetTopExpensiveResources_ZeroOrNegativeCount_IsRejected(int top) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.GetTopExpensiveResources(top));

        public void GetTopExpensiveResources_PassesCountToDao()
        {
            _dao.Setup(d => d.GetTopExpensiveResources(5)).Returns(new List<ResourceCostSummary>());

            _service.GetTopExpensiveResources(5);

            _dao.Verify(d => d.GetTopExpensiveResources(5), Times.Once);
        }

        public void GetSavingsSummary_ReturnsDaoValue()
        {
            _dao.Setup(d => d.GetSavingsSummary())
                .Returns(new SavingsSummary { SavingsIdentified = 4900m, SavingsRealised = 1730m });

            SavingsSummary summary = _service.GetSavingsSummary();

            Assert.That(summary.SavingsIdentified, Is.EqualTo(4900m));
            Assert.That(summary.SavingsRealised, Is.EqualTo(1730m));
        }
    }
}