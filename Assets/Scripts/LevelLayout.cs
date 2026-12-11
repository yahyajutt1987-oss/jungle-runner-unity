using System;
using System.Collections.Generic;

public enum ItemKind { Log, Thorns, Coin, Bottle }

public struct Item
{
    public ItemKind Kind;
    public float X;
}

public static class LevelLayout
{
    public static List<Item> Build()
    {
        var items = new List<Item>();
        float x = Tuning.LevelStartX;
        int i = 0;
        while (x <= Tuning.LevelEndX)
        {
            int stage = RunnerState.Stage(x);
            int thornEvery = Tuning.ThornEvery[stage - 1];
            int bottleEvery = Tuning.BottleEvery[stage - 1];
            float blockSpacing = Tuning.BlockSpacing[stage - 1];

            ItemKind hurdle = (i % thornEvery == 0) ? ItemKind.Thorns : ItemKind.Log;
            items.Add(new Item { Kind = hurdle, X = x });

            float pickupX = x + blockSpacing / 2f;
            ItemKind pickup = (i % bottleEvery == 0) ? ItemKind.Bottle : ItemKind.Coin;
            items.Add(new Item { Kind = pickup, X = pickupX });

            x += blockSpacing;
            i += 1;
        }
        return items;
    }

    public static bool Hits(float pipX, float pipFeetY, float itemX, float itemWidth, float itemHeight)
    {
        return Math.Abs(pipX - itemX) < (Tuning.PlayerWidth + itemWidth) / 2f
            && pipFeetY < itemHeight;
    }
}
