using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class InvalidRecommendationStateException : FinOpsException
    {
        public InvalidRecommendationStateException(string message) : base(message) { }
    }
}
