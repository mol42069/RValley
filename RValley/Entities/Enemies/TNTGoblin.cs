using RValley.Items.Projectiles;
using RValley.Maps;
using System;
using System.Collections.Generic;

namespace RValley.Entities.Enemies
{
    internal class TNTGoblin : Enemies
    {

        private readonly int attackFrequency; 
        private int lAttack;
        public TNTGoblin(int[] startingPos, int[] targetOffset, int aniCount)
        {
            this.targetOffset = targetOffset;

            damage = 50;

            speed = 5;
            hpMax = 100;
            hp = hpMax;
            reach = 700;
            distance = 1000000;
            position = startingPos;

            drawPosition = position;
            spriteScale = 1.0f;
            projectiles = new List<Projectile>();
            attackFrequency = 1000;
            lAttack = 0;

            this.aniCount = 0;
            entityState = enums.EntityState.IDLE_L;

            // HERE WE SET ALL THE ANIMATION VARIABLES.
            animationTimer = new System.Diagnostics.Stopwatch();
            animationTimer.Start();
            this.aniCount = aniCount;
            aniCountMax = 0;
            this.aniTimerMax = new long[] { 50, 50, 100, 100};  // 0 = RUN | 1 = IDLE | 
																						  // 2 = PATTACK | 3 = DEAD | 
																						  // (see enums.EntityState)
            lastMovement = new float[] { 0, 0 };
            direction = false;

            hitBoxOffset = new int[] { 60, 112 };
            primaryAttackActive = false;
        }

        public override void Update(List<Player> player)
        {
            // Update the Projectiles if there are any
            if (projectiles.Count != 0)
            {
                for (var i = 0; i < projectiles.Count; i++)
                {
                    if (!projectiles[i].Update(player)) continue;

                    projectiles.RemoveAt(i);
                    alreadyAttacked = false;
                }
            }

            drawPosition = MapManager.calculateDrawPositionEntity(position);

            if (MapManager.backgroundSprite == null) return;
            
            hitBox.X = position[0] + hitBoxOffset[0];
            hitBox.Y = position[1] + hitBoxOffset[1];

            if (this.target != null)
            {
                var distx = target.hitBox.Center.X + targetOffset[0] - hitBox.Center.X;
                if (distx < 0) distx *= -1;

                var disty = target.hitBox.Center.Y + targetOffset[1] - hitBox.Center.Y;
                if (disty < 0) disty *= -1;

                distance = distx + disty;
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
                        
                    PrimaryAttack(player[0]);
                }
            }
            else base.Movement(base.AI(player));

            base.Update();
                
            if (lAttack > 0) lAttack--;
            else alreadyAttacked = false;
        }/*

        public override float[] AI(List<Player> player) {
            float[] nextMove = new float[2];
            nextMove[0] = 0;   
            nextMove[1] = 0;   

            nextMove = base.AI(player);

            for (var i = 0; i < player.Count; i++) {
                // distance to player is smaller than the reach of the entity so that we dont run into the player but stop
                if (Math.Abs(player[i].hitBox.Center.X - (base.position[0] + (nextMove[0] * base.speed))) + Math.Abs(player[i].hitBox.Center.Y - (base.position[1] + (nextMove[1] * base.speed))) < base.reach) { 
                    nextMove[0] = 0;
                    nextMove[1] = 0;
                }
            }
            return nextMove;
        }*/

        public override void PrimaryAttack(Player player)
        {
            // we use this for single target attacks.

            // first we animate the attack windup and when we are far enough we deal damage.
            primaryAttackActive = true;

            // Does the attack go to the left or the right?
            direction = player.position[0] <= position[0];
            
            alreadyAttacked = true;
            lAttack = attackFrequency;

            var tPos = new int[2];
            var targetPos = new int[2];
            tPos[0] = player.hitBox.Center.X;
            tPos[1] = player.hitBox.Center.Y;
            Array.Copy(tPos, targetPos, 2);

            projectiles.Add(new TNT(10, targetPos, projectileSprites[(int)ProjEnums.Projectile.TNT], 
                                    position));
        }
    }
}
