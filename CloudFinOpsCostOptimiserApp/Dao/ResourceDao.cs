using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class ResourceDao : IResourceDao
    {
        private const string ResourceColumns = "resource_id, account_id, provider_resource_id, resource_name, resource_type";
        private const string TagColumns = "tag_id, tag_key, tag_value, team_id";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public ResourceDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        // ----- Resources -----

        public Resource GetResourceById(int resourceId) =>
            db.Query($"SELECT {ResourceColumns} FROM resource WHERE resource_id = @Id",
                     MapResource, new SqlParameter("@Id", resourceId)).FirstOrDefault();

        public Resource GetResourceByProviderId(int accountId, string providerResourceId) =>
            db.Query($"SELECT {ResourceColumns} FROM resource WHERE account_id = @AccountId AND provider_resource_id = @ProviderId",
                     MapResource,
                     new SqlParameter("@AccountId", accountId),
                     new SqlParameter("@ProviderId", providerResourceId)).FirstOrDefault();

        public List<Resource> GetAllResources() =>
            db.Query($"SELECT {ResourceColumns} FROM resource ORDER BY resource_name", MapResource);

        public int AddResource(Resource resource) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO resource (account_id, provider_resource_id, resource_name, resource_type) " +
                "VALUES (@AccountId, @ProviderId, @Name, @Type); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@AccountId", resource.AccountId),
                new SqlParameter("@ProviderId", resource.ProviderResourceId),
                new SqlParameter("@Name", resource.ResourceName),
                new SqlParameter("@Type", resource.ResourceType)));

        // ----- Tags -----

        public Tag GetTagById(int tagId) =>
            db.Query($"SELECT {TagColumns} FROM tag WHERE tag_id = @Id",
                     MapTag, new SqlParameter("@Id", tagId)).FirstOrDefault();

        public Tag GetTagByKeyValue(string tagKey, string tagValue) =>
            db.Query($"SELECT {TagColumns} FROM tag WHERE tag_key = @Key AND tag_value = @Value",
                     MapTag,
                     new SqlParameter("@Key", tagKey),
                     new SqlParameter("@Value", tagValue)).FirstOrDefault();

        public List<Tag> GetAllTags() =>
            db.Query($"SELECT {TagColumns} FROM tag ORDER BY tag_key, tag_value", MapTag);

        public int AddTag(Tag tag) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO tag (tag_key, tag_value, team_id) VALUES (@Key, @Value, @TeamId); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@Key", tag.TagKey),
                new SqlParameter("@Value", tag.TagValue),
                new SqlParameter("@TeamId", tag.TeamId.HasValue ? (object)tag.TeamId.Value : DBNull.Value)));

        // ----- Many-to-many: resource_tag junction -----

        public List<Tag> GetTagsForResource(int resourceId) =>
            db.Query("SELECT t.tag_id, t.tag_key, t.tag_value, t.team_id " +
                     "FROM resource_tag rt JOIN tag t ON t.tag_id = rt.tag_id " +
                     "WHERE rt.resource_id = @ResourceId ORDER BY t.tag_key",
                     MapTag, new SqlParameter("@ResourceId", resourceId));

        public bool ResourceTagExists(int resourceId, int tagId) =>
            Convert.ToInt32(db.ExecuteScalar(
                "SELECT COUNT(1) FROM resource_tag WHERE resource_id = @ResourceId AND tag_id = @TagId",
                new SqlParameter("@ResourceId", resourceId),
                new SqlParameter("@TagId", tagId))) > 0;

        public void AddResourceTag(int resourceId, int tagId) =>
            db.Execute("INSERT INTO resource_tag (resource_id, tag_id) VALUES (@ResourceId, @TagId)",
                       new SqlParameter("@ResourceId", resourceId),
                       new SqlParameter("@TagId", tagId));

        // FR3: the team that a resource's costs are allocated to (null means Unallocated).
        public int? GetTeamIdForResource(int resourceId) =>
            db.Query("SELECT TOP (1) tg.team_id FROM resource_tag rt " +
                     "JOIN tag tg ON tg.tag_id = rt.tag_id " +
                     "WHERE rt.resource_id = @ResourceId AND tg.team_id IS NOT NULL " +
                     "ORDER BY tg.team_id",
                     r => r.IsDBNull(0) ? (int?)null : r.GetInt32(0),
                     new SqlParameter("@ResourceId", resourceId)).FirstOrDefault();

        // ----- Mappers -----

        private static Resource MapResource(SqlDataReader r) =>
            new Resource(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetString(4));

        private static Tag MapTag(SqlDataReader r) =>
            new Tag(r.GetInt32(0), r.GetString(1), r.GetString(2), r.IsDBNull(3) ? (int?)null : r.GetInt32(3));
    }
}
