using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

internal static class CostGridInitializeWithNoiseProcedure
{
    internal static void Run(NativeArray<TileCost> grid, int2 gridSize, float noiseScale, float2 noiseTexSize, float2 noiseOrigin,
        float unwalkableThreshold, float costIncreaseThreshold)
    {
        for (int i = 0; i < grid.Length; i++)
            grid[i] = TileCost.MIN;

        if (costIncreaseThreshold > unwalkableThreshold)
            return;

        for(int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                float2 noiseCoord = noiseOrigin + (new float2(x, y) / noiseTexSize * noiseScale);
                float sample = Mathf.PerlinNoise(noiseCoord.x, noiseCoord.y);

                TileCost cost = new TileCost { Val = DetermineCost(unwalkableThreshold, costIncreaseThreshold, sample) };

                grid[y * gridSize.x + x] = cost;
            }
        }
    }
    static byte DetermineCost(float unwalkableThreshold, float costIncreaseThreshold, float sample)
    {
        if (sample >= unwalkableThreshold)
            return 0;

        if (sample < costIncreaseThreshold)
            return 1;

        return 128;
    }
}
