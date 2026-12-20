using System;
using CloudFinOpsCostOptimiserApp.Entity;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    // Builds valid entities. Dates are fixed in the past so no test depends on today's date.
    public static class TestData
    {
        public static readonly DateTime March2024 = new DateTime(2024, 3, 1);

        public static CloudAccount MakeAccount(int id = 1) =>
            new CloudAccount(id, "AWS-Prod", "AWS", new DateTime(2024, 1, 1));

        public static Team MakeTeam(int id = 1, string name = "Payments") =>
            new Team(id, name, "Asha Rao");

        public static Resource MakeResource(int id = 2) =>
            new Resource(id, 1, "i-" + id, "resource-" + id, "EC2 instance");

        public static Tag TeamTag(int id = 1, int teamId = 1) =>
            new Tag(id, "team", "Payments", teamId);

        public static Budget MakeBudget(int id = 1, int teamId = 1, decimal amount = 1000m) =>
            new Budget(id, teamId, March2024, amount);

        public static Recommendation MakeRecommendation(int id = 1,
                                                        RecommendationStatus status = RecommendationStatus.Open,
                                                        decimal estimated = 300m,
                                                        decimal realised = 0m) =>
            new Recommendation(id, 2, "Right-size instance", status, estimated, realised, new DateTime(2024, 3, 2));
    }
}