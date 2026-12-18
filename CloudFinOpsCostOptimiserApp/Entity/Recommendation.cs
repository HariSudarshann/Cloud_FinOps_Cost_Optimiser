using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public enum RecommendationStatus
    {
        Open,
        Accepted,
        Applied,
        Rejected
    }
    public class Recommendation
    {
        private int _recommendationId;
        private int _resourceId;
        private string _reason;
        private RecommendationStatus _status;
        private decimal _estimatedSaving;
        private decimal _realisedSaving;
        private DateTime _createdAt;

        public Recommendation() { }

        public Recommendation(int recommendationId, int resourceId, string reason, RecommendationStatus status,
                              decimal estimatedSaving, decimal realisedSaving, DateTime createdAt)
        {
            RecommendationId = recommendationId;
            ResourceId = resourceId;
            Reason = reason;
            Status = status;
            EstimatedSaving = estimatedSaving;
            RealisedSaving = realisedSaving;   // after Status and EstimatedSaving, because the rules below depend on them
            CreatedAt = createdAt;
        }

        public int RecommendationId
        {
            get => _recommendationId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Recommendation ID cannot be negative.");
                _recommendationId = value;
            }
        }

        public int ResourceId
        {
            get => _resourceId;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Resource ID must be greater than zero.");
                _resourceId = value;
            }
        }

        public string Reason
        {
            get => _reason;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("A recommendation needs a reason.", nameof(value));
                if (value.Trim().Length > 255) throw new ArgumentException("Reason cannot exceed 255 characters.", nameof(value));
                _reason = value.Trim();
            }
        }

        public RecommendationStatus Status
        {
            get => _status;
            set
            {
                if (!Enum.IsDefined(typeof(RecommendationStatus), value))
                    throw new ArgumentException("Unknown recommendation status.", nameof(value));
                _status = value;
            }
        }

        public decimal EstimatedSaving
        {
            get => _estimatedSaving;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Estimated saving cannot be negative.");
                _estimatedSaving = value;
            }
        }

        // Context rules: realised saving needs an Applied recommendation and cannot exceed the estimate.
        public decimal RealisedSaving
        {
            get => _realisedSaving;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Realised saving cannot be negative.");
                if (value > _estimatedSaving) throw new ArgumentOutOfRangeException(nameof(value), "Realised saving cannot exceed the estimated saving.");
                if (value > 0 && _status != RecommendationStatus.Applied)
                    throw new ArgumentException("Realised saving can only be recorded for an Applied recommendation.", nameof(value));
                _realisedSaving = value;
            }
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = value;
        }
    }
}
