namespace GraphicsHelper
{
    internal static class GraphicsHelperData
    {
        internal static bool Initialized;
        internal static MaterialCache MaterialCache;
        internal static UnlitDecalRenderingData UnlitDecalRenderingData;
        internal static void TryInitialize()
        {
            if (Initialized)
                return;

            Initialized = true;
            MaterialCache = new MaterialCache(0);
            UnlitDecalRenderingData = new UnlitDecalRenderingData(0);
        }
    }
}
