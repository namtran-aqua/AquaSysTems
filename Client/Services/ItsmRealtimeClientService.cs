using AquaSolution.Shared.CommonDto;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace AquaSolution.Client.Services
{
    public sealed class ItsmRealtimeClientService : IAsyncDisposable
    {
        private readonly NavigationManager _nav;
        private readonly SemaphoreSlim _connLock = new(1, 1);
        private readonly object _subLock = new();
        private readonly List<TopicSubscription> _topicSubscriptions = new();
        private readonly List<LockSubscription> _lockSubscriptions = new();

        private HubConnection? _hubConnection;
        private bool _desiredStarted;
        private bool _retryScheduled;
        private bool _disposed;

        public ItsmRealtimeClientService(NavigationManager nav)
        {
            _nav = nav;
        }

        public async Task EnsureStartedAsync()
        {
            if (_disposed) return;

            _desiredStarted = true;
            await _connLock.WaitAsync();
            try
            {
                if (_disposed || !_desiredStarted) return;

                if (_hubConnection == null)
                {
                    var hubUri = _nav.ToAbsoluteUri(_nav.BaseUri + ItsmRealtimeTopics.HubRoute);
                    _hubConnection = new HubConnectionBuilder()
                        .WithUrl(hubUri)
                        .WithAutomaticReconnect(new[]
                        {
                            TimeSpan.Zero,
                            TimeSpan.FromSeconds(2),
                            TimeSpan.FromSeconds(5),
                            TimeSpan.FromSeconds(10),
                            TimeSpan.FromSeconds(30)
                        })
                        .Build();

                    _hubConnection.On<ItsmRealtimeEvent>(ItsmRealtimeTopics.DataChangedMethod, evt =>
                    {
                        if (evt != null && !string.IsNullOrWhiteSpace(evt.Topic))
                            DispatchTopics(evt.Topic);
                    });

                    // Ánh xạ các sự kiện SignalR cũ về cùng luồng topic (gộp qua debounce 350ms, không reload trùng)
                    _hubConnection.On("ReloadMenu", () => DispatchTopics(ItsmRealtimeTopics.Menus));
                    _hubConnection.On("LoadRequestSuport", () => DispatchTopics(ItsmRealtimeTopics.ItSupport));
                    _hubConnection.On("ReloadKPIForUserApproval", () => DispatchTopics(
                        ItsmRealtimeTopics.KpiSubmit,
                        ItsmRealtimeTopics.KpiApproval,
                        ItsmRealtimeTopics.KpiResult,
                        ItsmRealtimeTopics.KpiScope));
                    _hubConnection.On("LoadRequestClinic", () => DispatchTopics(ItsmRealtimeTopics.RequestClinic));
                    _hubConnection.On("LoadScrap", () => DispatchTopics(ItsmRealtimeTopics.Scrap, ItsmRealtimeTopics.ScrapReport));
                    _hubConnection.On("LoadSemiReport", () => DispatchTopics(ItsmRealtimeTopics.SemiReport));
                    _hubConnection.On("LoadPcbReport", () => DispatchTopics(ItsmRealtimeTopics.PcbReport));
                    _hubConnection.On("LoadRollReport", () => DispatchTopics(ItsmRealtimeTopics.RollReport));

                    _hubConnection.On<Guid>("IsLockSystem", DispatchLockChanged);

                    _hubConnection.Closed += async _ =>
                    {
                        if (_desiredStarted && !_disposed)
                            ScheduleRetry();
                        await Task.CompletedTask;
                    };
                }

                if (_hubConnection.State == HubConnectionState.Disconnected)
                {
                    await _hubConnection.StartAsync();
                }
            }
            catch
            {
                ScheduleRetry();
            }
            finally
            {
                _connLock.Release();
            }
        }

        public async Task StopAsync()
        {
            _desiredStarted = false;
            await _connLock.WaitAsync();
            try
            {
                if (_hubConnection != null && _hubConnection.State != HubConnectionState.Disconnected)
                {
                    await _hubConnection.StopAsync();
                }
            }
            catch
            {
            }
            finally
            {
                _connLock.Release();
            }
        }

        public IDisposable Subscribe(Func<Task> onChanged, params string[] topics)
        {
            ArgumentNullException.ThrowIfNull(onChanged);

            var entry = new TopicSubscription(onChanged, topics, RemoveTopicSubscription);
            lock (_subLock)
            {
                _topicSubscriptions.Add(entry);
            }

            _ = EnsureStartedAsync();
            return entry;
        }

        public IDisposable SubscribeLockSystem(Func<Guid, Task> onLockChanged)
        {
            ArgumentNullException.ThrowIfNull(onLockChanged);

            var entry = new LockSubscription(onLockChanged, RemoveLockSubscription);
            lock (_subLock)
            {
                _lockSubscriptions.Add(entry);
            }

            _ = EnsureStartedAsync();
            return entry;
        }

        private void RemoveTopicSubscription(TopicSubscription entry)
        {
            lock (_subLock)
            {
                _topicSubscriptions.Remove(entry);
            }
        }

        private void RemoveLockSubscription(LockSubscription entry)
        {
            lock (_subLock)
            {
                _lockSubscriptions.Remove(entry);
            }
        }

        private void DispatchTopics(params string[] topics)
        {
            if (_disposed || topics.Length == 0) return;

            List<TopicSubscription> targets;
            lock (_subLock)
            {
                targets = _topicSubscriptions.Where(s => s.MatchesAny(topics)).ToList();
            }

            foreach (var sub in targets)
            {
                sub.Trigger();
            }
        }

        private void DispatchLockChanged(Guid pageId)
        {
            if (_disposed) return;

            List<LockSubscription> targets;
            lock (_subLock)
            {
                targets = _lockSubscriptions.ToList();
            }

            foreach (var sub in targets)
            {
                _ = sub.InvokeAsync(pageId);
            }
        }

        private void ScheduleRetry()
        {
            if (_disposed || !_desiredStarted || _retryScheduled) return;
            _retryScheduled = true;

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5));
                    _retryScheduled = false;
                    if (_desiredStarted && !_disposed)
                    {
                        await EnsureStartedAsync();
                    }
                }
                catch
                {
                    _retryScheduled = false;
                }
            });
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;
            _disposed = true;
            _desiredStarted = false;

            List<TopicSubscription> topicSubs;
            List<LockSubscription> lockSubs;
            lock (_subLock)
            {
                topicSubs = _topicSubscriptions.ToList();
                _topicSubscriptions.Clear();
                lockSubs = _lockSubscriptions.ToList();
                _lockSubscriptions.Clear();
            }

            foreach (var sub in topicSubs) sub.Dispose();
            foreach (var sub in lockSubs) sub.Dispose();

            if (_hubConnection != null)
            {
                try { await _hubConnection.DisposeAsync(); } catch { }
                _hubConnection = null;
            }
            _connLock.Dispose();
        }

        private sealed class TopicSubscription : IDisposable
        {
            private readonly Func<Task> _handler;
            private readonly HashSet<string> _topics;
            private readonly Action<TopicSubscription> _onDispose;
            private readonly object _gate = new();
            private CancellationTokenSource? _debounceCts;
            private bool _isRunning;
            private bool _pendingRerun;
            private bool _disposed;

            public TopicSubscription(Func<Task> handler, string[] topics, Action<TopicSubscription> onDispose)
            {
                _handler = handler;
                _topics = new HashSet<string>(
                    (topics ?? Array.Empty<string>()).Where(t => !string.IsNullOrWhiteSpace(t)),
                    StringComparer.OrdinalIgnoreCase);
                _onDispose = onDispose;
            }

            public bool MatchesAny(string[] incomingTopics)
            {
                if (_disposed) return false;
                if (_topics.Count == 0) return true;
                for (int i = 0; i < incomingTopics.Length; i++)
                {
                    if (_topics.Contains(incomingTopics[i])) return true;
                }
                return false;
            }

            public void Trigger()
            {
                CancellationToken token;
                lock (_gate)
                {
                    if (_disposed) return;
                    _debounceCts?.Cancel();
                    _debounceCts?.Dispose();
                    _debounceCts = new CancellationTokenSource();
                    token = _debounceCts.Token;
                }

                _ = DebounceAndExecuteAsync(token);
            }

            private async Task DebounceAndExecuteAsync(CancellationToken token)
            {
                try
                {
                    await Task.Delay(350, token);
                }
                catch (TaskCanceledException)
                {
                    return;
                }

                lock (_gate)
                {
                    if (_disposed || token.IsCancellationRequested) return;
                    if (_isRunning)
                    {
                        _pendingRerun = true;
                        return;
                    }
                    _isRunning = true;
                }

                try
                {
                    while (true)
                    {
                        try
                        {
                            await _handler();
                        }
                        catch
                        {
                        }

                        lock (_gate)
                        {
                            if (_disposed || !_pendingRerun)
                            {
                                _isRunning = false;
                                _pendingRerun = false;
                                break;
                            }
                            _pendingRerun = false;
                        }
                    }
                }
                catch
                {
                    lock (_gate)
                    {
                        _isRunning = false;
                        _pendingRerun = false;
                    }
                }
            }

            public void Dispose()
            {
                lock (_gate)
                {
                    if (_disposed) return;
                    _disposed = true;
                    _pendingRerun = false;
                    _debounceCts?.Cancel();
                    _debounceCts?.Dispose();
                    _debounceCts = null;
                }
                _onDispose(this);
            }
        }

        private sealed class LockSubscription : IDisposable
        {
            private readonly Func<Guid, Task> _handler;
            private readonly Action<LockSubscription> _onDispose;
            private bool _disposed;

            public LockSubscription(Func<Guid, Task> handler, Action<LockSubscription> onDispose)
            {
                _handler = handler;
                _onDispose = onDispose;
            }

            public async Task InvokeAsync(Guid pageId)
            {
                if (_disposed) return;
                try
                {
                    await _handler(pageId);
                }
                catch
                {
                }
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _onDispose(this);
            }
        }
    }
}
