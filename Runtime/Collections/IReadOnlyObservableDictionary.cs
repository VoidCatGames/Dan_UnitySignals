using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace DGP.UnitySignals.Collections
{
    /// <summary>
    /// Read-only view of an ObservableDictionary — key/value access, the generic IEmitSignals
    /// coupling API, INotifyCollectionChanged (itself a read-only observation contract, no
    /// mutators), and the granular ItemAdded/ItemRemoved/ItemReplaced/Cleared events, with none of
    /// IDictionary's mutators (Add, Remove, Clear, the indexer setter) reachable through this
    /// interface.
    /// </summary>
    /// <typeparam name="TKey">The type of keys in the dictionary</typeparam>
    /// <typeparam name="TValue">The type of values in the dictionary</typeparam>
    public interface IReadOnlyObservableDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEmitSignals<IReadOnlyDictionary<TKey, TValue>>, INotifyCollectionChanged
    {
        /// <summary>
        /// Raised when a key-value pair is added to the dictionary.
        /// </summary>
        /// <param name="key">The key that was added</param>
        /// <param name="value">The value that was added</param>
        event Action<TKey, TValue> ItemAdded;

        /// <summary>
        /// Raised when a key-value pair is removed from the dictionary.
        /// </summary>
        /// <param name="key">The key that was removed</param>
        /// <param name="value">The value that was removed</param>
        event Action<TKey, TValue> ItemRemoved;

        /// <summary>
        /// Raised when the value for an existing key is replaced.
        /// </summary>
        /// <param name="key">The key whose value changed</param>
        /// <param name="oldValue">The previous value</param>
        /// <param name="newValue">The new value</param>
        event Action<TKey, TValue, TValue> ItemReplaced;

        /// <summary>
        /// Raised when the dictionary is cleared (all items removed).
        /// </summary>
        event Action Cleared;
    }
}
