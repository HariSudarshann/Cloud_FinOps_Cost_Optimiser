using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class DailyCostRecord
    {
        private int _recordId;
        private int _resourceId;
        private DateTime _recordDate;
        private decimal _costAmount;
        private decimal _avgUtilisationPct;

        public DailyCostRecord() { }

        public DailyCostRecord(int recordId, int resourceId, DateTime recordDate, decimal costAmount, decimal avgUtilisationPct)
        {
            RecordId = recordId;
            ResourceId = resourceId;
            RecordDate = recordDate;
            CostAmount = costAmount;
            AvgUtilisationPct = avgUtilisationPct;
        }

        public int RecordId
        {
            get => _recordId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Record ID cannot be negative.");
                _recordId = value;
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

        // Context rule: a cost cannot be recorded for a future day.
        public DateTime RecordDate
        {
            get => _recordDate;
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentOutOfRangeException(nameof(value), "A cost record cannot be dated in the future.");
                _recordDate = value.Date;
            }
        }

        public decimal CostAmount
        {
            get => _costAmount;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Cost cannot be negative.");
                _costAmount = value;
            }
        }

        // Average utilisation is a percentage, so it must be between 0 and 100.
        public decimal AvgUtilisationPct
        {
            get => _avgUtilisationPct;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Utilisation must be between 0 and 100 percent.");
                _avgUtilisationPct = value;
            }
        }
    }
}
