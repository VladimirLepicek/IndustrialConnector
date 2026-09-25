using System;
using System.Collections.Generic;
using System.Text;

namespace IndustrialConnector.Core
{
        public record ConnectorReadResult
        (
            string Tag,
            object Value,
            DateTime Timestamp
        );
    }