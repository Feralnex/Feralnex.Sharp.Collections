using System;

namespace Feralnex.Sharp.Collections
{
    public static partial class SegmentSettings
    {
        public static int Size { get; }

        static SegmentSettings()
        {
            if (Settings.DangerousTryGet(out SegmentOptions? options))
                Size = options!.Size > 0 ? options!.Size : IntPtr.Size * Constants.ByteSizeInBits;
            else
                Size = IntPtr.Size * Constants.ByteSizeInBits;
        }
    }
}
