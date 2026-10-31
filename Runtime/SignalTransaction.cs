using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;

namespace DGP.UnitySignals
{
    internal interface IDeferredSignal
    {
        void DeliverPendingNotification();
        void DiscardPendingNotification();
    }

    public sealed class SignalTransaction : IDisposable
    {
        public const int MaxDeliveryWaves = 100;

        [ThreadStatic] private static int _depth;
        [ThreadStatic] private static bool _isDelivering;
        [ThreadStatic] private static List<IDeferredSignal> _queue;

        private bool _isDisposed;

        public static bool IsActive => _depth > 0 || _isDelivering;

        private SignalTransaction() { }

        public static SignalTransaction Begin()
        {
            _depth++;
            return new SignalTransaction();
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _depth--;

            // A scope opened by an observer during delivery must not start a second delivery loop;
            // the running loop picks up whatever it queued.
            if (_depth == 0 && !_isDelivering)
                DeliverQueuedNotifications();
        }

        internal static void Enqueue(IDeferredSignal signal) => (_queue ??= new List<IDeferredSignal>()).Add(signal);

        private static void DeliverQueuedNotifications()
        {
            if (_queue == null || _queue.Count == 0)
                return;

            List<Exception> exceptions = null;
            var waves = 0;

            _isDelivering = true;

            try {
                while (_queue.Count > 0) {
                    if (++waves > MaxDeliveryWaves) {
                        DiscardQueuedNotifications();
                        throw new InvalidOperationException($"Signal notifications did not settle after {MaxDeliveryWaves} waves; observers are probably changing each other in a cycle.");
                    }

                    var wave = _queue;
                    _queue = new List<IDeferredSignal>();

                    foreach (var signal in wave) {
                        try {
                            signal.DeliverPendingNotification();
                        } catch (Exception exception) {
                            (exceptions ??= new List<Exception>()).Add(exception);
                        }
                    }
                }
            } finally {
                _isDelivering = false;
            }

            if (exceptions == null)
                return;

            if (exceptions.Count == 1)
                ExceptionDispatchInfo.Capture(exceptions[0]).Throw();

            throw new AggregateException(exceptions);
        }

        private static void DiscardQueuedNotifications()
        {
            foreach (var signal in _queue) {
                signal.DiscardPendingNotification();
            }

            _queue.Clear();
        }
    }
}
