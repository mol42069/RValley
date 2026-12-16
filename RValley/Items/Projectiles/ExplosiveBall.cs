using Microsoft.Xna.Framework.Graphics;
using RValley.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RValley.Client.UI;

namespace RValley.Items.Projectiles
{
    public class ExplosiveBall : Projectile
    {
        public ExplosiveBall(int damage, int[] targetPos, Texture2D[] sprite, int[] playerPos)
        {
            this.damage = damage;       // Damage is done on ani frame 1
            this.targetPos = targetPos;
            base.sprite = sprite[1];
            base.explosionSprites = sprite[0];
            base.createSourceRectangles();
            base.position = new int[2] { playerPos[0], playerPos[1] };
            base.aniCount = 0;
            base.aniTime = 50;
            base.exploding = false;
            base.range = 200;
            base.speed = 20;
            base.getStaticMovement();
            base.rectangle = new Microsoft.Xna.Framework.Rectangle(base.position[0], base.position[1], base.sprite.Height, base.sprite.Height);
            base.critChance = 0.5;
            base.critBonus = 1.5;
            base.animationTimer = new Stopwatch();
            base.animationTimer.Start();
        }

        public override bool Update()          // return true if the projectile is to be deleted
        {
            base.Update();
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

                if (distance <= (int)(base.range / 10))
                {
                    base.exploding = true;
                    base.aniCount = 0;
                    base.aniCountMax = base.expSourceRectangles.Length - 1;
                }

                if (base.exploding) {
                    for (var i = 0; i < MobManager._enemies.Count; i++)
                    {       // HERE WE MAKE THE FIREBALL EXPLODE WHEN ITS CLOSE TO AN ENEMY.
                        if (this.range >= (Math.Abs(MobManager._enemies[i].hitBox.Center.X - base.rectangle.Center.X) + Math.Abs(MobManager._enemies[i].hitBox.Center.Y - base.rectangle.Center.Y)))
                        {
                            int dmg = Utils.CalcDamage(base.damage, base.critChance, base.critBonus);
                        
                            MobManager._enemies[i].TakeDamage(dmg);
                            DmgNumberManager.AddNumber(MobManager._enemies[i], dmg, (damage != dmg));
                        }
                    }
                }
            }
            else
            {
                if (base.rectangle.Width != base.explosionSprites.Height * 4)
                {
                    base.rectangle.X = base.rectangle.Center.X - (base.rectangle.Width * 4 / 2);
                    base.rectangle.Y = base.rectangle.Center.Y - (base.rectangle.Height * 4 / 2);

                    base.rectangle.Width = base.explosionSprites.Height * 4;
                    base.rectangle.Height = base.explosionSprites.Height * 4;
                }
            }
            return base.Animation();
        }
    }
}
