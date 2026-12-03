using Microsoft.Xna.Framework.Graphics;
using RValley.Entities;
using RValley.Entities.Enemies;
using RValley.Maps;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RValley.Client.UI;

namespace RValley.Items.Projectiles
{
    public class FireBall : Projectile
    {
        public FireBall(int damage, int[] targetPos, Texture2D[] sprite, int[] playerPos)
        {
            this.damage = damage;       // Damage is done on each animation frame so the total damage is damage * aniCountMax
            this.targetPos = targetPos;
            base.sprite = sprite[1];
            base.explosionSprites = sprite[0];
            base.createSourceRectangles();
            base.position = new int[2] {playerPos[0], playerPos[1]};
            base.aniCount = 0;
            base.aniTime = 50;
            base.exploding = false;
            base.range = 20;
            base.speed = 20;
            base.critChance = 0.5;
            base.critBonus = 1.5;
            base.getStaticMovement();
            base.rectangle = new Microsoft.Xna.Framework.Rectangle(base.position[0], base.position[1], base.sprite.Height, base.sprite.Height);
            base.animationTimer = new Stopwatch();
            base.animationTimer.Start();
        }

        public override bool Update(List<Enemies> enemies)          // return true if the projectile is to be deleted
        {
            if (!base.exploding)
            {
                base.getStaticMovement();

                base.position[0] += (int)(base.staticMovement[0] * base.speed);
                base.position[1] += (int)(base.staticMovement[1] * base.speed);

                base.rectangle.X = base.position[0];
                base.rectangle.Y = base.position[1];

                int distx = base.rectangle.Center.X - base.targetPos[0];
                
                if (distx < 0)
                {
                    distx *= -1;
                }

                int disty = base.rectangle.Center.Y - base.targetPos[1];
                if (disty < 0)
                {
                    disty *= -1;
                }
                
                int distance = distx + disty;

                if ((distance <= (int)(base.range / 10)))
                {
                    base.exploding = true;
                    base.aniCount = 0;
                    base.aniCountMax = base.expSourceRectangles.Length - 1;
                }

                for (int i = 0; i < enemies.Count; i++) {       // HERE WE MAKE THE FIREBALL EXPLODE WHEN ITS CLOSE TO AN ENEMY.
                    // fixed a weird exception where the enemies list was being modified while iterating over it, causing a null reference exception. Now we check if the enemy is null before accessing its properties.
                    var e = enemies[i];
                    if (e == null) continue;
                    if ((this.range >= (Math.Abs(enemies[i].hitBox.Center.X - base.rectangle.Center.X) + Math.Abs(enemies[i].hitBox.Center.Y - base.rectangle.Center.Y)))) {
                        base.exploding = true;
                        base.aniCount = 0;
                        base.aniCountMax = base.expSourceRectangles.Length - 1;

                        int damage = Utils.CalcDamage(base.damage, base.critChance, base.critBonus);
                        
                        enemies[i].TakeDamage(damage);
                        DmgNumberManager.AddNumber(enemies[i], damage, (base.damage != damage));
                    }
                }
            }
            else 
            {
                base.rectangle.Width = base.explosionSprites.Height;
                base.rectangle.Height = base.explosionSprites.Height;            
            }
            return base.Animation();
        }
    }
}
