using System;
using System.Collections.Generic;
using DGP.UnitySignals.Observers;

namespace DGP.UnitySignals
{
    public abstract class SignalBase<TValueType> : IEmitSignals<TValueType>, IDeferredSignal, IDisposable
    {
        public event IEmitSignals.SignalChangedDelegate SignalChanged;
        public event IEmitSignals.SignalDirtiedDelegate SignalDirtied;
        public event IEmitSignals<TValueType>.SignalChangedHandler SignalValueChanged;
        
        private readonly ObserverManager<TValueType> _observerManager = new();

        private bool _hasPendingNotification;
        private TValueType _pendingOldValue;
        private List<Action> _pendingEvents;
        
        public event IEmitSignals.SignalDiedDelegate SignalDied;
        public bool IsDead { get; private set; }

        public static implicit operator TValueType(SignalBase<TValueType> signal) => signal.GetValue();
        
        // IEmitSignals implementation
        public void AddObserver(IEmitSignals.SignalChangedDelegate observer) => _observerManager.AddObserver(observer);
        public void RemoveObserver(IEmitSignals.SignalChangedDelegate observer) => _observerManager.RemoveObserver(observer);

        // IEmitSignals<TValueType> implementation
        public void AddObserver(ISignalObserver<TValueType> observer, bool triggerImmediately = false)
        {
            _observerManager.AddObserver(observer);
            
            if (triggerImmediately)
                observer.SignalValueChanged(this, GetValue(), GetValue());
        }

        public void RemoveObserver(ISignalObserver<TValueType> observer) => _observerManager.RemoveObserver(observer);

        public void AddObserver(IEmitSignals<TValueType>.SignalChangedHandler observer, bool triggerImmediately = false)
        {
            _observerManager.AddObserver(observer);
            
            if (triggerImmediately)
                observer(this, GetValue(), GetValue());
        }

        public void RemoveObserver(IEmitSignals<TValueType>.SignalChangedHandler observer) => _observerManager.RemoveObserver(observer);

        public void AddObserver(Action<TValueType> observer, bool triggerImmediately = false)
        {
            _observerManager.AddObserver(observer);
            
            if (triggerImmediately)
                observer(GetValue());
        }

        public void RemoveObserver(Action<TValueType> observer) => _observerManager.RemoveObserver(observer);

        public abstract TValueType GetValue();
        public virtual TValueType Value => GetValue();
        
        protected void MarkAsDead()
        {
            if (IsDead) 
                return;
            
            IsDead = true;
            SignalDied?.Invoke(this);
        }
        
        protected void SignalAsDirty() => SignalDirtied?.Invoke(this);

        protected virtual bool ValuesEqual(TValueType a, TValueType b) => EqualityComparer<TValueType>.Default.Equals(a, b);

        protected void NotifyObservers(TValueType oldValue, TValueType newValue)
        {
            SignalAsDirty();

            if (SignalTransaction.IsActive) {
                MarkNotificationPending(oldValue);
                return;
            }

            DeliverNotification(oldValue, newValue);
        }

        protected void RaiseOrDefer(Action raiseEvents)
        {
            if (!SignalTransaction.IsActive) {
                raiseEvents();
                return;
            }

            MarkNotificationPending(GetValue());
            (_pendingEvents ??= new List<Action>()).Add(raiseEvents);
        }

        private void MarkNotificationPending(TValueType oldValue)
        {
            if (_hasPendingNotification)
                return;

            _hasPendingNotification = true;
            _pendingOldValue = oldValue;
            SignalTransaction.Enqueue(this);
        }

        private void DeliverNotification(TValueType oldValue, TValueType newValue)
        {
            SignalChanged?.Invoke(this);
            SignalValueChanged?.Invoke(this, oldValue, newValue);

            _observerManager.NotifyObservers(this, oldValue, newValue);
        }

        void IDeferredSignal.DeliverPendingNotification()
        {
            var oldValue = _pendingOldValue;
            var pendingEvents = _pendingEvents;

            ClearPendingNotification();

            if (IsDead)
                return;

            if (pendingEvents != null) {
                foreach (var raiseEvents in pendingEvents) {
                    raiseEvents();
                }
            }

            var newValue = GetValue();

            // Collections pass themselves as both old and new value, so equality alone would swallow their changes.
            if (pendingEvents == null && ValuesEqual(oldValue, newValue))
                return;

            DeliverNotification(oldValue, newValue);
        }

        void IDeferredSignal.DiscardPendingNotification() => ClearPendingNotification();

        private void ClearPendingNotification()
        {
            _hasPendingNotification = false;
            _pendingOldValue = default;
            _pendingEvents = null;
        }
        
        public void ClearObservers() => _observerManager.ClearObservers();

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing) 
                return;
            
            MarkAsDead();
            ClearObservers();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}