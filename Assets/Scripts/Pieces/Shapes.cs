using System.Collections.Generic;
using UnityEngine;

public static class Shapes
{
    private static Block[] oShape =
    {
    new(new int[] { 4, 0, 255, 215, 70 }, false, false),  // Gold
    new(new int[] { 5, 1, 255, 215, 70 }, false, false),
    new(new int[] { 4, 1, 255, 215, 70 }, false, false),
    new(new int[] { 5, 0, 255, 215, 70 }, false, false)
    };

    private static Block[] iShape =
    {
    new(new int[] { 6, 0, 80, 220, 255 }, false, true),   // Cyan
    new(new int[] { 5, 0, 80, 220, 255 }, true, true),
    new(new int[] { 4, 0, 80, 220, 255 }, false, true),
    new(new int[] { 3, 0, 80, 220, 255 }, false, true)
    };
    
    private static Block[] lShape =
    {
    new(new int[] { 3, 1, 255, 165, 70 }, false, true),   // Orange
    new(new int[] { 3, 0, 255, 165, 70 }, false, true),
    new(new int[] { 4, 0, 255, 165, 70 }, true, true),
    new(new int[] { 5, 0, 255, 165, 70 }, false, true)
    };

    private static Block[] jShape =
    {
    new(new int[] { 6, 1, 180, 100, 255 }, false, true),  // Violet
    new(new int[] { 6, 0, 180, 100, 255 }, false, true),
    new(new int[] { 5, 0, 180, 100, 255 }, true, true),
    new(new int[] { 4, 0, 180, 100, 255 }, false, true)
    };

    private static Block[] sShape =
    {
    new(new int[] { 3, 1, 255, 90, 120 }, false, true),   // Coral
    new(new int[] { 4, 1, 255, 90, 120 }, false, true),
    new(new int[] { 4, 0, 255, 90, 120 }, true, true),
    new(new int[] { 5, 0, 255, 90, 120 }, false, true)
    };

    private static Block[] zShape =
    {
    new(new int[] { 6, 1, 80, 220, 140 }, false, true),   // Mint green
    new(new int[] { 5, 1, 80, 220, 140 }, false, true),
    new(new int[] { 5, 0, 80, 220, 140 }, true, true),
    new(new int[] { 4, 0, 80, 220, 140 }, false, true)
    };

    private static Block[] tShape =
    {
    new(new int[] { 5, 1, 218, 112, 214 }, false, true),  // Lavender
    new(new int[] { 4, 0, 218, 112, 214 }, false, true),
    new(new int[] { 5, 0, 218, 112, 214 }, true, true),
    new(new int[] { 6, 0, 218, 112, 214 }, false, true)
    };

    public static List<Block[]> _Shapes = new List<Block[]> {oShape, iShape, jShape, lShape, tShape, sShape, zShape};
}

