using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class RecommendationDao : IRecommendationDao
    {
        private const string Columns =
            "recommendation_id, resource_id, reason, status, estimated_saving, realised_saving, created_at";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public RecommendationDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Recommendation GetRecommendationById(int recommendationId) =>
            db.Query($"SELECT {Columns} FROM recommendation WHERE recommendation_id = @Id",
                     MapRecommendation, new SqlParameter("@Id", recommendationId)).FirstOrDefault();

        public List<Recommendation> GetAllRecommendations() =>
            db.Query($"SELECT {Columns} FROM recommendation ORDER BY recommendation_id", MapRecommendation);

        public int AddRecommendation(Recommendation recommendation) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO recommendation (resource_id, reason, status, estimated_saving, realised_saving) " +
                "VALUES (@ResourceId, @Reason, @Status, @Estimated, @Realised); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@ResourceId", recommendation.ResourceId),
                new SqlParameter("@Reason", recommendation.Reason),
                new SqlParameter("@Status", recommendation.Status.ToString()),
                new SqlParameter("@Estimated", recommendation.EstimatedSaving),
                new SqlParameter("@Realised", recommendation.RealisedSaving)));

        public bool UpdateRecommendation(Recommendation recommendation) =>
            db.Execute("UPDATE recommendation SET status = @Status, realised_saving = @Realised WHERE recommendation_id = @Id",
                       new SqlParameter("@Status", recommendation.Status.ToString()),
                       new SqlParameter("@Realised", recommendation.RealisedSaving),
                       new SqlParameter("@Id", recommendation.RecommendationId)) > 0;

        private static Recommendation MapRecommendation(SqlDataReader r) =>
            new Recommendation(
                r.GetInt32(0),
                r.GetInt32(1),
                r.GetString(2),
                Enum.Parse<RecommendationStatus>(r.GetString(3)),
                r.GetDecimal(4),
                r.GetDecimal(5),
                r.GetDateTime(6));
    }
}
