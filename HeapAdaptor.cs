using System;
using System.Collections.Generic;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// A wrapper that adapts a <see cref="Heap{T}"/> to an <see cref="IPriorityCollection{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    [Serializable]
    public class HeapAdaptor<T> : Heap<T>, IPriorityCollection<T>
    {
        #region Constructors

        /// <summary>
        /// Default constructor.
        /// </summary>
        public HeapAdaptor() : base() { }

        /// <summary>
        /// Constructor specifying an initial heap size.
        /// </summary>
        /// <param name="capacity">The initial capacity for the heap.</param>
        public HeapAdaptor(int capacity) : base(capacity) { }

        /// <summary>
        /// Constructor specifying an initial size and a comparer.
        /// </summary>
        /// <param name="capacity">The initial capacity for the heap.</param>
        /// <param name="comparer">The comparer to use for ordering elements.</param>
        public HeapAdaptor(int capacity, IComparer<T> comparer) : base(capacity, comparer) { }

        #endregion

        #region IPriorityCollection<T> Implementation

        /// <summary>
        /// Gets the next element in the heap.
        /// </summary>
        /// <returns>The next item in the heap.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the heap is empty.
        /// </exception>
        public T GetNext() => RemoveRoot();

        /// <summary>
        /// Gets the next item from the heap without removing it.
        /// </summary>
        /// <returns>The next item from the heap.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the heap is empty.
        /// </exception>
        public T Peek() => Root;

        /// <summary>
        /// Adds the item to the heap.
        /// </summary>
        /// <param name="item">The item to insert into the heap.</param>
        public void Put(T item) => Add(item);

        /// <summary>
        /// Checks whether the collection is full.
        /// </summary>
        /// <returns>Always returns false, as the heap can grow as needed.</returns>
        public bool IsFull() => false;

        #endregion
    }
}