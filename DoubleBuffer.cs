namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Implements a simple double-buffer mechanism for single-threaded scenarios.
    /// </summary>
    /// <typeparam name="T">Specifies the type of buffers. Can be any type, not just collections.</typeparam>
    /// <remarks>
    /// <para><strong>Thread Safety:</strong> This class is NOT thread-safe. For multi-threaded scenarios, 
    /// use <see cref="DoubleBufferGated{T}"/> instead.</para>
    /// <para><strong>Design Pattern:</strong> Simple buffer swapping without synchronization.</para>
    /// <para><strong>Use Cases:</strong></para>
    /// <list type="bullet">
    ///   <item>Single-threaded producer-consumer patterns</item>
    ///   <item>Graphics rendering (e.g., front buffer for display, back buffer for drawing)</item>
    ///   <item>Data processing pipelines where no concurrent access occurs</item>
    ///   <item>Any scenario requiring alternating between two objects</item>
    /// </list>
    /// <para><strong>Type Parameter:</strong> While commonly used with buffer types like 
    /// <c>IPriorityCollection</c> or <c>QueueAdaptor</c>, <typeparamref name="T"/> can be any type.</para>
    /// </remarks>
    /// <example>
    /// Typical usage pattern:
    /// <code>
    /// var buffers = new DoubleBuffer&lt;List&lt;int&gt;&gt;(new List&lt;int&gt;(), new List&lt;int&gt;());
    /// 
    /// while (processing) {
    ///     // Fill the back buffer
    ///     List&lt;int&gt; backBuffer = buffers.Back;
    ///     ProduceData(backBuffer);
    ///     
    ///     // Swap buffers
    ///     buffers.SwapBuffers();
    ///     
    ///     // Process the front buffer (which was just the back buffer)
    ///     List&lt;int&gt; frontBuffer = buffers.Front;
    ///     ConsumeData(frontBuffer);
    ///     
    ///     // Clear the new back buffer for next iteration
    ///     buffers.Back.Clear();
    /// }
    /// </code>
    /// </example>
    /// <seealso cref="DoubleBufferGated{T}"/>
    public class DoubleBuffer<T>
    {
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="DoubleBuffer{T}"/> class.
        /// </summary>
        /// <param name="buffer1">The first buffer. Initially assigned as the front buffer.</param>
        /// <param name="buffer2">The second buffer. Initially assigned as the back buffer.</param>
        public DoubleBuffer(T buffer1, T buffer2)
        {
            this.buffer1 = buffer1;
            this.buffer2 = buffer2;
            front = buffer1;
            back = buffer2;
        }
        #endregion

        #region Public interface
        /// <summary>
        /// Swaps the front and back buffers.
        /// </summary>
        /// <remarks>
        /// <para>After this operation:</para>
        /// <list type="bullet">
        ///   <item>What was <see cref="Front"/> becomes <see cref="Back"/></item>
        ///   <item>What was <see cref="Back"/> becomes <see cref="Front"/></item>
        /// </list>
        /// <para><strong>Not thread-safe:</strong> This operation performs simple reference swapping 
        /// with no synchronization. Concurrent calls will cause race conditions.</para>
        /// </remarks>
        public void SwapBuffers()
        {
            T buffer = front;
            front = back;
            back = buffer;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Gets the current front buffer.
        /// </summary>
        /// <value>The buffer currently designated as "front".</value>
        /// <remarks>
        /// Typically used to access the buffer that was just filled and is ready for processing.
        /// </remarks>
        public T Front
        {
            get { return front; }
        }

        /// <summary>
        /// Gets the current back buffer.
        /// </summary>
        /// <value>The buffer currently designated as "back".</value>
        /// <remarks>
        /// Typically used to fill the buffer before swapping it to become the front buffer.
        /// </remarks>
        public T Back
        {
            get { return back; }
        }
        #endregion

        #region Member variables
        /// <summary>
        /// The buffer currently designated as "front".
        /// </summary>
        private T front;

        /// <summary>
        /// The buffer currently designated as "back".
        /// </summary>
        private T back;

        /// <summary>
        /// Reference to the first buffer instance (for potential reset functionality, currently unused).
        /// </summary>
        private T buffer1;

        /// <summary>
        /// Reference to the second buffer instance (for potential reset functionality, currently unused).
        /// </summary>
        private T buffer2;
        #endregion
    }
}