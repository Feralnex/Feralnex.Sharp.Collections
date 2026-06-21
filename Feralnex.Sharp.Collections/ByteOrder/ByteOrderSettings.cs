namespace Feralnex.Sharp.Collections
{
    public static partial class ByteOrderSettings
    {
        public static bool InBigEndian { get; }

        static ByteOrderSettings()
        {
            if (Settings.DangerousTryGet(out ByteOrderOptions? options))
                InBigEndian = options!.InBigEndian;
            else
                InBigEndian = false;
        }
    }
}
