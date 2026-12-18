using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly IRecommendationDao _recommendationDao;
        private readonly IResourceService _resourceService;

        public RecommendationService() : this(new RecommendationDao(), new ResourceService()) { }

        public RecommendationService(IRecommendationDao recommendationDao, IResourceService resourceService)
        {
            _recommendationDao = recommendationDao ?? throw new ArgumentNullException(nameof(recommendationDao));
            _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
        }

        public int RaiseRecommendation(int resourceId, string reason, decimal estimatedSaving)
        {
            _resourceService.GetResourceById(resourceId);

            var recommendation = new Recommendation(0, resourceId, reason, RecommendationStatus.Open,
                                                    estimatedSaving, 0, DateTime.Now);
            return _recommendationDao.AddRecommendation(recommendation);
        }

        public Recommendation GetRecommendationById(int recommendationId) =>
            _recommendationDao.GetRecommendationById(recommendationId)
            ?? throw new RecordNotFoundException("Recommendation", recommendationId);

        public List<Recommendation> GetAllRecommendations() => _recommendationDao.GetAllRecommendations();

        public void AcceptRecommendation(int recommendationId)
        {
            Recommendation recommendation = GetRecommendationById(recommendationId);

            if (recommendation.Status != RecommendationStatus.Open)
                throw new InvalidRecommendationStateException(
                    $"Only Open recommendations can be accepted. This one is {recommendation.Status}.");

            recommendation.Status = RecommendationStatus.Accepted;
            _recommendationDao.UpdateRecommendation(recommendation);
        }

        public void RejectRecommendation(int recommendationId)
        {
            Recommendation recommendation = GetRecommendationById(recommendationId);

            if (recommendation.Status != RecommendationStatus.Open)
                throw new InvalidRecommendationStateException(
                    $"Only Open recommendations can be rejected. This one is {recommendation.Status}.");

            recommendation.Status = RecommendationStatus.Rejected;
            _recommendationDao.UpdateRecommendation(recommendation);
        }

        // BR4: a recommendation can only be applied after it has been accepted.
        public void ApplyRecommendation(int recommendationId, decimal realisedSaving)
        {
            Recommendation recommendation = GetRecommendationById(recommendationId);

            if (recommendation.Status != RecommendationStatus.Accepted)
                throw new InvalidRecommendationStateException(
                    $"Only Accepted recommendations can be applied. This one is {recommendation.Status}.");

            recommendation.Status = RecommendationStatus.Applied;
            recommendation.RealisedSaving = realisedSaving;   // entity rules check the value
            _recommendationDao.UpdateRecommendation(recommendation);
        }
    }
}
