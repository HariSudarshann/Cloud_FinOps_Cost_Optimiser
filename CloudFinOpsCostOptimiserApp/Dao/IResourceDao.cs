using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface IResourceDao
    {
        Resource GetResourceById(int resourceId);
        Resource GetResourceByProviderId(int accountId, string providerResourceId);
        List<Resource> GetAllResources();
        int AddResource(Resource resource);

        Tag GetTagById(int tagId);
        Tag GetTagByKeyValue(string tagKey, string tagValue);
        List<Tag> GetAllTags();
        int AddTag(Tag tag);

        List<Tag> GetTagsForResource(int resourceId);
        bool ResourceTagExists(int resourceId, int tagId);
        void AddResourceTag(int resourceId, int tagId);
        int? GetTeamIdForResource(int resourceId);
    }
}
