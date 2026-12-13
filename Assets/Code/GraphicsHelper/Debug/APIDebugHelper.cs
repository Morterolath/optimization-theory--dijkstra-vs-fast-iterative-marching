using System;
#if GRAPHICS_HELPER_DEBUG_API
namespace GraphicsHelper.Debug
{
    internal static class APIDebugHelper
    {
        internal static void CheckInitialized()
        {
            if (!GraphicsHelperData.Initialized)
                throw new Exception($"Graphics Helper: module is not initialized. {nameof(GraphicsHelperTryInitializeProcedure)} must be called before using the module");
        }
    }
}
#endif
