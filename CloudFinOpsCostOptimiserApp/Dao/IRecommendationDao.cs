using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface IRecommendationDao
    {
        Recommendation GetRecommendationById(int recommendationId);
        List<Recommendation> GetAllRecommendations();
        int AddRecommendation(Recommendation recommendation);
        bool UpdateRecommendation(Recommendation recommendation);
    }
}
