# Unity Signals

A reactive values library for Unity: signals hold state, observers react when it changes.

## Language

**Signal**:
An observable holder of a single value (or a collection treated as one value) that notifies observers when that value changes.
_Avoid_: Property, observable, reactive variable

**Observer**:
Anything subscribed to a signal's change notifications, whatever its shape (delegate, action, observer object, event handler).
_Avoid_: Listener, subscriber, handler

**Computed signal**:
A signal whose value is derived from other signals and recalculated when they change.
_Avoid_: Calculated signal, derived signal

**Dirty**:
The state of a signal whose value may be out of date because something it depends on changed. Dirtiness spreads immediately, even inside a transaction.
_Avoid_: Invalidated, stale

**Change notification**:
The moment observers are told a signal's value changed, with its old and new value. Inside a transaction, change notifications are deferred; dirtiness is not.
_Avoid_: Event, emit, fire

**Dead**:
The state of a signal that has been disposed, or a computed signal whose dependency has been disposed; it no longer notifies.
_Avoid_: Disposed, destroyed

**Transaction**:
A scope during which every signal change, from any code, is applied immediately but its change notifications are held back and delivered once per signal when the outermost scope ends. Nested scopes merge into the outermost one; a value that ends where it started is not notified; nothing is rolled back if the scope exits with an exception.
_Avoid_: Batch, commit block
