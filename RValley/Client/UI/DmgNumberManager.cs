using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RValley.Client.UI;

public static class DmgNumberManager
{
    private static readonly int[] EntOffset = { 20, 20 };
    private static readonly int[] OffsetRndMax = { 10, 10 };

    private static readonly List<DmgNumber> Numbers = new List<DmgNumber>();

    private static readonly Random Rnd = new Random();
    private static Color _color, _critColor;

    private static SpriteFont _damageFont;

    public static void Initialize(SpriteFont font)
    {
        _damageFont = font;
        _color = Color.Bisque;
        _critColor = Color.DarkRed;
    }

    public static void AddNumber(Entities.Entities entity, int damage, bool crit)
    {
        var finalOffset = new int[2];

        finalOffset[0] = EntOffset[0] + Rnd.Next(0, OffsetRndMax[0]);
        finalOffset[1] = EntOffset[1] + Rnd.Next(0, OffsetRndMax[1]);
        
        Debug.WriteLine("ADD DAMAGE NUMBER");
        
        Numbers.Add(new DmgNumber(
            finalOffset,
            damage,
            crit ? _critColor : _color,
            entity
        ));
    }

    public static void Update()
    {
        // Iterate backwards so removing elements is safe.
        for (int i = Numbers.Count - 1; i >= 0; i--)
        {
            if (Numbers[i].Update())
            {
                Numbers.RemoveAt(i);
            }
        }
    }

    public static SpriteBatch Draw(SpriteBatch spriteBatch)
    {
        if (Numbers.Count <= 0) return spriteBatch;

        foreach (var number in Numbers)
        {
            number.Draw(spriteBatch, _damageFont);
        }

        return spriteBatch;
    }
}