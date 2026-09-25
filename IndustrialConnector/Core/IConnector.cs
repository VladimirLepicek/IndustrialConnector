using System;
using System.Collections.Generic;
using System.Text;

namespace IndustrialConnector.Core
{
    public interface IConnector
    {
        // --- Lifecycle ---
        Task ConnectAsync(CancellationToken ct = default);
        Task DisconnectAsync(CancellationToken ct = default);

        bool IsConnected { get; }

        // --- Read / Write ---
        Task<ConnectorReadResult> ReadAsync(string tag, CancellationToken ct = default);
        Task WriteAsync(string tag, object value, CancellationToken ct = default);

        // --- Subscription / Events ---
        Task SubscribeAsync(string tag, CancellationToken ct = default);
        Task UnsubscribeAsync(string tag, CancellationToken ct = default);

        event EventHandler<DataChangedEventArgs> DataReceived;
    }
}
