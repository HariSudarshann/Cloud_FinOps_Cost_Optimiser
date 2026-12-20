using System;
using CloudFinOpsCostOptimiserApp.Entity;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class EntityRuleTests
    {
        private static readonly string TooLong = new string('x', 101);

        // ----- CloudAccount -----

        public void CloudAccount_EmptyName_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new CloudAccount(1, "   ", "AWS", DateTime.Now));

        public void CloudAccount_NameLongerThan100_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new CloudAccount(1, TooLong, "AWS", DateTime.Now));

        public void CloudAccount_UnsupportedProvider_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new CloudAccount(1, "Acc", "Oracle", DateTime.Now));

        public void CloudAccount_NegativeId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new CloudAccount(-1, "Acc", "AWS", DateTime.Now));

        public void CloudAccount_NameIsTrimmed()
        {
            var account = new CloudAccount(1, "  AWS-Prod  ", "GCP", DateTime.Now);
            Assert.That(account.AccountName, Is.EqualTo("AWS-Prod"));
        }

        // ----- Team -----

        public void Team_EmptyName_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Team(1, "", "Owner"));

        public void Team_OwnerLongerThan100_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Team(1, "Payments", TooLong));

        public void Team_NegativeId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Team(-1, "Payments", "Owner"));

        // ----- Tag (context rule: a 'team' tag must have a team) -----

        public void Tag_TeamKeyWithoutTeam_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Tag(1, "team", "Payments", null));

        public void Tag_EnvKeyWithoutTeam_IsAllowed()
        {
            var tag = new Tag(1, "env", "prod", null);
            Assert.That(tag.TeamId, Is.Null);
        }

        public void Tag_ZeroTeamId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Tag(1, "team", "Payments", 0));

        public void Tag_EmptyKey_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Tag(1, " ", "value", null));

        public void Tag_EmptyValue_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Tag(1, "env", " ", null));

        public void Tag_KeyIsStoredInLowerCase()
        {
            var tag = new Tag(1, "TEAM", "Payments", 1);
            Assert.That(tag.TagKey, Is.EqualTo("team"));
        }

        // ----- Resource -----

        public void Resource_ZeroAccountId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Resource(1, 0, "i-1", "vm", "EC2 instance"));

        public void Resource_EmptyProviderId_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Resource(1, 1, " ", "vm", "EC2 instance"));

        public void Resource_EmptyName_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Resource(1, 1, "i-1", " ", "EC2 instance"));

        public void Resource_EmptyType_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Resource(1, 1, "i-1", "vm", " "));

        public void Resource_NegativeId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Resource(-1, 1, "i-1", "vm", "EC2 instance"));

        // ----- DailyCostRecord -----

        public void DailyCostRecord_FutureDate_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(1, 2, DateTime.Today.AddDays(1), 10m, 50m));

        public void DailyCostRecord_NegativeCost_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(1, 2, new DateTime(2024, 3, 1), -1m, 50m));

        public void DailyCostRecord_UtilisationAbove100_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(1, 2, new DateTime(2024, 3, 1), 10m, 101m));

        public void DailyCostRecord_UtilisationBelowZero_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(1, 2, new DateTime(2024, 3, 1), 10m, -1m));

        public void DailyCostRecord_ZeroResourceId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(1, 0, new DateTime(2024, 3, 1), 10m, 50m));

        public void DailyCostRecord_NegativeRecordId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DailyCostRecord(-1, 2, new DateTime(2024, 3, 1), 10m, 50m));

        public void DailyCostRecord_DateIsStoredWithoutTime()
        {
            var record = new DailyCostRecord(1, 2, new DateTime(2024, 3, 1, 15, 30, 0), 10m, 50m);
            Assert.That(record.RecordDate, Is.EqualTo(new DateTime(2024, 3, 1)));
        }

        // ----- Budget -----

        public void Budget_MonthNotFirstDay_IsRejected() =>
            Assert.Throws<ArgumentException>(() => new Budget(1, 1, new DateTime(2024, 3, 2), 1000m));

        public void Budget_ZeroAmount_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Budget(1, 1, new DateTime(2024, 3, 1), 0m));

        public void Budget_ZeroTeamId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Budget(1, 0, new DateTime(2024, 3, 1), 100m));

        public void Budget_NegativeId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Budget(-1, 1, new DateTime(2024, 3, 1), 100m));

        public void Budget_ValidValues_AreStored()
        {
            var budget = new Budget(3, 2, new DateTime(2024, 3, 1), 750m);
            Assert.That(budget.BudgetId, Is.EqualTo(3));
            Assert.That(budget.TeamId, Is.EqualTo(2));
            Assert.That(budget.Amount, Is.EqualTo(750m));
        }

        // ----- Alert -----

        public void Alert_ZeroThreshold_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(1, 1, 0m, 10m, DateTime.Now));

        public void Alert_ThresholdAbove100_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(1, 1, 101m, 101m, DateTime.Now));

        public void Alert_ConsumedBelowThreshold_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(1, 1, 80m, 50m, DateTime.Now));

        public void Alert_NegativeConsumed_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(1, 1, 80m, -1m, DateTime.Now));

        public void Alert_NegativeBudgetId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(1, 0, 80m, 90m, DateTime.Now));

        public void Alert_NegativeAlertId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Alert(-1, 1, 80m, 90m, DateTime.Now));

        // ----- Recommendation -----

        public void Recommendation_BlankReason_IsRejected() =>
            Assert.Throws<ArgumentException>(() =>
                new Recommendation(1, 2, " ", RecommendationStatus.Open, 100m, 0m, DateTime.Now));

        public void Recommendation_ReasonLongerThan255_IsRejected() =>
            Assert.Throws<ArgumentException>(() =>
                new Recommendation(1, 2, new string('r', 256), RecommendationStatus.Open, 100m, 0m, DateTime.Now));

        public void Recommendation_UnknownStatus_IsRejected() =>
            Assert.Throws<ArgumentException>(() =>
                new Recommendation(1, 2, "reason", (RecommendationStatus)99, 100m, 0m, DateTime.Now));

        public void Recommendation_NegativeEstimate_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Recommendation(1, 2, "reason", RecommendationStatus.Open, -1m, 0m, DateTime.Now));

        public void Recommendation_NegativeRealised_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Recommendation(1, 2, "reason", RecommendationStatus.Applied, 100m, -1m, DateTime.Now));

        public void Recommendation_RealisedAboveEstimate_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Recommendation(1, 2, "reason", RecommendationStatus.Applied, 100m, 150m, DateTime.Now));

        public void Recommendation_RealisedSavingBeforeApply_IsRejected() =>
            Assert.Throws<ArgumentException>(() =>
                new Recommendation(1, 2, "reason", RecommendationStatus.Accepted, 300m, 50m, DateTime.Now));

        public void Recommendation_RealisedSavingAfterApply_IsAllowed()
        {
            var rec = new Recommendation(1, 2, "reason", RecommendationStatus.Applied, 300m, 120m, DateTime.Now);
            Assert.That(rec.RealisedSaving, Is.EqualTo(120m));
        }

        public void Recommendation_ZeroResourceId_IsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Recommendation(1, 0, "reason", RecommendationStatus.Open, 100m, 0m, DateTime.Now));

        // ----- BudgetAlertEventArgs -----

        public void BudgetAlertEventArgs_EmptyTeamName_IsRejected() =>
            Assert.Throws<ArgumentException>(() =>
                new BudgetAlertEventArgs(" ", 1, 80m, 90m, 1000m, 900m, DateTime.Now));

        public void BudgetAlertEventArgs_KeepsValues()
        {
            var args = new BudgetAlertEventArgs("Payments", 1, 80m, 90m, 1000m, 900m, new DateTime(2024, 3, 10));
            Assert.That(args.TeamName, Is.EqualTo("Payments"));
            Assert.That(args.ConsumedPct, Is.EqualTo(90m));
            Assert.That(args.MonthToDate, Is.EqualTo(900m));
        }
    }
}