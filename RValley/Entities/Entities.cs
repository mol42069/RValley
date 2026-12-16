using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RValley.Maps;
using System;
using System.Diagnostics;

namespace RValley.Entities
{
// WE WANT TO DO EVERYTHING (WHAT WE DO IN CHILDREN) WE CAN IN THIS CLASS:
    public class Entities
    {
        public int[] position, drawPosition;
        protected float[] lastMovement;
        public float spriteScale;
        protected int spriteSize;
        public Rectangle hitBox;   // if we decide to add headshots or other stuff we might want to add this here... or
                                   // save those somewhere else.
        public Rectangle drawBox;
        public Texture2D[] spriteSheets;
        protected Texture2D[][] projectileSprites;
        public Rectangle[][] sourceRectangle;
        public int aniCountMax, aniCount,  hp, hpMax;   // animation variables etc
        protected int speed, reach;
        protected long[] aniTimerMax;
        public Enums.EntityState entityState;
        protected Stopwatch animationTimer;
        public bool direction, spriteRotation;              // true = left | false = right
        protected int[] hitBoxOffset;                       // hitBoxOffset is to size and place the hitboxes correctly.
        public bool primaryAttackActive, primaryAttackFinished;
        private bool alive;
        public int primaryAttackAnimationCount, primaryAttackAnimationCountMax;

        protected Entities()
        {
            alive = true;
            lastMovement = new[] { 0f, 0f };
        }

        protected virtual void Update()
        {
            if (hp <= 0)
            {
                alive = false;
            }
            
            if (lastMovement != null && alive)
            {
                // HERE WE ENFORCE THE MAPLIMIT
                if (hitBox.X < 0)
                {
                    hitBox.X = 0;
                }
                else if (hitBox.X > MapManager.BackgroundSprite.Width - hitBox.Width)
                {
                    hitBox.X = MapManager.BackgroundSprite.Width - hitBox.Width;
                }
                // Y-Axis:
                if (hitBox.Y < 0)
                {
                    hitBox.Y = 0;
                }
                else if (hitBox.Y > MapManager.BackgroundSprite.Height - hitBox.Height)
                {
                    hitBox.Y = MapManager.BackgroundSprite.Height - hitBox.Height;
                }

                // HERE WE DO THE ATTACKS

                if (primaryAttackActive) 
                {
                    if (direction)
                    {
                        if (entityState == Enums.EntityState.P_ATTACK_L) return; 
                        
                        entityState = Enums.EntityState.P_ATTACK_L;
                        aniCountMax = sourceRectangle[(int)Enums.EntityState.P_ATTACK_L].Length;
                        aniCount = aniCountMax - 1;
                    }
                    else
                    {
                        if (entityState == Enums.EntityState.P_ATTACK_R) return; 
                        
                        entityState = Enums.EntityState.P_ATTACK_R;
                        aniCountMax = sourceRectangle[(int)Enums.EntityState.P_ATTACK_L].Length;
                        aniCount = 0;
                    }
                    return;
                }

                // switch the Entity state depending on last movement.
                if (lastMovement[0] != 0)
                {
                    direction = lastMovement[0] < 0;

                    entityState = (entityState, direction) switch
                    {
                        (Enums.EntityState.IDLE_R, true)  => Enums.EntityState.IDLE_L,
                        (Enums.EntityState.RUN_R, true)   => Enums.EntityState.RUN_L,
                        (Enums.EntityState.IDLE_L, false) => Enums.EntityState.IDLE_R,
                        (Enums.EntityState.RUN_L, false)  => Enums.EntityState.RUN_R,
                        _ => entityState
                    };
                }

                // here we update the entity state as well as switch the aniCount Max so we don't go IndexOutOfBounds.
                if (lastMovement[0] == 0 && lastMovement[1] == 0 && 
                    entityState is not (Enums.EntityState.IDLE_R or Enums.EntityState.IDLE_L))
                {
                    if (direction)
                    {
                        entityState = Enums.EntityState.IDLE_L;
                        aniCountMax = sourceRectangle[(int)entityState].Length;
                        aniCount = aniCountMax - 1;
                    }
                    else
                    {
                        entityState = Enums.EntityState.IDLE_R;
                        aniCountMax = sourceRectangle[(int)entityState].Length;
                        aniCount = 0;
                    }
                }
                else if (entityState is not (Enums.EntityState.RUN_R or Enums.EntityState.RUN_L) &&
                         (lastMovement[0] != 0 || lastMovement[1] != 0))
                {
                    //  Here we check if we are not already in the right state and if we are actually moving, if so we
                    // switch the state and set the correct aniCountMax.
                    if (direction)
                    {
                        entityState = Enums.EntityState.RUN_L;
                        aniCountMax = sourceRectangle[(int)entityState].Length;
                        aniCount = aniCountMax - 1;
                    }
                    else
                    {
                        entityState = Enums.EntityState.RUN_R;
                        aniCountMax = sourceRectangle[(int)entityState].Length;
                        aniCount = 0;
                    }
                }
            }

            drawBox.X = drawPosition[0];
            drawBox.Y = drawPosition[1];

            Animation();
        }
        public virtual SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            // Draw the entity. (At least try.)
            try
            {
                drawPosition = MapManager.CalculateDrawPositionEntity(position);
                
                spriteBatch.Draw(spriteSheets[(int)entityState], 
                                 drawBox, 
                                 sourceRectangle[(int)entityState][aniCount], 
                                 Color.White);
            }
            catch (Exception e)
            {
                Utils.Print(e.Message);
            }
            return spriteBatch;
        }

        public void Movement(float[] move)
        {
            // with the next movement given we calculate the new Position of the entity.
            
            // Check, that everything is properly set.
            if(primaryAttackActive || drawPosition == null) return;

            lastMovement = move;
            
            // slow both directions, so diagonal walk isn't a lot faster.
            if (move[0] != 0 && move[1] != 0)
            {
                position[0] += (int)(move[0] * speed * 0.8f);
                position[1] += (int)(move[1] * speed * 0.8f);
            }
            else 
            {   // here everything else.
                position[0] += (int)(move[0] * speed);
                position[1] += (int)(move[1] * speed);
            }
            
            hitBox.X = position[0] + hitBoxOffset[0];
            hitBox.Y = position[1] + hitBoxOffset[1];

            // here we check that the entity won't move out of bounds
            // X-Axis:
            if (hitBox.X < 0)
            {
                hitBox.X = 0;
            }
            else if (hitBox.X > MapManager.BackgroundSprite.Width - hitBox.Width)
            {
                hitBox.X = MapManager.BackgroundSprite.Width - hitBox.Width;
            }
            // Y-Axis:
            if (hitBox.Y < 0)
            {
                hitBox.Y = 0;
            }
            else if (hitBox.Y > MapManager.BackgroundSprite.Height - hitBox.Height)
            {
                hitBox.Y = MapManager.BackgroundSprite.Height - hitBox.Height;
            }
            position[0] = hitBox.X - hitBoxOffset[0];
            position[1] = hitBox.Y - hitBoxOffset[1];
        }

        // we only want spriteSheets for one playerClass.
        public void LoadContent(Texture2D[] sheets, Rectangle[][] sRectangle) { 
            spriteSheets = sheets;
            sourceRectangle = sRectangle;
            spriteSize = (int)(spriteSheets[0].Height * spriteScale);

            hitBoxOffset = new[]
            {
                (int)(56 * spriteScale), 
                (int)Math.Round(spriteSize / 2f * spriteScale)
            };
            
            hitBox = new Rectangle
            {
                X = position[0] + hitBoxOffset[0],
                Y = position[1] + hitBoxOffset[1],
                Width = spriteSize - hitBoxOffset[0] * 2,
                Height = spriteSize - hitBoxOffset[1]
            };
            
            hitBox.Width = (int)((spriteSize - hitBoxOffset[0] * 2) * spriteScale);
            hitBox.Height = (int)(spriteSize * spriteScale - hitBoxOffset[1]);


            drawBox = new Rectangle(position[0], position[1], 
                                    (int)(spriteSize * spriteScale), 
                                    (int)(spriteSize * spriteScale));
        }

        protected void LoadContent(Texture2D[] sheets) {
            spriteSheets = sheets;
            CreateSourceRectangles();
        }

        public void LoadProjectileContent(Texture2D[][] sheets)
        {
            projectileSprites = sheets;
        }

        private void CreateSourceRectangles() 
        {
            sourceRectangle = new Rectangle[spriteSheets.Length][];
            
            for (var i = 0; i < spriteSheets.Length; i++)
            {
                try
                {
                    spriteSize = spriteSheets[i].Height;
                }
                catch (Exception e)
                {
                    Utils.Print($"spriteSheets[{i}] is NULL! {e.Message}");
                }

                sourceRectangle[i] = new Rectangle[(spriteSheets[i].Width / spriteSize)];

                for (var j = 0; j < sourceRectangle[i].Length; j++) 
                {
                    sourceRectangle[i][j] = new Rectangle(j * spriteSize, 0, spriteSize, 
                                                          spriteSize);                
                }
            }
            // so we know where to Draw the sprite:
            drawBox = new Rectangle(position[0], position[1], 
                                    (int)(spriteSize * spriteScale), 
                                    (int)(spriteSize * spriteScale));
        }

        public void Animation()
        {
            if (!(animationTimer.ElapsedMilliseconds >= aniTimerMax[(int)decimal.Round((decimal)(int)entityState / 2, 
                                                                                       0)]))
                return;
                
            animationTimer.Stop();
            animationTimer.Reset();
            animationTimer.Start();
                
            // dead it doesn't matter what direction and shouldn't be overridden otherwise.
            if (entityState == Enums.EntityState.DEAD)
            {
                aniCount++;
            }
            else if (direction)
            {
                aniCount--;

                // as long as we are not below 0 leave otherwise we need to restart the animation
                if (aniCount > 0) return; 
                
                aniCount = aniCountMax - 1;

                // idk
                if (!primaryAttackActive) return;
                 
                primaryAttackFinished = true;
                primaryAttackActive = false;
            }
            else 
            {
                aniCount++;
                if (aniCount < aniCountMax) return;
                aniCount = 0;

                if (!primaryAttackActive) return;
                primaryAttackFinished = true;
                primaryAttackActive = false;
            }      
        }

        public void TakeDamage(int damage) {
            hp -= damage;        
            Utils.Print(hp.ToString());
        }
    }
}
