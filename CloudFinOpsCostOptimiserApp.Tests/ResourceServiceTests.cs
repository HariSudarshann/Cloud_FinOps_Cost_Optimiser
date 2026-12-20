using System;
using System.Collections.Generic;
using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using CloudFinOpsCostOptimiserApp.Services;
using Moq;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiserApp.Tests
{
    [TestFixture]
    public class ResourceServiceTests
    {
        private Mock<IResourceDao> _resourceDao;
        private Mock<ICloudAccountService> _accountService;
        private Mock<ITeamService> _teamService;
        private ResourceService _service;

        [SetUp]
        public void SetUp()
        {
            _resourceDao = new Mock<IResourceDao>();
            _accountService = new Mock<ICloudAccountService>();
            _teamService = new Mock<ITeamService>();
            _service = new ResourceService(_resourceDao.Object, _accountService.Object, _teamService.Object);
        }

        public void Constructor_NullDependency_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() =>
                new ResourceService(null, _accountService.Object, _teamService.Object));

        public void GetResourceById_Missing_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetResourceById(99)).Returns((Resource)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetResourceById(99));
        }

        public void GetAllResources_ReturnsDaoRows()
        {
            _resourceDao.Setup(d => d.GetAllResources()).Returns(new List<Resource> { TestData.MakeResource() });
            Assert.That(_service.GetAllResources(), Has.Count.EqualTo(1));
        }

        public void RegisterResource_NullArgument_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => _service.RegisterResource(null));

        [Test]
        public void RegisterResource_UnknownAccount_IsRejected()
        {
            _accountService.Setup(s => s.GetCloudAccountById(9))
                           .Throws(new RecordNotFoundException("Cloud account", 9));

            Assert.Throws<RecordNotFoundException>(() =>
                _service.RegisterResource(new Resource(0, 9, "i-9", "vm", "EC2 instance")));
            _resourceDao.Verify(d => d.AddResource(It.IsAny<Resource>()), Times.Never);
        }

        [Test]
        public void RegisterResource_DuplicateProviderIdInAccount_IsRejected()
        {
            _accountService.Setup(s => s.GetCloudAccountById(1)).Returns(TestData.MakeAccount());
            _resourceDao.Setup(d => d.GetResourceByProviderId(1, "i-2")).Returns(TestData.MakeResource(2));

            Assert.Throws<DuplicateEntityException>(() =>
                _service.RegisterResource(new Resource(0, 1, "i-2", "vm", "EC2 instance")));
        }

        [Test]
        public void RegisterResource_NewResource_ReturnsNewId()
        {
            _accountService.Setup(s => s.GetCloudAccountById(1)).Returns(TestData.MakeAccount());
            _resourceDao.Setup(d => d.AddResource(It.IsAny<Resource>())).Returns(7);

            Assert.That(_service.RegisterResource(new Resource(0, 1, "i-7", "vm", "EC2 instance")), Is.EqualTo(7));
        }

        [Test]
        public void GetTagById_Missing_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetTagById(99)).Returns((Tag)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetTagById(99));
        }

        public void GetAllTags_ReturnsDaoRows()
        {
            _resourceDao.Setup(d => d.GetAllTags()).Returns(new List<Tag> { TestData.TeamTag() });
            Assert.That(_service.GetAllTags(), Has.Count.EqualTo(1));
        }

        public void CreateTag_NullArgument_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => _service.CreateTag(null));

        [Test]
        public void CreateTag_TeamTagWithUnknownTeam_IsRejected()
        {
            _teamService.Setup(s => s.GetTeamById(9)).Throws(new RecordNotFoundException("Team", 9));

            Assert.Throws<RecordNotFoundException>(() => _service.CreateTag(new Tag(0, "team", "Ghost", 9)));
            _resourceDao.Verify(d => d.AddTag(It.IsAny<Tag>()), Times.Never);
        }

        [Test]
        public void CreateTag_EnvTag_DoesNotCheckTeam()
        {
            _resourceDao.Setup(d => d.AddTag(It.IsAny<Tag>())).Returns(8);

            Assert.That(_service.CreateTag(new Tag(0, "env", "dev", null)), Is.EqualTo(8));
            _teamService.Verify(s => s.GetTeamById(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public void CreateTag_DuplicateKeyAndValue_IsRejected()
        {
            _resourceDao.Setup(d => d.GetTagByKeyValue("env", "prod")).Returns(new Tag(6, "env", "prod", null));

            Assert.Throws<DuplicateEntityException>(() => _service.CreateTag(new Tag(0, "env", "prod", null)));
        }

        [Test]
        public void TagResource_MissingResource_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetResourceById(99)).Returns((Resource)null);
            Assert.Throws<RecordNotFoundException>(() => _service.TagResource(99, 1));
        }

        [Test]
        public void TagResource_MissingTag_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _resourceDao.Setup(d => d.GetTagById(99)).Returns((Tag)null);

            Assert.Throws<RecordNotFoundException>(() => _service.TagResource(2, 99));
        }

        [Test]
        public void TagResource_AlreadyTagged_IsRejected()
        {
            _resourceDao.Setup(d => d.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _resourceDao.Setup(d => d.GetTagById(1)).Returns(TestData.TeamTag());
            _resourceDao.Setup(d => d.ResourceTagExists(2, 1)).Returns(true);

            Assert.Throws<DuplicateEntityException>(() => _service.TagResource(2, 1));
        }

        [Test]
        public void TagResource_Valid_LinksResourceAndTag()
        {
            _resourceDao.Setup(d => d.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _resourceDao.Setup(d => d.GetTagById(1)).Returns(TestData.TeamTag());

            _service.TagResource(2, 1);

            _resourceDao.Verify(d => d.AddResourceTag(2, 1), Times.Once);
        }

        public void GetTagsForResource_MissingResource_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetResourceById(99)).Returns((Resource)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetTagsForResource(99));
        }

        public void GetTagsForResource_ReturnsTagsFromDao()
        {
            _resourceDao.Setup(d => d.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _resourceDao.Setup(d => d.GetTagsForResource(2)).Returns(new List<Tag> { TestData.TeamTag() });

            Assert.That(_service.GetTagsForResource(2), Has.Count.EqualTo(1));
        }

        public void GetTeamIdForResource_Untagged_ReturnsNull()
        {
            _resourceDao.Setup(d => d.GetResourceById(5)).Returns(TestData.MakeResource(5));
            _resourceDao.Setup(d => d.GetTeamIdForResource(5)).Returns((int?)null);

            Assert.That(_service.GetTeamIdForResource(5), Is.Null);
        }

        public void GetTeamIdForResource_Tagged_ReturnsTeamId()
        {
            _resourceDao.Setup(d => d.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _resourceDao.Setup(d => d.GetTeamIdForResource(2)).Returns((int?)1);

            Assert.That(_service.GetTeamIdForResource(2), Is.EqualTo(1));
        }

        public void GetTeamIdForResource_MissingResource_ThrowsRecordNotFound()
        {
            _resourceDao.Setup(d => d.GetResourceById(99)).Returns((Resource)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetTeamIdForResource(99));
        }
    }
}   