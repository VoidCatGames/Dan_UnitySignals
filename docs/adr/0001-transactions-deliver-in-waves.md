# Transactions deliver change notifications in waves

A transaction is an ambient scope: any signal change inside it, from any code, is applied immediately and marks dependents dirty, but its change notification is deferred until the outermost scope ends. At that point notifications are delivered one signal at a time, in the order signals were first changed. A change made by an observer during delivery is queued for a following wave rather than notified inline, and delivery loops until nothing is queued, giving up after a fixed number of waves. We chose this so no observer ever sees a half-applied transaction and no notification interrupts another. The cost is that cascading changes notify in a different order inside a transaction than outside one. That is deliberate; don't "fix" it by notifying inline during delivery.

## Consequences

- If an observer throws during delivery, the remaining notifications are still delivered, and the first exception is rethrown afterwards (an `AggregateException` if several observers threw).
- Nothing is rolled back if the scope exits with an exception; the deferred notifications are still delivered.
- A signal that dies before delivery has its queued notification dropped.
