namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Specifies the type of priority collection implementation to create.
    /// </summary>
    public enum PriorityCollectionType
    {
        /// <summary>
        /// A circular buffer implementation with fixed capacity.
        /// </summary>
        RingBuffer,

        /// <summary>
        /// A heap-based priority queue implementation.
        /// </summary>
        Heap,

        /// <summary>
        /// A standard FIFO queue implementation.
        /// </summary>
        Queue,

        /// <summary>
        /// A LIFO stack implementation.
        /// </summary>
        Stack,

        /// <summary>
        /// A buffer that retains the most recently added item.
        /// </summary>
        CurrentState
    }
}