using System;
using System.Collections.Generic;
using System.Numerics;

namespace GenericsPractical
{
    public static class Utils
    {
        // 1
        public static T Max<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;
            if (b.CompareTo(max) > 0) max = b;
            if (c.CompareTo(max) > 0) max = c;
            return max;
        }

        // 2
        public static T Min<T>(T a, T b, T c) where T : IComparable<T>
        {
            T min = a;
            if (b.CompareTo(min) < 0) min = b;
            if (c.CompareTo(min) < 0) min = c;
            return min;
        }

        // 3
        public static T Sum<T>(T[] array) where T : struct, IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
        {
            T sum = T.AdditiveIdentity;
            foreach (T item in array)
            {
                sum += item;
            }
            return sum;
        }

        // 6
        public static List<T> FilterByTwoCriteria<T>(IEnumerable<T> collection,
            Predicate<T> criteria1,
            Predicate<T> criteria2)
        {
            List<T> result = new List<T>();

            foreach (T item in collection)
            {
                if (criteria1(item) && criteria2(item))
                    result.Add(item);
            }

            return result;
        }
    }
}