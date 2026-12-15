using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RValley.Maps.MapObjects
{
    internal class Object
    {
        private readonly bool solid, breakable, breakAniFinish;
        public int[] pos;
        private readonly Texture2D spritesheet;
        private Rectangle[] sourceRectangles;
        public Rectangle rect;
        private Rectangle drawRect;
        private int hp;
        private readonly int aniFrame;
        private bool broken;
        
        public Object(int[] pos, Texture2D spritesheet, bool solid=true, bool breakable=false, int hp = 1)
        {
            this.solid = solid;
            this.breakable = breakable;
            breakAniFinish = false;
            this.pos = pos;
            this.hp = hp;
            this.spritesheet = spritesheet;
            aniFrame = 0;
            broken = false;
            CreateSourceRectangles();
        }
        
        public bool Update()
        { // true if object should be deleted / was broken.
            return hp <= 0 && breakAniFinish;
        }

        public SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            // draw the Object at the correct Position
            // TODO: remove the draw-position-calculation from this
            
            // calculate the draw-position.
            var tempPos = MapManager.CalculateDrawPositionEntity(pos);
            drawRect.X = tempPos[0];
            drawRect.Y = tempPos[1];
            
            // actually draw the Object.
            spriteBatch.Draw(spritesheet, drawRect, sourceRectangles[broken ? aniFrame : 0], Color.White);
            
            return spriteBatch;
        }

        public void BreakObj(int damage, int[] breakPoint)
        {
            // break the Object.
            var bPoint = new Point(breakPoint[0], breakPoint[1]);
            
            // not breakable / should not be broken.
            if (!breakable || !rect.Contains(bPoint)) return;
            
            // damage the object and maybe break it.
            hp -= damage;
            if (hp <= 0) broken = true;
        }

        public bool CollisionCheck(Rectangle collRect)
        {
            // Checks if a rectangle collides with this object 
            // true if it collides.
            return !solid || rect.Intersects(collRect);
        }

        private void CreateSourceRectangles()
        {
            var amount = spritesheet.Width / spritesheet.Height;
            // create the Source rectangles those define where in the spritesheet we get the sprite from
            sourceRectangles = new Rectangle[amount];
            
            for (var i = 0; i < amount; i++)
            {
                sourceRectangles[i] = new Rectangle(i * rect.Width, 0, rect.Width, spritesheet.Height);
            }
        }
    }
}
