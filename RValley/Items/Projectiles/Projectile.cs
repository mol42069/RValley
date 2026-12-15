using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RValley.Entities;
using RValley.Entities.Enemies;
using RValley.Maps;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RValley.Client.UI;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace RValley.Items.Projectiles
{
    public class Projectile
    {
        public int damage, range, speed, aniCount, aniCountMax, aniTime;
        protected Stopwatch stopwatch, animationTimer;
        public int[] targetPos, position;
        protected float[] staticMovement;
        protected Texture2D sprite, explosionSprites;
        protected Rectangle[] rectangles, expSourceRectangles;
        public Rectangle rectangle, drawRectangle;
        protected bool exploding;                                     // also used for making the projectile stop moving
        protected double critChance, critBonus;

        public Projectile()
        {
        }

        public virtual bool Update(List<Enemies> enemies)
        {
            // here we check if the projectile is exploding or not.
            // If it is not exploding we just update the projectile like normal,
            var distance = CalculateDistanceToTarget();

            exploding = distance <= range;
            
            return exploding;
        }

        public virtual bool Update() {
            // Update all go to Target but every Entity gets hurt.
            var distance = CalculateDistanceToTarget();

            exploding = distance <= range;
            
            getStaticMovement();
            
            position[0] += (int)(staticMovement[0] * speed);
            position[1] += (int)(staticMovement[1] * speed);

            this.rectangle.X = this.position[0];
            this.rectangle.Y = this.position[1];

            return false;
        }
        public virtual bool Update(List<Entities.Player> enti)          // return true if the projectile is to be deleted
        {
            var distance = CalculateDistanceToTarget();

            exploding = distance <= range;
            
            getStaticMovement();

            this.position[0] += (int)(this.staticMovement[0] * (float)this.speed);
            this.position[1] += (int)(this.staticMovement[1] * (float)this.speed);

            this.rectangle.X = this.position[0];
            this.rectangle.Y = this.position[1];

            return this.Animation();
        }
        protected void getStaticMovement()
        {
            int distx = this.rectangle.Center.X - this.targetPos[0];
            if (distx < 0)
            {
                distx *= -1;
            }
            int disty = this.rectangle.Center.Y - this.targetPos[1];
            
            if (disty < 0)
            {
                disty *= -1;
            }
            int distance = distx + disty;

            distx = this.targetPos[0] - this.rectangle.Center.X;
            disty = this.targetPos[1] - this.rectangle.Center.Y;

            this.staticMovement = new float[2]
            {
                (float) distx/ (float)distance,
                (float) disty/ (float)distance
            };
        }
        protected bool Animation()
        {
            if (this.animationTimer.ElapsedMilliseconds >= this.aniTime)
            {
                this.animationTimer.Stop();
                this.animationTimer.Reset();
                this.animationTimer.Start();                

                if (this.aniCount + 1 > this.aniCountMax)
                {
                    this.aniCount = 0;
                }
                else
                {
                    this.aniCount++;
                }

                if (this.aniCount == this.aniCountMax && this.exploding)
                {
                    return true;
                }
                /*else if (this.exploding)
                {
                    return true;
                }*/
                return false;
            }
            return false;
        }

        public SpriteBatch Draw(SpriteBatch spriteBatch)
        {   
            int[] tempPos = new int[2] {this.rectangle.X, this.rectangle.Y};
            int[] drawPos = MapManager.CalculateDrawPositionEntity(tempPos);

            this.drawRectangle = new Rectangle(drawPos[0], drawPos[1], this.rectangle.Width, this.rectangle.Height);

            if (this.explosionSprites != null)
            {   // HERE WE DRAW THE EXPLODING PROJECTILES
                if (!this.exploding)
                {
                    spriteBatch.Draw(this.sprite, this.drawRectangle, this.rectangles[this.aniCount], Color.White);
                }
                else
                {
                    spriteBatch.Draw(this.explosionSprites, this.drawRectangle, this.expSourceRectangles[this.aniCount], Color.White);
                }
            }
            else
            {   // HER WE DRAW THE NON-EXPLOSIVE PROJECTILES

            }
            return spriteBatch;
        }
        protected void createSourceRectangles()
        {
            this.rectangles = new Rectangle[(int)((float)this.sprite.Width / (float)this.sprite.Height)];

            for (int i = 0; i < this.rectangles.Length; i++)
            {
                this.rectangles[i] = new Rectangle(i * this.sprite.Height, 0, this.sprite.Height, this.sprite.Height);
            }
            this.aniCountMax = this.rectangles.Length - 1;

            this.expSourceRectangles = new Rectangle[(int)((float)this.explosionSprites.Width / (float)this.explosionSprites.Height)];

            for (var i = 0; i < this.expSourceRectangles.Length; i++)
            {
                this.expSourceRectangles[i] = new Rectangle(i * this.explosionSprites.Height, 0, this.explosionSprites.Height, this.explosionSprites.Height);
            }
        }

        protected int CalculateDistanceToTarget()
        {
            // Calculate the Distance to our target.
            return Math.Abs(rectangle.Center.X - targetPos[0]) + 
                   Math.Abs(rectangle.Center.Y - targetPos[1]);
        }

        private bool DoDamage()
        {
            // checks if the Projectile hit an entity
            // true -> Did damage.
            
            var entities = new List<Entities.Entities>();
            entities.AddRange(PlayerManager.Players);
            entities.AddRange(MobManager._enemies);

            if (aniCount != 1) return false;
            
            foreach (var entity in entities)
            {
                if (Math.Abs(entity.hitBox.Center.X - rectangle.Center.X) +
                    Math.Abs(entity.hitBox.Center.Y - rectangle.Center.Y) > range) continue;
                
                entity.TakeDamage(damage);
                DmgNumberManager.AddNumber(entity, damage, false);
                
            }

            return false;
        }

    }
}