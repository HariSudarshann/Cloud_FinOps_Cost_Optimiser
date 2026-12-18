using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class CloudAccount
    {
        private static readonly string[] SupportedProviders = { "AWS", "Azure", "GCP" };

        private int _accountId;
        private string _accountName;
        private string _provider;
        private DateTime _createdAt;

        public CloudAccount() { }

        public CloudAccount(int accountId, string accountName, string provider, DateTime createdAt)
        {
            AccountId = accountId;
            AccountName = accountName;
            Provider = provider;
            CreatedAt = createdAt;
        }

        public int AccountId
        {
            get => _accountId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Account ID cannot be negative.");
                _accountId = value;
            }
        }

        public string AccountName
        {
            get => _accountName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Account name is required.", nameof(value));
                if (value.Trim().Length > 100) throw new ArgumentException("Account name cannot exceed 100 characters.", nameof(value));
                _accountName = value.Trim();
            }
        }

        public string Provider
        {
            get => _provider;
            set
            {
                if (Array.IndexOf(SupportedProviders, value) < 0)
                    throw new ArgumentException("Provider must be AWS, Azure or GCP.", nameof(value));
                _provider = value;
            }
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = value;
        }
    }
}
