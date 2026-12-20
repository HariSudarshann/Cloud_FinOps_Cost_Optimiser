using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Services;
using Moq;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    // Mocked DAOs and services, with a real BudgetService and CostService wired to them.
    // The real budget and BR3 logic runs against mocked data.
    public sealed class CostTestContext
    {
        public Mock<ICostDao> CostDao { get; } = new Mock<ICostDao>();
        public Mock<IReportDao> ReportDao { get; } = new Mock<IReportDao>();
        public Mock<IBudgetDao> BudgetDao { get; } = new Mock<IBudgetDao>();
        public Mock<IResourceService> ResourceService { get; } = new Mock<IResourceService>();
        public Mock<ITeamService> TeamService { get; } = new Mock<ITeamService>();

        public BudgetService Budgets { get; }
        public CostService Costs { get; }

        public CostTestContext()
        {
            Budgets = new BudgetService(BudgetDao.Object, ReportDao.Object, TeamService.Object);
            Costs = new CostService(CostDao.Object, ReportDao.Object, ResourceService.Object,
                                    TeamService.Object, Budgets);
        }

        // Resource 2 is tagged to team 1 (Payments). A March 2024 budget exists unless budgetExists is false.
        public void ArrangePaymentsTeam(decimal monthToDateBefore = 0m, decimal budgetAmount = 1000m,
                                        bool budgetExists = true)
        {
            ResourceService.Setup(s => s.GetResourceById(2)).Returns(TestData.MakeResource(2));
            ResourceService.Setup(s => s.GetTeamIdForResource(2)).Returns((int?)1);
            TeamService.Setup(s => s.GetTeamById(1)).Returns(TestData.MakeTeam(1, "Payments"));
            BudgetDao.Setup(d => d.GetBudgetByTeamAndMonth(1, TestData.March2024))
                     .Returns(budgetExists ? TestData.MakeBudget(1, 1, budgetAmount) : null);
            ReportDao.Setup(r => r.GetMonthToDateCostForTeam("Payments", TestData.March2024,
                                                             It.IsAny<System.DateTime>()))
                     .Returns(monthToDateBefore);
        }

        // Resource 5 has no team tag, so its costs go to Unallocated (BR2).
        public void ArrangeUntaggedResource()
        {
            ResourceService.Setup(s => s.GetResourceById(5)).Returns(TestData.MakeResource(5));
            ResourceService.Setup(s => s.GetTeamIdForResource(5)).Returns((int?)null);
        }
    }
}