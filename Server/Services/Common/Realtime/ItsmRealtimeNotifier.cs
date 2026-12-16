using AquaSolution.Server.SignalR;
using AquaSolution.Shared.CommonDto;
using Microsoft.AspNetCore.SignalR;

namespace AquaSolution.Server.Services.Common.Realtime
{
    public interface IItsmRealtimeNotifier
    {
        Task NotifyManyAsync(IEnumerable<string> topics, string action, string? entityId = null);
    }

    public sealed class ItsmRealtimeNotifier : IItsmRealtimeNotifier
    {
        private readonly IHubContext<SignalrHub> _hubContext;
        private readonly ILogger<ItsmRealtimeNotifier> _logger;

        public ItsmRealtimeNotifier(
            IHubContext<SignalrHub> hubContext,
            ILogger<ItsmRealtimeNotifier> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task NotifyManyAsync(IEnumerable<string> topics, string action, string? entityId = null)
        {
            if (topics == null) return;

            var uniqueTopics = topics
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (uniqueTopics.Count == 0) return;

            var timestamp = DateTime.UtcNow;
            foreach (var topic in uniqueTopics)
            {
                try
                {
                    await _hubContext.Clients.All.SendAsync(ItsmRealtimeTopics.DataChangedMethod, new ItsmRealtimeEvent
                    {
                        Topic = topic,
                        Action = action,
                        EntityId = entityId,
                        TimestampUtc = timestamp
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "SignalR broadcast failed for topic {Topic}", topic);
                }
            }
        }
    }
}
