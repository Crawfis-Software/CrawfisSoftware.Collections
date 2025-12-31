using System;
using System.Threading;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Represents a first-in, first-out collection of objects. It is based on
    /// a concrete implementation of the <see cref="IPriorityCollection{T}"/> 
    /// interface. This class
    /// blocks the thread when adding an item (enqueue) if the buffer is full, and
    /// blocks the thread when removing an item (dequeue) if the buffer is empty.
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
        /// Initializes a new instance of the PriorityCollectionBlocking{T}
        /// class that wraps the specified priority collection.
        /// </summary>
        /// <param name="innerCollection">The underlying priority collection to wrap with blocking behavior.</param>
        /// <exception cref="System.ArgumentNullException">Thrown when innerCollection is null.</exception>
        /// <remarks>
        /// <para>WARNING: The caller must not retain or access the <paramref name="innerCollection"/> reference 
        /// after passing it to this constructor. External modifications to the collection will bypass this 
        /// class's synchronization mechanisms and violate thread-safety guarantees.</para>
        /// <para>For guaranteed thread-safety, use the parameterless constructor or the constructor that 
        /// accepts collectionType and capacity parameters, which create internal collections that cannot be 
        /// accessed externally.</para>
        /// </remarks>
        public PriorityCollectionBlocking(IPriorityCollection<T> innerCollection)
        {
            buffer = innerCollection ?? throw new System.ArgumentNullException(nameof(innerCollection));
        }

        /// <summary>
        /// Initializes a new instance of the PriorityCollectionBlocking{T}
        /// class that is empty and has the default initial capacity.
        /// </summary>
        public PriorityCollectionBlocking() : this(PriorityCollectionFactory.createQueue<T>(PriorityCollectionType.RingBuffer, defaultCapacity))
        {
            _buffer = PriorityCollectionFactory.CreateCollection<T>(bufferType, capacity);
            _sleepTime = sleepTime;
            _capacity = capacity;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Initializes a new instance of the PriorityCollectionBlocking{T}
        /// class that is empty and has the specified initial capacity.
        /// </summary>
        /// <param name="collectionType">The type of priority collection to use as the underlying buffer.</param>
        /// <param name="capacity">The initial number of elements that the PriorityCollectionBlocking{T} can contain.</param>
        /// <seealso cref="PriorityCollectionFactory"/>
        public PriorityCollectionBlocking(PriorityCollectionType collectionType, int capacity)
            : this(PriorityCollectionFactory.createQueue<T>(collectionType, capacity))
        {
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Signal any blocked threads to quit.
        /// </summary>
        /// <remarks>This routine is thread-safe.</remarks>
        public void Quit()
        {
            lock (lockObject)
            {
                quitting = true;
                Monitor.PulseAll(lockObject);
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
            T item;
            lock (lockObject)
            {
                while (!_quitting && (_buffer.Count == 0))
                {
                    Monitor.Wait(_syncLock);
                }

                if (_quitting)
                {
                    Monitor.Wait(lockObject);
                }
                item = buffer.GetNext();
                Monitor.Pulse(lockObject);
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
            T item;
            lock (lockObject)
            {
                if (_quitting)
                {
                    Monitor.Wait(lockObject);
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
            lock (lockObject)
            {
                while (!_quitting && IsFull())
                {
                    Monitor.Wait(lockObject);
                }
                buffer.Put(item);
                Monitor.Pulse(lockObject);
            }
        }

        /// <summary>
        /// Checks whether the collection is full.
        /// </summary>
        /// <returns>True if the collection is full. False otherwise.</returns>
        /// <remarks>This routine is thread-safe.</remarks>
        public bool IsFull()
        {
            lock (lockObject)
            {
                return (buffer.IsFull());
            }
        }

        /// <summary>
        /// Clear the buffer.
        /// </summary>
        /// <remarks>This routine is thread-safe.</remarks>
        public void Clear()
        {
            lock (lockObject)
            {
                buffer.Clear();
                Monitor.PulseAll(lockObject);
            }
        }

        /// <summary>
        /// Checks whether the collection is full.
        /// </summary>
        /// <returns>True if the collection is full. False otherwise.</returns>
        public bool IsFull()
        {
            get { lock (lockObject) return buffer.Count; }
        }

        #region Member variables
        private readonly IPriorityCollection<T> buffer;
        private readonly object lockObject = new object();
        private volatile bool quitting = false;
        private const int sleepTime = 256;
        private const int defaultCapacity = 128;
        #endregion
    }
}