using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface IRecommendationService
    {
        int RaiseRecommendation(int resourceId, string reason, decimal estimatedSaving);  // FR5, status Open
        Recommendation GetRecommendationById(int recommendationId);
        List<Recommendation> GetAllRecommendations();
        void AcceptRecommendation(int recommendationId);                                  // Open -> Accepted
        void RejectRecommendation(int recommendationId);                                  // Open -> Rejected
        void ApplyRecommendation(int recommendationId, decimal realisedSaving);
    }
}
