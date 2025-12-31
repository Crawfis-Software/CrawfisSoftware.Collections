namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Provides a Factory Method to construct a concrete 
    /// <see cref="IPriorityCollection{T}"/> instance.
    /// </summary>
    public static class PriorityCollectionFactory
    {
        /// <summary>
        /// Creates a concrete <see cref="IPriorityCollection{T}"/> instance.
        /// </summary>
        /// <typeparam name="T">Specifies the type of elements in the collection.</typeparam>
        /// <param name="collectionType">The type of priority collection to create.</param>
        /// <param name="capacity">The initial number of elements that the 
        /// <see cref="IPriorityCollection{T}"/> can contain.</param>
        /// <returns>An instance of an <see cref="IPriorityCollection{T}"/>.</returns>
        public static IPriorityCollection<T> CreateCollection<T>(PriorityCollectionType collectionType, int capacity)
        {
            switch (collectionType)
            {
                case PriorityCollectionType.RingBuffer:
                    return new RingBuffer<T>(capacity);
                case PriorityCollectionType.Heap:
                    return new HeapAdaptor<T>(capacity);
                case PriorityCollectionType.Queue:
                    return new QueueAdaptor<T>(capacity);
                case PriorityCollectionType.Stack:
                    return new StackAdaptor<T>(capacity);
                case PriorityCollectionType.CurrentState:
                    return new StickyBuffer<T>();
                default:
                    return new HeapAdaptor<T>(capacity);
            }
        }
    }
}