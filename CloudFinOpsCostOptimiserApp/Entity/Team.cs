using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class Team
    {
        private int _teamId;
        private string _teamName;
        private string _ownerName;

        public Team() { }

        public Team(int teamId, string teamName, string ownerName)
        {
            TeamId = teamId;
            TeamName = teamName;
            OwnerName = ownerName;
        }

        public int TeamId
        {
            get => _teamId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Team ID cannot be negative.");
                _teamId = value;
            }
        }

        public string TeamName
        {
            get => _teamName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Team name is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Team name cannot exceed 100 characters.", nameof(value));
                _teamName = value.Trim();
            }
        }

        public string OwnerName
        {
            get => _ownerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Owner name is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Owner name cannot exceed 100 characters.", nameof(value));
                _ownerName = value.Trim();
            }
        }
    }
}
