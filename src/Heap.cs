/*  
 Copyright 2007 The NGenerics Team  
 (http://www.codeplex.com/NGenerics/Wiki/View.aspx?title=Team)

 This program is licensed under the Microsoft Permissive License (Ms-PL).  You should 
 have received a copy of the license along with the source code.  If not, an online copy
 of the license can be found at http://www.codeplex.com/NGenerics/Project/License.aspx.
*/


using System;
using System.Collections;
using System.Collections.Generic;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// An implementation of a binary heap data structure.
    /// </summary>
    /// <typeparam name="T">The type of item stored in the heap.</typeparam>
    [Serializable]
    public class Heap<T> : ICollection<T>
    {
        #region Fields

        private readonly List<T> _data;
        private IComparer<T> _comparerToUse;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Heap{T}"/> class.
        /// </summary>
        public Heap() : this(Comparer<T>.Default) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Heap{T}"/> class with a specified capacity.
        /// </summary>
        /// <param name="capacity">The initial capacity of the heap.</param>
        public Heap(int capacity) : this(capacity, Comparer<T>.Default) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Heap{T}"/> class with a specified comparer.
        /// </summary>
        /// <param name="comparer">The comparer to use for ordering elements.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="comparer"/> is null.</exception>
        public Heap(IComparer<T> comparer)
        {
            _comparerToUse = comparer ?? throw new ArgumentNullException(nameof(comparer));

            _data = new List<T>();
            _data.Add(default); // Add a dummy item so our indexing starts at 1
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Heap{T}"/> class with a specified capacity and comparer.
        /// </summary>
        /// <param name="capacity">The initial capacity of the heap.</param>
        /// <param name="comparer">The comparer to use for ordering elements.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="comparer"/> is null.</exception>
        public Heap(int capacity, IComparer<T> comparer)
        {
            _comparerToUse = comparer ?? throw new ArgumentNullException(nameof(comparer));

            _data = new List<T>(capacity + 1); // +1 for the dummy item
            _data.Add(default); // Add a dummy item so our indexing starts at 1
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the smallest item in the heap (located at the root).
        /// </summary>
        /// <returns>The value of the root of the Heap.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the heap is empty.</exception>
        public T Root
        {
            get
            {
                if (Count == 0)
                {
                    throw new InvalidOperationException("Heap is empty.");
                }

                return _data[1];
            }
        }

        /// <summary>
        /// Gets or sets the object used to compare items in the heap.
        /// </summary>
        public IComparer<T> ComparerToUse
        {
            get => _comparerToUse;
            set
            {
                if (_comparerToUse != value)
                {
                    _comparerToUse = value ?? throw new ArgumentNullException(nameof(value));
                    Clear();
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Removes the smallest item in the heap (located at the root).
        /// </summary>
        /// <returns>The value contained in the root of the Heap.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the heap is empty.</exception>
        public T RemoveRoot()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Heap is empty");
            }

            // The minimum item to return.
            T minimum = _data[1];

            // The last item in the heap
            T last = _data[Count];
            _data.RemoveAt(Count);

            // If there's still items left in this heap, re-heapify it.
            if (Count > 0)
            {
                // Re-heapify the binary tree to conform to the heap property 
                int counter = 1;

                while ((counter * 2) < (_data.Count))
                {
                    int child = counter * 2;

                    if (((child + 1) < (_data.Count)) &&
                        (_comparerToUse.Compare(_data[child + 1], _data[child]) < 0))
                    {
                        child++;
                    }

                    if (_comparerToUse.Compare(last, _data[child]) <= 0)
                    {
                        break;
                    }

                    _data[counter] = _data[child];
                    counter = child;
                }

                _data[counter] = last;
            }

            return minimum;
        }

        #endregion

        #region ICollection<T> Implementation

        /// <summary>
        /// Gets the number of elements contained in the <see cref="ICollection{T}"/>.
        /// </summary>
        public int Count => _data.Count - 1;

        /// <summary>
        /// Gets a value indicating whether the <see cref="ICollection{T}"/> is read-only.
        /// </summary>
        public bool IsReadOnly => false;

        /// <summary>
        /// Adds an item to the <see cref="ICollection{T}"/>.
        /// </summary>
        /// <param name="item">The object to add to the <see cref="ICollection{T}"/>.</param>
        public void Add(T item)
        {
            // Add a dummy to the end of the list (it will be replaced)
            _data.Add(default);

            int counter = _data.Count - 1;

            while ((counter > 1) && (_comparerToUse.Compare(_data[counter / 2], item) > 0))
            {
                _data[counter] = _data[counter / 2];
                counter /= 2;
            }

            _data[counter] = item;
        }

        /// <summary>
        /// Determines whether the <see cref="ICollection{T}"/> contains a specific value.
        /// </summary>
        /// <param name="item">The object to locate in the <see cref="ICollection{T}"/>.</param>
        /// <returns>true if item is found in the <see cref="ICollection{T}"/>; otherwise, false.</returns>
        public bool Contains(T item) => _data.Contains(item);

        /// <summary>
        /// Copies the elements of the <see cref="ICollection{T}"/> to an <see cref="Array"/>, starting at a particular <see cref="Array"/> index.
        /// </summary>
        /// <param name="array">The one-dimensional <see cref="Array"/> that is the destination of the elements copied from <see cref="ICollection{T}"/>.</param>
        /// <param name="arrayIndex">The zero-based index in array at which copying begins.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="array"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the available space in the destination array is insufficient.</exception>
        public void CopyTo(T[] array, int arrayIndex)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if ((array.Length - arrayIndex) < Count)
            {
                throw new ArgumentException("There is not enough space in the targeted array.");
            }

            for (int i = 1; i < _data.Count; i++)
            {
                array[arrayIndex++] = _data[i];
            }
        }

        /// <summary>
        /// Clears all the objects in this instance.
        /// </summary>
        public void Clear()
        {
            // Clears all objects in this instance except the first dummy one.
            if (_data.Count > 1)
                _data.RemoveRange(1, _data.Count - 1);
        }

        /// <summary>
        /// Removes the first occurrence of a specific object from the <see cref="ICollection{T}"/>.
        /// </summary>
        /// <param name="item">The object to remove from the <see cref="ICollection{T}"/>.</param>
        /// <returns>
        /// Always throws NotSupportedException as this operation is not supported on a heap.
        /// </returns>
        /// <exception cref="NotSupportedException">Always thrown as remove is not supported.</exception>
        bool ICollection<T>.Remove(T item) => throw new NotSupportedException("Cannot remove arbitrary items from a heap.");

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An <see cref="IEnumerator{T}"/> that can be used to iterate through the collection.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 1; i < _data.Count; i++)
            {
                yield return _data[i];
            }
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>An <see cref="IEnumerator"/> that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion
    }
}