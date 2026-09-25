using System;
using System.Collections.Generic;
using System.Text;

namespace IndustrialConnector.Core
{
    public class DataChangedEventArgs : EventArgs
    {
        public string Tag { get; }
        public object Value { get; }
        public DateTime Timestamp { get; }

        public DataChangedEventArgs(string tag, object value, DateTime timestamp)
        {
            Tag = tag;
            Value = value;
            Timestamp = timestamp;
        }
    }
}
