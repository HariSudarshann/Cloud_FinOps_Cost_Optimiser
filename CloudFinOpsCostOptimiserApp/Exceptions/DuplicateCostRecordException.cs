using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class DuplicateCostRecordException : FinOpsException
    {
        public DuplicateCostRecordException(int resourceId, DateTime recordDate)
           : base($"A cost record for resource {resourceId} on {recordDate:yyyy-MM-dd} already exists.") { }
    
    }
}
