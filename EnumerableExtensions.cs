using System;
using System.Collections.Generic;
using System.Linq;

namespace CrawfisSoftware.Extensions
{
    /// <summary>
    /// Static class of extensions for IEnumerable and IList.
    /// </summary>
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Enumerates a list in a random order.
        /// </summary>
        /// <typeparam name="T">Generic type of the list elements</typeparam>
        /// <param name="finiteList">A list.</param>
        /// <param name="random">Optional random number generator.</param>
        /// <returns>An enumeration of the list elements.</returns>
        public static IEnumerable<T> Shuffle<T>(this IList<T> finiteList, Random random = null)
        {
            //random ??= new System.Random();
            if (random == null) random = new Random();

            int count = finiteList.Count;
            var permutation = new int[count];
            for (int i = 0; i < count; i++)
            {
                int index = random.Next(i + 1);
                if (index != i)
                    permutation[i] = permutation[index];
                permutation[index] = i;
            }

            for (int j = 0; j < count; j++)
            {
                yield return finiteList[permutation[j]];
            }
        }

        /// <summary>
        /// Repeatedly enumerates a set
        /// </summary>
        /// <param name="possibleFiniteSet">A stream of objects of type T.</param>
        /// <returns>An infinite stream with the finiteSet repeated.</returns>
        /// <seealso cref="TakeWithRepeats()"/>
        public static IEnumerable<T> MakeInfinite<T>(this IEnumerable<T> possibleFiniteSet)
        {
            while (true)
            {
                foreach (T position in possibleFiniteSet)
                {
                    yield return position;
                }
            }
        }

        /// <summary>
        /// Returns either a finite set or the first N items
        /// </summary>
        /// <param name="stream">A stream of objects of type T.</param>
        /// <param name="maxSetSize">Limit the resulting output to this size. Default is 1,000.</param>
        /// <returns>A finite stream.</returns>
        /// <seealso cref="TakeWithRepeats()"/>
        public static IEnumerable<T> MakeFinite<T>(this IEnumerable<T> stream, int maxSetSize = 1000)
        {
            int count = 0;
            foreach (T position in stream)
            {
                if (count >= maxSetSize) break;
                yield return position;
                count++;
            }
        }

        /// <summary>
        /// Creates a finite stream by repeating if necessary another stream.
        /// </summary>
        /// <param name="numberOfSamples">The max number of objects to enumerate.</param>
        /// <param name="stream">A stream of type T</param>
        /// <returns>A stream of type T</returns>
        /// <remarks>Equivalent to using LINQ's Take(numberOfSamples) with MakeInfinite(finiteSet).</remarks>
        public static IEnumerable<T> TakeWithRepeats<T>(this IEnumerable<T> stream, int numberOfSamples)
        {
            return stream.MakeInfinite().Take(numberOfSamples);
        }
        /// <summary>
        /// Performs a n-Cartesian product (or cross product) from the 
        /// set of sets passed in. 
        /// </summary>
        /// <typeparam name="T">The type of the elements in the sets.</typeparam>
        /// <param name="inputs">A set, N of sets.</param>
        /// <returns>A set of N-dimensional sets.</returns>
        /// <example>{a,b} x {c,d} => {(a,c), (a,d), (b,c), (b,d)}</example>
        /// <seealso cref="CartesianProduct{T}(IEnumerable{T}[])"/>
        public static IEnumerable<IEnumerable<T>> CartesianProduct<T>(
            IEnumerable<IEnumerable<T>> inputs)
        {
            return inputs.Aggregate(
                Enumerable.Empty<T>().EnumerableFrom(),
                (oldCoordinate, newCoordinate) =>
                    from cartesianProductInSoFar in oldCoordinate
                    from item in newCoordinate
                    select cartesianProductInSoFar.Append(item));
        }
        /// <summary>
        /// Performs a n-Cartesian product (or cross product) from the 
        /// set of sets passed in. 
        /// </summary>
        /// <typeparam name="T">The type of the elements in the sets.</typeparam>
        /// <param name="inputs">A list of sets.</param>
        /// <returns>A set of N-dimensional sets.</returns>
        /// <example>{a,b} x {c,d} => {(a,c), (a,d), (b,c), (b,d)}</example>
        /// <seealso cref="CartesianProduct{T}(IEnumerable{IEnumerable{T}})"/>
        public static IEnumerable<IEnumerable<T>> CartesianProduct<T>(
            params IEnumerable<T>[] inputs)
        {
            return inputs.Aggregate(
                Enumerable.Empty<T>().EnumerableFrom(),
                (oldCoordinate, newCoordinate) =>
                    from cartesianProductInSoFar in oldCoordinate
                    from item in newCoordinate
                    select cartesianProductInSoFar.Append(item));
        }
        /// <summary>
        /// Creates a new IEnumerable by adding the passed in item to the old IEnumerable.
        /// </summary>
        /// <typeparam name="T">A generic type for the IEnumerable and item.</typeparam>
        /// <param name="currentList">The existing list of size N.</param>
        /// <param name="newItem">The new item to add to the list.</param>
        /// <returns>A new list of size N+1 containing the newItem.</returns>
        public static IEnumerable<T> Append<T>(this IEnumerable<T> currentList, T newItem)
        {
            IEnumerable<T> itemAsSequence = new T[] { newItem };
            return currentList.Concat(itemAsSequence);
        }
        /// <summary>
        /// Converts a list of Enum flags to a combined Flag Enum (a Union of the Flags).
        /// </summary>
        /// <typeparam name="T">Must be a Flag Enum</typeparam>
        /// <param name="values">The list of Enum values to combine.</param>
        /// <returns></returns>
        /// <example>Direction[] enums = new[] { Direction.N, Direction.S };
        ///          Direction flags = enums.EnumFlagUnion(); // Direction.N | Direction.S
        /// </example>
        public static T EnumFlagUnion<T>(this IEnumerable<T> values) where T : System.Enum
        {
            int builtValue = 0;
            foreach (var item in values)
            {
                builtValue |= Convert.ToInt32(item);
            }
            T result = (T)Enum.ToObject(typeof(T), builtValue);
            if (System.Enum.IsDefined(typeof(T), result)) return result;
            throw new ArgumentException("The values do not represent a valid flag combination.");
        }
        //public static T EnumFlagUnion<T>(this IEnumerable<T> values) where T : struct, IConvertible
        //{
        //    if (!typeof(T).IsEnum)
        //        throw new ArgumentException("E must be of type Enum and must be have an attribute of Flag.");

        //    int builtValue = 0;
        //    foreach (T value in Enum.GetValues(typeof(T)))
        //    {
        //        if (values.Contains(value))
        //            builtValue |= Convert.ToInt32(value);
        //    }
        //    return (T)Enum.Parse(typeof(T), builtValue.ToString());
        //}

        /// <summary>
        /// Returns a list of individual Enum values from a Enum Flag.
        /// </summary>
        /// <typeparam name="T">Needs to be an Enum</typeparam>
        /// <param name="flags">The bits or Flags of the Enum to enumerate.</param>
        /// <returns>Each flag that is "set" or turned on in the Flag Enum.</returns>
        /// <example>Direction directionFlags = Direction.N | Direction.E | Direction.S;
        ///          Direction[] directionList = flags.EnumFlagSubsets().ToArray();
        ///          { Direction.N, Direction.E, Direction.S }
        /// </example>
        public static IEnumerable<T> EnumFlagSubsets<T>(this T flags) where T : System.Enum //struct, IConvertible
        {
            if (!typeof(T).IsEnum)
                throw new ArgumentException("E must be of type Enum and must be have an attribute of Flag.");

            // If the enum does not have [Flags], just return the value itself as a single-element list
            var hasFlags = typeof(T).GetCustomAttributes(typeof(FlagsAttribute), false).Length > 0;
            if (!hasFlags)
            {
                yield return flags;
                yield break;
            }

            int inputInt = (int)(object)(T)flags;
            foreach (T value in Enum.GetValues(typeof(T)))
            {
                if (flags.HasFlag(value))
                    yield return value;
            }
        }
        //public static IEnumerable<T> EnumFlagSubsets<T>(this T flags) where T : struct, IConvertible
        //{
        //    if (!typeof(T).IsEnum)
        //        throw new ArgumentException("E must be of type Enum and must be have an attribute of Flag.");

        //    int inputInt = (int)(object)flags;
        //    foreach (T value in Enum.GetValues(typeof(T)))
        //    {
        //        int valueInt = (int)(object)value;
        //        if (0 != (valueInt & inputInt))
        //            yield return value;
        //    }
        //}
        private static IEnumerable<T> EnumerableFrom<T>(this T item)
        {
            yield return item;
        }
    }
}