## [2.0.0] - 2026-10-30
### Changed
- `SignalTransaction` is now a scope: `using (SignalTransaction.Begin()) { ... }`. Any signal change inside it, including collection mutations, defers its notifications until the outermost scope ends.
- Computed signals return up-to-date values when read inside a transaction.
- Collection events are replayed in order when a transaction ends, followed by one signal notification.
- `ObservableList.AddRange` and `ReplaceAll` notify signal observers once per call.
- A signal whose value ends a transaction where it started no longer notifies.
- Observers that change signals during delivery are queued for a following wave; a throwing observer no longer stops other notifications.

### Removed
- `SignalTransaction.Set`, `SignalTransaction.Commit` and the public constructor.
- `ITransactableSignal`, `SetValueSilently` and `FlushNotifications`.

## [1.0.0] - 2024-11-06
### First Release
- Initial Commit