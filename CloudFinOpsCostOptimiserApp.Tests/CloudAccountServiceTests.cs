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
    public class CloudAccountServiceTests
    {
        private Mock<ICloudAccountDao> _dao;
        private CloudAccountService _service;

        [SetUp]
        public void SetUp()
        {
            _dao = new Mock<ICloudAccountDao>();
            _service = new CloudAccountService(_dao.Object);
        }

        public void Constructor_NullDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => new CloudAccountService(null));

        [Test]
        public void GetCloudAccountById_Missing_ThrowsRecordNotFound()
        {
            _dao.Setup(d => d.GetCloudAccountById(99)).Returns((CloudAccount)null);
            var ex = Assert.Throws<RecordNotFoundException>(() => _service.GetCloudAccountById(99));
            Assert.That(ex.Message, Does.Contain("99"));
        }

        [Test]
        public void GetCloudAccountById_Found_ReturnsAccount()
        {
            _dao.Setup(d => d.GetCloudAccountById(1)).Returns(TestData.MakeAccount(1));
            Assert.That(_service.GetCloudAccountById(1).AccountName, Is.EqualTo("AWS-Prod"));
        }

        public void RegisterCloudAccount_NullArgument_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => _service.RegisterCloudAccount(null));

        [Test]
        public void RegisterCloudAccount_DuplicateName_IsRejected()
        {
            _dao.Setup(d => d.GetCloudAccountByName("AWS-Prod")).Returns(TestData.MakeAccount());

            Assert.Throws<DuplicateEntityException>(() => _service.RegisterCloudAccount(TestData.MakeAccount()));
            _dao.Verify(d => d.AddCloudAccount(It.IsAny<CloudAccount>()), Times.Never);
        }

        [Test]
        public void RegisterCloudAccount_NewName_ReturnsNewId()
        {
            _dao.Setup(d => d.AddCloudAccount(It.IsAny<CloudAccount>())).Returns(7);

            Assert.That(_service.RegisterCloudAccount(TestData.MakeAccount()), Is.EqualTo(7));
        }

        public void GetAllCloudAccounts_ReturnsDaoRows()
        {
            _dao.Setup(d => d.GetAllCloudAccounts()).Returns(new List<CloudAccount> { TestData.MakeAccount() });
            Assert.That(_service.GetAllCloudAccounts(), Has.Count.EqualTo(1));
        }
    }
}