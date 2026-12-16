using Microsoft.Xna.Framework.Graphics;
using RValley.Items.Projectiles;
using RValley.Maps;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RValley.Entities.Enemies
{
    public class Enemies : Entities
    {
        protected Player target;
        public int distance;
        protected int damage;
        protected int[] targetOffset;
        protected bool alreadyAttacked;

        protected List<Projectile> projectiles;

        protected Enemies() {
        }

        public new virtual void Update() 
        {
            if (MapManager.BackgroundSprite == null) return;
            
            hitBox.X = position[0] + hitBoxOffset[0];
            hitBox.Y = position[1] + hitBoxOffset[1];

            // otherwise distance doesn't change.
            if (target != null)
            {
                distance = Math.Abs(target.hitBox.Center.X + targetOffset[0] - hitBox.Center.X) + 
                           Math.Abs(target.hitBox.Center.Y + targetOffset[1] - hitBox.Center.Y);
            }

            drawBox.X = drawPosition[0];
            drawBox.Y = drawPosition[1];

            if (distance <= reach)
            {
                if (!alreadyAttacked && !primaryAttackActive && hp > 0)
                {
                    // here we will do the attacks.
                    lastMovement[0] = 0;
                    lastMovement[1] = 0;
                        
                    PrimaryAttack(PlayerManager.Players[0]);
                }
            }
            else
            {
                
                var x = AIControll();
                Movement(x);
                Utils.Print(
                    $"Position: {position[0]}, {position[1]} | DrawPosition: {drawPosition[0]}, {drawPosition[1]}"
                );
                base.Update();
            }
        }

        protected float[] AIControll()
        {
            // here we want to add the most basic AI which we might use multiple times. We want to call this in Update.
            // we just walk straight to the Players.

            if (target == null) target = PlayerManager.Players[0];

            if (target == null || PlayerManager.Players.Count <= 0) return new[] { 0f, 0f };
            
            
            var dist = Math.Abs(target.hitBox.Center.X - hitBox.Center.X) +
                          Math.Abs(target.hitBox.Center.Y - hitBox.Center.Y);
            
            
            for (var i = 1; i < PlayerManager.Players.Count; i++)
            {
                var p = PlayerManager.Players[i];

                var distX = Math.Abs(p.hitBox.Center.X - hitBox.Center.X);
                var distY = Math.Abs(p.hitBox.Center.Y - hitBox.Center.Y);

                var newDistance = distX + distY;

                if (newDistance >= dist) continue;
                    
                dist = newDistance;
                target = p;
            }
            
            // Move towards the actual target.
            var distXs = target.hitBox.Center.X + targetOffset[0] - hitBox.Center.X;
            var distYs = target.hitBox.Center.Y + targetOffset[1] - hitBox.Center.Y;

            distance = Math.Abs(distXs) + Math.Abs(distYs);

            float[] nextMove =
            {
                Math.Sign(distXs),
                Math.Sign(distYs)
            };
            
            return nextMove;
        }
        public void PrimaryAttack(List<Player> player) 
        {        
            // we use this of AOE attacks
            
        }
        public virtual void PrimaryAttack(Player player)
        {
            // we use this for single target attacks.

            // first we animate the attack windup and when we are far enough we deal damage.
            primaryAttackActive = true;
            
            direction = player.position[0] <= position[0];
            
            // - 1 can be changed to whatever we just want the damage to be dealt before the animation is finished.
            if ((aniCount == aniCountMax - 1 && entityState == Enums.EntityState.P_ATTACK_R) || 
                (aniCount == 0 && entityState == Enums.EntityState.P_ATTACK_L))
            {
                if (alreadyAttacked) return;
                alreadyAttacked = true;
                player.TakeDamage(damage);
            }
            else alreadyAttacked = false;
        }

        public override SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            // Draw all Projectiles if it isn't nullif (projectiles != null)
            if (projectiles != null)
            {
                for (var i = 0; i < projectiles.Count; i++)
                    spriteBatch = projectiles[i].Draw(spriteBatch);
            }
            
            // Draw if we need to draw otherwise don't draw.
            return hp > 0 ? base.Draw(spriteBatch) : spriteBatch;
        }
    }
}
