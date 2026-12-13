using Unity.Collections;
using Unity.Mathematics;

internal struct GridData
{
    internal NativeArray<TileCost> CostGrid;
    internal NativeReference<GridInfo> GridInfo;

    internal GridData(Allocator allocator, float2 gridStartPos, int2 gridSize, float tileSize)
    {
        CostGrid = new NativeArray<TileCost>(gridSize.x * gridSize.y, allocator);
        GridInfo = new NativeReference<GridInfo>(new GridInfo { GridSize = gridSize, GridStartPos = gridSize, TileSize = tileSize }, allocator);
    }
    internal void Dispose()
    {
        CostGrid.Dispose();
        GridInfo.Dispose();
    }
}
