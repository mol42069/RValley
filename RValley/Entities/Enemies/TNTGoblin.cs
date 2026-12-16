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
            entityState = Enums.EntityState.IDLE_L;

            // HERE WE SET ALL THE ANIMATION VARIABLES.
            animationTimer = new System.Diagnostics.Stopwatch();
            animationTimer.Start();
            this.aniCount = aniCount;
            aniCountMax = 0;
            this.aniTimerMax = new long[] { 50, 50, 100, 100};  // 0 = RUN | 1 = IDLE | 
																						  // 2 = PATTACK | 3 = DEAD | 
																						  // (see Enums.EntityState)
            lastMovement = new float[] { 0, 0 };
            direction = false;

            hitBoxOffset = new[] { 60, 112 };
            primaryAttackActive = false;
        }

        public override void Update()
        {
            base.Update();
            
            if (lAttack > 0) lAttack--;
            else alreadyAttacked = false;
        }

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
