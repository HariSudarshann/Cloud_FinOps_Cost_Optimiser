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
    public class TeamServiceTests
    {
        private Mock<ITeamDao> _dao;
        private TeamService _service;

        [SetUp]
        public void SetUp()
        {
            _dao = new Mock<ITeamDao>();
            _service = new TeamService(_dao.Object);
        }

        public void Constructor_NullDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => new TeamService(null));

        [Test]
        public void GetTeamById_Missing_ThrowsRecordNotFound()
        {
            _dao.Setup(d => d.GetTeamById(99)).Returns((Team)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetTeamById(99));
        }

        public void GetTeamById_Found_ReturnsTeam()
        {
            _dao.Setup(d => d.GetTeamById(1)).Returns(TestData.MakeTeam());
            Assert.That(_service.GetTeamById(1).TeamName, Is.EqualTo("Payments"));
        }

        public void RegisterTeam_NullArgument_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => _service.RegisterTeam(null));

        [Test]
        public void RegisterTeam_DuplicateName_IsRejected()
        {
            _dao.Setup(d => d.GetTeamByName("Payments")).Returns(TestData.MakeTeam());

            Assert.Throws<DuplicateEntityException>(() => _service.RegisterTeam(TestData.MakeTeam()));
            _dao.Verify(d => d.AddTeam(It.IsAny<Team>()), Times.Never);
        }

        [Test]
        public void RegisterTeam_NewName_ReturnsNewId()
        {
            _dao.Setup(d => d.AddTeam(It.IsAny<Team>())).Returns(4);
            Assert.That(_service.RegisterTeam(TestData.MakeTeam()), Is.EqualTo(4));
        }

        public void GetAllTeams_ReturnsDaoRows()
        {
            _dao.Setup(d => d.GetAllTeams()).Returns(new List<Team> { TestData.MakeTeam() });
            Assert.That(_service.GetAllTeams(), Has.Count.EqualTo(1));
        }
    }
}