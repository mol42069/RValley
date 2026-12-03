using System.Data;
using Microsoft.Xna.Framework.Graphics;

namespace RValley.Entities;

public class DeadEntity
{
    private Entities entity;

    public DeadEntity(Entities entity)
    {
        this.entity = entity;
        this.entity.aniCount = 0;
        this.entity.entityState = enums.EntityState.DEAD;
    }


    public bool Update()
    {
        // true = delete this
        // false = keep this
        this.entity.aniCount ++;
        if (this.entity.aniCount == this.entity.aniCountMax) return true;
        return false;
    }
    
    public SpriteBatch Draw(SpriteBatch spriteBatch)
    {
        return entity.Draw(spriteBatch);
    }
}