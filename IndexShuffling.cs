using CrawfisSoftware.Extensions;

using System;
using System.Collections.Generic;
using System.Linq;

namespace CrawfisSoftware.Collections
{
    /// <summary>
    /// Static class for creating arrays of indices via shuffling, random selection, and replication.
    /// Provides various strategies for generating index arrays including shuffle without duplicates,
    /// random selection with possible duplicates, and replicated single index selection.
    /// </summary>
    public static class IndexShuffling
    {
        /// <summary>
        /// Generate a set (n=numberOfChoices) of indices for a set of size totalSetSize.
        /// </summary>
        /// <param name="random">A seeded random number generator.</param>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <param name="singleChoice">If true, a single random index is returned for all indices. Default is false.</param>
        /// <param name="noDuplicates">If true and totalSetSize > numberOfChoices, then the randomized indices will not have duplicates. Default is false. Ignored if singleChoice is true.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] GenerateChoices(System.Random random, int totalSetSize, int numberOfChoices, bool singleChoice = false, bool noDuplicates = false)
        {
            if (numberOfChoices == 0) return null;
            int[] indices;
            if (singleChoice)
            {
                indices = ReplicateRandomIndex(random, totalSetSize, numberOfChoices);
            }
            else if (noDuplicates)
            {
                return RandomShuffle(random, totalSetSize, numberOfChoices);
            }
            else
            {
                indices = RandomChoices(random, totalSetSize, numberOfChoices);
            }
            return indices;
        }

        /// <summary>
        /// Generate a set (n=numberOfChoices) of indices for a set of size totalSetSize, without duplicates if possible (totalSetSize > numberOfChoices).
        /// </summary>
        /// <param name="random">A seeded random number generator.</param>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] RandomShuffle(System.Random random, int totalSetSize, int numberOfChoices)
        {
            int[] allIndices = new int[totalSetSize];
            for (int i = 0; i < totalSetSize; i++)
                allIndices[i] = i;
            return allIndices.Shuffle(random).MakeInfinite().Take(numberOfChoices).ToArray();
        }

        /// <summary>
        /// Generate a set (n=numberOfChoices) of indices for a set of size totalSetSize. Without duplicates.
        /// </summary>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] RandomShuffle(int totalSetSize, int numberOfChoices)
        {
            System.Random random = new System.Random();
            return RandomShuffle(random, totalSetSize, numberOfChoices);
        }

        /// <summary>
        /// Generate a set (n=numberOfChoices) of indices for a set of size totalSetSize. With possible duplicates.
        /// </summary>
        /// <param name="random">A seeded random number generator.</param>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] RandomChoices(System.Random random, int totalSetSize, int numberOfChoices)
        {
            int[] indices = new int[numberOfChoices];
            for (int i = 0; i < numberOfChoices; i++)
                indices[i] = random.Next(0, totalSetSize);
            return indices;
        }

        /// <summary>
        /// Generate a set (n=numberOfChoices) of indices for a set of size totalSetSize. With possible duplicates.
        /// </summary>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] RandomChoices(int totalSetSize, int numberOfChoices)
        {
            System.Random random = new System.Random();
            return RandomChoices(random, totalSetSize, numberOfChoices);
        }

        /// <summary>
        /// Randomly pick an index from set of size totalSetSize. Return an array of size numberOfChoices with the same index.
        /// </summary>
        /// <param name="random">A seeded random number generator.</param>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] ReplicateRandomIndex(System.Random random, int totalSetSize, int numberOfChoices)
        {
            int[] indices = new int[numberOfChoices];
            //int sample = UnityEngine.Random.Range(0, count);
            int sample = random.Next(totalSetSize);
            for (int i = 0; i < numberOfChoices; i++)
                indices[i] = sample;
            return indices;
        }

        /// <summary>
        /// Randomly pick an index from set of size totalSetSize. Return an array of size numberOfChoices with the same index.
        /// </summary>
        /// <param name="totalSetSize">The maximum index of the set.</param>
        /// <param name="numberOfChoices">The desired number of indices to return.</param>
        /// <returns>An array of indices of size numberOfChoices.</returns>
        public static int[] ReplicateRandomIndex(int totalSetSize, int numberOfChoices)
        {
            System.Random random = new System.Random();
            return ReplicateRandomIndex(random, totalSetSize, numberOfChoices);
        }

        /// <summary>
        /// Interleave two sets of objects. The first set is placed at the locations specified by setOneLocations.
        /// </summary>
        /// <typeparam name="T">The type of objects.</typeparam>
        /// <param name="random">A seeded random number generator.</param>
        /// <param name="desiredSetSize">The desired number of objects to return.</param>
        /// <param name="setOneLocations">The indices in the desired set which should be from set  one.</param>
        /// <param name="setOne">A set of possible choices for set one.</param>
        /// <param name="setTwo">A set of possible choices for set two.</param>
        /// <param name="setOneSingleSelector">If true, use the same set one wherever needed for set one. Default is false.</param>
        /// <param name="setTwoSingleSelector">If true, use the same set two wherever needed for set two. Default is false.</param>
        /// <param name="allowRepeats">If false, the sets will be shuffled to avoid duplicates. Default is true.</param>
        /// <returns>An array of objects of type <typeparamref name="T"/></returns>
        public static T[] InterleaveSets<T>(System.Random random, int desiredSetSize, int[] setOneLocations, IList<T> setOne, IList<T> setTwo,
            bool setOneSingleSelector = false, bool setTwoSingleSelector = false, bool allowRepeats = true)
        {
            var intertwinedSet = new T[desiredSetSize];
            int[] setOneConfigurations = GenerateChoices(random, setOne.Count, setOneLocations.Length, setOneSingleSelector, allowRepeats);
            int[] setTwoConfigurations = GenerateChoices(random, setTwo.Count, desiredSetSize - setOneLocations.Length, setTwoSingleSelector, allowRepeats);
            int[] setOneMarking = new int[desiredSetSize];
            int setOneIndex = 0;
            foreach (int index in setOneLocations)
            {
                intertwinedSet[index] = setOne[setOneConfigurations[setOneIndex++]];
                setOneMarking[index] = -1;
            }
            int setTwoIndex = 0;
            for (int index = 0; index < desiredSetSize; index++)
            {
                if (setOneMarking[index] == 0)
                    intertwinedSet[index] = setTwo[setTwoConfigurations[setTwoIndex++]];
            }

            return intertwinedSet;
        }
    }
}