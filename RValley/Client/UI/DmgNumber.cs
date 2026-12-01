using System;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using RValley.Maps;

namespace RValley.Client.UI;

public class DmgNumber
{
    private int[] pos;
    private readonly int[] offset, startPos;
    private int[][] movement;
    private static readonly int[] WanderingSpeed = { 1, -2 };
    private int aniCounter = 0;        // Defines where in the animation we are and deletes number, when max is reached.
    private const int MaxAniCounter = 100;
    private readonly int number;
    private readonly Color color;
    private readonly Entities.Entities entity;

    public DmgNumber(int[] offset, int number,  Color color, Entities.Entities entity) {
        // add the offset so we don't paint the DmgNumber on top of the sprite.
        this.offset = offset;
        this.number =  number;
        this.color = color;
        this.entity = entity;
        this.startPos = new int[2]
                        {
                            entity.hitBox.Center.X + offset[(int)enums.Coords.X],
                            entity.hitBox.Center.Y + offset[(int)enums.Coords.Y]
                        };
        this.pos = new int[2];
        this.CalcMovement();
        this.Update();
    }

    private void CalcMovement()
    {
        // Create the movement-path, so we can later build some different paths. (e.g. Sin movement or smth else)
        
        this.movement = new int[MaxAniCounter][];
        
        // TODO: calc differently in future
        this.movement[0] = WanderingSpeed;

        // for now move up to the right.
        for (var i = 1; i < this.movement.Length; i++)
        {
            this.movement[i] = new int[]
            {
                this.movement[i - 1][(int)enums.Coords.X] + this.movement[0][(int)enums.Coords.X],
                this.movement[i - 1][(int)enums.Coords.Y] + this.movement[0][(int)enums.Coords.Y]
            };
        }
    }

    public bool Update(){
        // true if this is to be deleted.
        if (this.aniCounter >= MaxAniCounter) return true;
        
        // next position
        this.pos[0] = this.startPos[(int)enums.Coords.X] + this.movement[this.aniCounter][(int)enums.Coords.X] + 
                      this.offset[(int)enums.Coords.X];
        this.pos[1] = this.startPos[(int)enums.Coords.Y] + this.movement[this.aniCounter][(int)enums.Coords.Y] + 
                      this.offset[(int)enums.Coords.Y];
        
        // count, so we can delete the number sometimes and the number moves
        this.aniCounter++;
        
        return false;
    }

    public SpriteBatch Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        // Here the Numbers get drawn.
        
        int[] drawPos = MapManager.calculateDrawPositionEntity(this.pos);
        
        spriteBatch.DrawString(
            font,
            this.number.ToString(),
            new Vector2(drawPos[(int)enums.Coords.X], drawPos[(int)enums.Coords.Y]),
            this.color);

        return spriteBatch;
    }
}