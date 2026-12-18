using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class FinOpsException : Exception
    {
        public FinOpsException(string message) : base(message) { }
        public FinOpsException(string message, Exception inner) : base(message, inner) { }
    }
}
