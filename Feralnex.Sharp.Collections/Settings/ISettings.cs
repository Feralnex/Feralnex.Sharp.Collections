using System;

namespace Feralnex.Sharp.Collections
{
    public static partial class Settings
    {
        private interface ISettings
        {
            Type Type { get; }
            object Content { get; }
        }
    }
}
