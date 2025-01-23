using System;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// A 2D array with an event to notify you every time the array is possibly changed.
    /// </summary>
    /// <typeparam name="T">The type of the underlying 2D array.</typeparam>
    public class Instrumented2DArray<T>
    {
        /// <summary>
        /// The underlying 2D array.
        /// </summary>
        protected T[,] array2D;

        /// <summary>
        /// An event to notify you every time the array is possibly changed.
        /// </summary>
        public event Action<int, int, T, T> ValueChanged;
        /// <summary>
        /// Get or set the value at the specified column and row.
        /// </summary>
        /// <param name="column">The column.</param>
        /// <param name="row">The row.</param>
        /// <returns>The value at this location.</returns>
        public T this[int column, int row]
        {
            get { return array2D[column, row]; }
            set
            {
                ValueChanged?.Invoke(row, column, value, array2D[column, row]);
                array2D[column, row] = value;
            }
        }

        /// <summary>
        /// Get a 2D array of T.
        /// </summary>
        /// <returns>A 2D array.</returns>
        public T[,] GetArray()
        {
            return array2D;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="width">The width of the 2D array.</param>
        /// <param name="height">The height of the 2D array.</param>
        public Instrumented2DArray(int width, int height)
        {
            array2D = new T[width, height];
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="directions">A 2D array of type T.</param>
        public Instrumented2DArray(T[,] directions)
        {
            array2D = directions;
        }

        /// <summary>
        /// Replace the underlying data with a new 2D array. Shallow copy.
        /// </summary>
        /// <param name="newDirections">An array of type T.</param>
        public void ReplaceArray(T[,] newDirections)
        {
            array2D = newDirections;
        }
        /// <summary>
        /// Get the length of the array in the specified dimension.
        /// </summary>
        /// <param name="dimension">Either 0 or 1.</param>
        /// <returns>The length.</returns>
        public int GetLength(int dimension)
        {
            return array2D.GetLength(dimension);
        }
    }
}