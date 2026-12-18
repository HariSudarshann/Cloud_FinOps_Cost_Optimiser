using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class Resource
    {
        private int _resourceId;
        private int _accountId;
        private string _providerResourceId;
        private string _resourceName;
        private string _resourceType;

        public Resource() { }

        public Resource(int resourceId, int accountId, string providerResourceId, string resourceName, string resourceType)
        {
            ResourceId = resourceId;
            AccountId = accountId;
            ProviderResourceId = providerResourceId;
            ResourceName = resourceName;
            ResourceType = resourceType;
        }

        public int ResourceId
        {
            get => _resourceId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Resource ID cannot be negative.");
                _resourceId = value;
            }
        }

        public int AccountId
        {
            get => _accountId;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "A resource must belong to a cloud account.");
                _accountId = value;
            }
        }

        public string ProviderResourceId
        {
            get => _providerResourceId;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Provider resource ID is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Provider resource ID cannot exceed 100 characters.", nameof(value));
                _providerResourceId = value.Trim();
            }
        }

        public string ResourceName
        {
            get => _resourceName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Resource name is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Resource name cannot exceed 100 characters.", nameof(value));
                _resourceName = value.Trim();
            }
        }

        public string ResourceType
        {
            get => _resourceType;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Resource type is required.", nameof(value));
                if (value.Trim().Length > 50) throw new ArgumentException("Resource type cannot exceed 50 characters.", nameof(value));
                _resourceType = value.Trim();
            }
        }
    }
}
