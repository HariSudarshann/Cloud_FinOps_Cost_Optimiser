using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class DuplicateEntityException : FinOpsException
    {
        public DuplicateEntityException(string message) : base(message) { }

    }
}
