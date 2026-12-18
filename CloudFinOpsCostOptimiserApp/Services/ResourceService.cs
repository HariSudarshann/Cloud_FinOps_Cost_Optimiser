using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceDao _resourceDao;
        private readonly ICloudAccountService _cloudAccountService;
        private readonly ITeamService _teamService;

        public ResourceService() : this(new ResourceDao(), new CloudAccountService(), new TeamService()) { }

        public ResourceService(IResourceDao resourceDao, ICloudAccountService cloudAccountService, ITeamService teamService)
        {
            _resourceDao = resourceDao ?? throw new ArgumentNullException(nameof(resourceDao));
            _cloudAccountService = cloudAccountService ?? throw new ArgumentNullException(nameof(cloudAccountService));
            _teamService = teamService ?? throw new ArgumentNullException(nameof(teamService));
        }

        public Resource GetResourceById(int resourceId) =>
            _resourceDao.GetResourceById(resourceId) ?? throw new RecordNotFoundException("Resource", resourceId);

        public List<Resource> GetAllResources() => _resourceDao.GetAllResources();

        public int RegisterResource(Resource resource)
        {
            if (resource == null) throw new ArgumentNullException(nameof(resource));

            _cloudAccountService.GetCloudAccountById(resource.AccountId);   // account must exist

            if (_resourceDao.GetResourceByProviderId(resource.AccountId, resource.ProviderResourceId) != null)
                throw new DuplicateEntityException($"Resource '{resource.ProviderResourceId}' is already registered in this account.");

            return _resourceDao.AddResource(resource);
        }

        public Tag GetTagById(int tagId) =>
            _resourceDao.GetTagById(tagId) ?? throw new RecordNotFoundException("Tag", tagId);

        public List<Tag> GetAllTags() => _resourceDao.GetAllTags();

        public int CreateTag(Tag tag)
        {
            if (tag == null) throw new ArgumentNullException(nameof(tag));

            if (tag.TeamId.HasValue)
                _teamService.GetTeamById(tag.TeamId.Value);   // a team tag must point to a real team

            if (_resourceDao.GetTagByKeyValue(tag.TagKey, tag.TagValue) != null)
                throw new DuplicateEntityException($"The tag {tag.TagKey}={tag.TagValue} already exists.");

            return _resourceDao.AddTag(tag);
        }

        // Many-to-many link through resource_tag.
        public void TagResource(int resourceId, int tagId)
        {
            GetResourceById(resourceId);
            GetTagById(tagId);

            if (_resourceDao.ResourceTagExists(resourceId, tagId))
                throw new DuplicateEntityException("This resource already has that tag.");

            _resourceDao.AddResourceTag(resourceId, tagId);
        }

        public List<Tag> GetTagsForResource(int resourceId)
        {
            GetResourceById(resourceId);
            return _resourceDao.GetTagsForResource(resourceId);
        }

        public int? GetTeamIdForResource(int resourceId)
        {
            GetResourceById(resourceId);
            return _resourceDao.GetTeamIdForResource(resourceId);
        }
    }
}
