using Microsoft.Extensions.Options;
using System;

namespace Feralnex.Sharp.Collections
{
    public static partial class Singletons
    {
        private class Instance<TSingleton> : ISingleton
            where TSingleton : class
        {
            public Type Type { get; }
            public object Content { get; }

            public Instance(TSingleton singleton)
            {
                Type = typeof(TSingleton);
                Content = singleton;
            }
        }
    }
}
