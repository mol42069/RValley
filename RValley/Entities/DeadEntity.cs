using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RValley.Maps;

namespace RValley.Entities;

public class DeadEntity
{
    private readonly Entities entity;

    public DeadEntity(Entities entity)
    {
        this.entity = entity;

        // Prepare Entity
        this.entity.aniCount = 0;
        this.entity.spriteScale = 1;
        this.entity.LoadContent(this.entity.spriteSheets, this.entity.sourceRectangle);
        this.entity.entityState = Enums.EntityState.DEAD;
        this.entity.aniCountMax = this.entity.sourceRectangle[(int)this.entity.entityState].Length;
    }

    public bool Update()
    {
        UpdateDrawPosition();
        entity.Animation();

        // Delete only after the last frame has finished displaying
        return entity.aniCount >= entity.aniCountMax - 1;
    }
    private void UpdateDrawPosition()
    {
        // Update the draw Positions
        entity.drawPosition = MapManager.CalculateDrawPositionEntity(entity.position);
        entity.drawBox.X = entity.drawPosition[0];
        entity.drawBox.Y = entity.drawPosition[1];
    }

    public SpriteBatch Draw(SpriteBatch spriteBatch)
    {
        // Now we only need to draw the death sprites.
        spriteBatch.Draw(
            entity.spriteSheets[(int)Enums.EntityState.DEAD],
            entity.drawBox,
            entity.sourceRectangle[(int)Enums.EntityState.DEAD][entity.aniCount],
            Color.White
        );

        return spriteBatch;
    }
}