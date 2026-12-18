using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class RecordNotFoundException : FinOpsException
    {
        public RecordNotFoundException(string entityName, object id)
            : base($"{entityName} with ID {id} was not found.") { }
    }
}
