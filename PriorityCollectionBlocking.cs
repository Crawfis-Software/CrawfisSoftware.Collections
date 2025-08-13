using System;
using System.Threading;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Represents a first-in, first-out collection of objects with thread synchronization.
    /// This class blocks the thread when adding an item if the buffer is full, and
    /// blocks the thread when removing an item if the buffer is empty.
    /// </summary>
    /// <typeparam name="T">Specifies the type of elements in the collection.</typeparam>
    /// <remarks>This class is thread-safe.</remarks>
    public class PriorityCollectionBlocking<T> : IPriorityCollection<T>
    {
        private const int DefaultCapacity = 16;
        private const int DefaultSleepTime = 10;
        private readonly IPriorityCollection<T> _buffer;
        private readonly object _syncLock = new object();
        private bool _quitting;
        private readonly int _sleepTime;
        private readonly int _capacity;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PriorityCollectionBlocking{T}"/> class
        /// that is empty and has the default initial capacity.
        /// </summary>
        public PriorityCollectionBlocking() : this("RingBuffer", DefaultCapacity) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PriorityCollectionBlocking{T}"/> class
        /// that is empty and has the specified initial capacity.
        /// </summary>
        /// <param name="bufferType">A string descriptor for the buffer type.</param>
        /// <param name="capacity">The initial capacity for the collection.</param>
        /// <param name="sleepTime">Time in ms to sleep after signaling quit.</param>
        public PriorityCollectionBlocking(string bufferType, int capacity, int sleepTime = DefaultSleepTime)
        {
            _buffer = PriorityCollectionFactory.CreateCollection<T>(bufferType, capacity);
            _sleepTime = sleepTime;
            _capacity = capacity;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the number of elements contained in the collection.
        /// </summary>
        public int Count
        {
            get
            {
                lock (_syncLock)
                {
                    return _buffer.Count;
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Signal any blocked threads to quit.
        /// </summary>
        /// <remarks>This routine is thread-safe.</remarks>
        public void Quit()
        {
            lock (_syncLock)
            {
                _quitting = true;
                Monitor.PulseAll(_syncLock);
            }

            Thread.Sleep(_sleepTime);
        }

        #endregion

        #region IPriorityCollection<T> Implementation

        /// <summary>
        /// Removes and returns the next item from the collection.
        /// </summary>
        /// <returns>The next item in the collection.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if a GetNext operation is attempted after calling Quit.
        /// </exception>
        /// <remarks>This routine is thread-safe and will block if the collection is empty.</remarks>
        public T GetNext()
        {
            lock (_syncLock)
            {
                while (!_quitting && (_buffer.Count == 0))
                {
                    Monitor.Wait(_syncLock);
                }

                if (_quitting)
                {
                    throw new InvalidOperationException("Cannot get next item - collection is in quitting state.");
                }

                T item = _buffer.GetNext();
                Monitor.PulseAll(_syncLock); // Signal waiting threads that might be waiting for space
                return item;
            }
        }

        /// <summary>
        /// Returns the next item that would be returned by GetNext without removing it.
        /// </summary>
        /// <returns>The next item that would be returned by GetNext.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if a Peek operation is attempted after calling Quit or when the collection is empty.
        /// </exception>
        /// <remarks>This routine is thread-safe but unlike GetNext will not block if empty.</remarks>
        public T Peek()
        {
            lock (_syncLock)
            {
                if (_quitting)
                {
                    throw new InvalidOperationException("Cannot peek - collection is in quitting state.");
                }

                if (_buffer.Count == 0)
                {
                    throw new InvalidOperationException("Cannot peek - collection is empty.");
                }

                return _buffer.Peek();
            }
        }

        /// <summary>
        /// Adds an item to the collection.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if a Put operation is attempted after calling Quit.
        /// </exception>
        /// <remarks>This routine is thread-safe and will block if the buffer is full.</remarks>
        public void Put(T item)
        {
            lock (_syncLock)
            {
                while (!_quitting && IsFull())
                {
                    Monitor.Wait(_syncLock);
                }

                if (_quitting)
                {
                    throw new InvalidOperationException("Cannot put item - collection is in quitting state.");
                }

                _buffer.Put(item);
                Monitor.Pulse(_syncLock); // Signal a waiting consumer
            }
        }

        /// <summary>
        /// Clear the buffer.
        /// </summary>
        /// <remarks>This routine is thread-safe.</remarks>
        public void Clear()
        {
            lock (_syncLock)
            {
                _buffer.Clear();
                Monitor.PulseAll(_syncLock); // Signal waiting producers
            }
        }

        /// <summary>
        /// Checks whether the collection is full.
        /// </summary>
        /// <returns>True if the collection is full. False otherwise.</returns>
        public bool IsFull()
        {
            lock (_syncLock)
            {
                return _buffer.IsFull();
            }
        }

        #endregion
    }
}