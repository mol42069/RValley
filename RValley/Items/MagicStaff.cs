using Microsoft.Xna.Framework.Graphics;
using RValley.Entities;
using RValley.Entities.Enemies;
using RValley.Items.Projectiles;
using RValley.Maps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RValley.Client.UI;

namespace RValley.Items
{
    public class MagicStaffFire : Item
    {
        protected List<Projectile> projectiles;
        public MagicStaffFire()
        {
            this.projectiles = new List<Projectile>();
            base.damage = 500;
        }

        public override void PrimaryAttack(List<Enemies> enemies, int[] targetPosition, Texture2D[] sprite, int[] playerPos)
        {
            this.projectiles.Add(new ExplosiveBall(base.damage, targetPosition, sprite, playerPos));
        }

        public override void AutoAttack(List<Enemies> enemies, Texture2D[] sprite, int[] playerPos)
        {
            int distance = 100000000;
            int distPlayer = -1;

            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].hp <= 0) continue;

                int tempDist = Math.Abs(Math.Abs(enemies[i].hitBox.Center.X) - Math.Abs(playerPos[0])) + Math.Abs(Math.Abs(enemies[i].hitBox.Center.Y) - Math.Abs(playerPos[1]));

                if (tempDist < distance)
                {
                    distPlayer = i;
                    distance = tempDist;
                }
            }

            if (distance <= base.reach)
            {
                int[] tempPos = { enemies[distPlayer].hitBox.Center.X, enemies[distPlayer].hitBox.Center.Y };
                this.projectiles.Add(new FireBall(10, tempPos, sprite, playerPos));
            }
        }
        public override SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            if (this.projectiles == null) return spriteBatch;

            for (int i = 0; i < this.projectiles.Count; i++)
            {
                spriteBatch = this.projectiles[i].Draw(spriteBatch);
            }
            return spriteBatch;
        }
    }
}
