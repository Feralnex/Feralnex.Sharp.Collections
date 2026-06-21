using System;

namespace Feralnex.Sharp.Collections
{
    public static partial class Singletons
    {
        private interface ISingleton
        {
            Type Type { get; }
            object Content { get; }
        }
    }
}
