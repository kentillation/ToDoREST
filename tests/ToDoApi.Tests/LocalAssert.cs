using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace ToDoApi.tests.ToDoApi.Tests
{
    internal static class Assert
    {
        public static void Equal(HttpStatusCode expected, HttpStatusCode actual)
        {
            if (!expected.Equals(actual))
                throw new System.Exception($"Assert.Equal Failure. Expected: {expected}. Actual: {actual}.");
        }

        public static void Equal(string? expected, string? actual)
        {
            if (!object.Equals(expected, actual))
                throw new System.Exception($"Assert.Equal Failure. Expected: {expected}. Actual: {actual}.");
        }

        public static void True(bool condition)
        {
            if (!condition) throw new System.Exception("Assert.True Failure.");
        }

        public static void Single<T>(IEnumerable<T> collection)
        {
            if (collection == null) throw new System.Exception("Assert.Single Failure. Collection was null.");
            if (collection.Count() != 1) throw new System.Exception($"Assert.Single Failure. Expected single element but found {collection.Count()}.");
        }
    }
}
