using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace DGP.UnitySignals.Collections
{
    /// <summary>
    /// Read-only view of an ObservableList — list access, the generic IEmitSignals coupling API,
    /// INotifyCollectionChanged (itself a read-only observation contract, no mutators), and the
    /// granular ItemAdded/ItemRemoved/ItemReplaced/Cleared events, with none of IList's mutators
    /// (Add, Remove, Clear, the indexer setter) reachable through this interface.
    /// </summary>
    /// <typeparam name="TValueType">The type of elements in the list</typeparam>
    public interface IReadOnlyObservableList<TValueType> : IReadOnlyList<TValueType>, IEmitSignals<IReadOnlyList<TValueType>>, INotifyCollectionChanged
    {
        /// <summary>
        /// Raised when an item is added to the collection.
        /// </summary>
        /// <param name="item">The item that was added</param>
        /// <param name="index">The index where the item was inserted</param>
        event Action<TValueType, int> ItemAdded;

        /// <summary>
        /// Raised when an item is removed from the collection.
        /// </summary>
        /// <param name="item">The item that was removed</param>
        /// <param name="index">The index where the item was located</param>
        event Action<TValueType, int> ItemRemoved;

        /// <summary>
        /// Raised when an item at a specific index is replaced with a different item.
        /// </summary>
        /// <param name="oldItem">The item that was replaced</param>
        /// <param name="newItem">The new item at that index</param>
        /// <param name="index">The index where the replacement occurred</param>
        event Action<TValueType, TValueType, int> ItemReplaced;

        /// <summary>
        /// Raised when the collection is cleared (all items removed).
        /// </summary>
        event Action Cleared;
    }
}
