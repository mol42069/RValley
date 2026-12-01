using System;
using System.Collections.Generic;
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
        // Load the font once when the game starts.
        _damageFont = font;
        _color = Color.Bisque;
        _critColor = Color.DarkRed;
    }

    public static void AddNumber(Entities.Entities entity, int damage, bool crit)
    {
        // Creates a Number to an entity and saves it.
        
        var finalOffset = new int[2];

        finalOffset[0] = entity.hitBox.Center.X + EntOffset[0] + Rnd.Next(0, OffsetRndMax[0]);
        finalOffset[1] = entity.hitBox.Center.Y + EntOffset[1] + Rnd.Next(0, OffsetRndMax[1]);
        
        Numbers.Add(new DmgNumber(finalOffset, damage, crit ? _critColor : _color));
    }

    public static void Update(){
        // Update all numbers and delete those, that should be deleted.
        if (Numbers.Count <= 0) return;

        foreach (var number in Numbers){
            try
            {
                if (number.Update()) Numbers.Remove(number);
            } 
            catch (InvalidOperationException e)
            {
                // no need to let the thread die.
                Console.WriteLine(e);
            }
        }
    }

    public static SpriteBatch Draw(SpriteBatch spriteBatch){
        // Draw all Damage Numbers onto screen. (We will want to Draw it as late as possible.)
        if (Numbers.Count <= 0) return spriteBatch;

        foreach (var number in Numbers)
        {
            spriteBatch = number.Draw(spriteBatch, _damageFont);
        }
        
        return spriteBatch;
    }
}