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
    public class RecommendationServiceTests
    {
        private Mock<IRecommendationDao> _dao;
        private Mock<IResourceService> _resourceService;
        private RecommendationService _service;

        [SetUp]
        public void SetUp()
        {
            _dao = new Mock<IRecommendationDao>();
            _resourceService = new Mock<IResourceService>();
            _resourceService.Setup(s => s.GetResourceById(2)).Returns(TestData.MakeResource(2));
            _service = new RecommendationService(_dao.Object, _resourceService.Object);
        }

        public void Constructor_NullDao_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => new RecommendationService(null, _resourceService.Object));

        public void Constructor_NullResourceService_IsRejected() =>
            Assert.Throws<ArgumentNullException>(() => new RecommendationService(_dao.Object, null));

        public void RaiseRecommendation_UnknownResource_IsRejected()
        {
            _resourceService.Setup(s => s.GetResourceById(9)).Throws(new RecordNotFoundException("Resource", 9));
            Assert.Throws<RecordNotFoundException>(() => _service.RaiseRecommendation(9, "Idle", 100m));
        }

        public void RaiseRecommendation_BlankReason_IsRejectedAndNothingSaved()
        {
            Assert.Throws<ArgumentException>(() => _service.RaiseRecommendation(2, "   ", 100m));
            _dao.Verify(d => d.AddRecommendation(It.IsAny<Recommendation>()), Times.Never);
        }

        public void RaiseRecommendation_SavesOpenRecommendation()
        {
            Recommendation saved = null;
            _dao.Setup(d => d.AddRecommendation(It.IsAny<Recommendation>()))
                .Callback<Recommendation>(r => saved = r)
                .Returns(9);

            Assert.That(_service.RaiseRecommendation(2, "Low utilisation", 300m), Is.EqualTo(9));
            Assert.That(saved.Status, Is.EqualTo(RecommendationStatus.Open));
            Assert.That(saved.EstimatedSaving, Is.EqualTo(300m));
            Assert.That(saved.RealisedSaving, Is.EqualTo(0m));
        }

        public void GetRecommendationById_Missing_ThrowsRecordNotFound()
        {
            _dao.Setup(d => d.GetRecommendationById(99)).Returns((Recommendation)null);
            Assert.Throws<RecordNotFoundException>(() => _service.GetRecommendationById(99));
        }

        public void GetRecommendationById_Found_ReturnsRecommendation()
        {
            _dao.Setup(d => d.GetRecommendationById(1)).Returns(TestData.MakeRecommendation());
            Assert.That(_service.GetRecommendationById(1).Status, Is.EqualTo(RecommendationStatus.Open));
        }

        public void AcceptRecommendation_Open_BecomesAccepted()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open);
            _dao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _service.AcceptRecommendation(1);

            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Accepted));
            _dao.Verify(d => d.UpdateRecommendation(rec), Times.Once);
        }

        public void AcceptRecommendation_AlreadyAccepted_IsRejected()
        {
            _dao.Setup(d => d.GetRecommendationById(1))
                .Returns(TestData.MakeRecommendation(status: RecommendationStatus.Accepted));

            Assert.Throws<InvalidRecommendationStateException>(() => _service.AcceptRecommendation(1));
        }

        public void RejectRecommendation_Open_BecomesRejected()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Open);
            _dao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _service.RejectRecommendation(1);

            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Rejected));
            _dao.Verify(d => d.UpdateRecommendation(rec), Times.Once);
        }

        public void RejectRecommendation_AlreadyApplied_IsRejected()
        {
            _dao.Setup(d => d.GetRecommendationById(1))
                .Returns(TestData.MakeRecommendation(status: RecommendationStatus.Applied, realised: 50m));

            Assert.Throws<InvalidRecommendationStateException>(() => _service.RejectRecommendation(1));
        }

        public void RejectRecommendation_UnknownId_ThrowsRecordNotFound()
        {
            _dao.Setup(d => d.GetRecommendationById(99)).Returns((Recommendation)null);
            Assert.Throws<RecordNotFoundException>(() => _service.RejectRecommendation(99));
        }

        public void ApplyRecommendation_Open_IsRejectedByBR4()
        {
            _dao.Setup(d => d.GetRecommendationById(1)).Returns(TestData.MakeRecommendation(status: RecommendationStatus.Open));

            Assert.Throws<InvalidRecommendationStateException>(() => _service.ApplyRecommendation(1, 100m));
            _dao.Verify(d => d.UpdateRecommendation(It.IsAny<Recommendation>()), Times.Never);
        }

        public void ApplyRecommendation_Accepted_BecomesApplied()
        {
            Recommendation rec = TestData.MakeRecommendation(status: RecommendationStatus.Accepted, estimated: 300m);
            _dao.Setup(d => d.GetRecommendationById(1)).Returns(rec);

            _service.ApplyRecommendation(1, 120m);

            Assert.That(rec.Status, Is.EqualTo(RecommendationStatus.Applied));
            Assert.That(rec.RealisedSaving, Is.EqualTo(120m));
        }

        public void ApplyRecommendation_SavingAboveEstimate_IsRejected()
        {
            _dao.Setup(d => d.GetRecommendationById(1))
                .Returns(TestData.MakeRecommendation(status: RecommendationStatus.Accepted, estimated: 100m));

            Assert.Throws<ArgumentOutOfRangeException>(() => _service.ApplyRecommendation(1, 150m));
        }

        public void GetAllRecommendations_ReturnsDaoRows()
        {
            _dao.Setup(d => d.GetAllRecommendations())
                .Returns(new List<Recommendation> { TestData.MakeRecommendation() });
            Assert.That(_service.GetAllRecommendations(), Has.Count.EqualTo(1));
        }
    }
}