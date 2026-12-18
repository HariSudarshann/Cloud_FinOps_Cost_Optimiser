using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class Tag
    {
        private int _tagId;
        private string _tagKey;
        private string _tagValue;
        private int? _teamId;

        public Tag() { }

        public Tag(int tagId, string tagKey, string tagValue, int? teamId)
        {
            TagId = tagId;
            TagKey = tagKey;
            TagValue = tagValue;
            TeamId = teamId;   // set last, because the rule below depends on TagKey
        }

        public int TagId
        {
            get => _tagId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Tag ID cannot be negative.");
                _tagId = value;
            }
        }

        public string TagKey
        {
            get => _tagKey;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Tag key is required.", nameof(value));
                if (value.Trim().Length > 50) throw new ArgumentException("Tag key cannot exceed 50 characters.", nameof(value));
                _tagKey = value.Trim().ToLowerInvariant();
            }
        }

        public string TagValue
        {
            get => _tagValue;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Tag value is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Tag value cannot exceed 100 characters.", nameof(value));
                _tagValue = value.Trim();
            }
        }

        // Context rule: a 'team' tag must belong to a team. Other tags (for example env) have no team.
        public int? TeamId
        {
            get => _teamId;
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Team ID must be greater than zero.");
                if (!value.HasValue && _tagKey == "team")
                    throw new ArgumentException("A 'team' tag must be linked to a team.", nameof(value));
                _teamId = value;
            }
        }
    }
}
