
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using RValley.Entities.Enemies;
using RValley.Entities;
using RValley.Maps;
using RValley.Client.UI;
using RValley.Items.Projectiles;

namespace RValley
{
    internal static class MobManager
    {
        public static List<Enemies> enemies = new List<Enemies>();
        public static List<DeadEntity> dead = new List<DeadEntity>();

        private static Texture2D[][][] sprites;     // [Type of enemy][SubEnemyType][]
        private static Texture2D[][] projectileSprites;
        private static Rectangle[][][][] sourceRectangle;
        private static Random rand = new Random();

        private static void CreateSourceRectangles()
        {
            sourceRectangle = new Rectangle[sprites.Length][][][];

            int spriteSize;

            for (int i = 0; i < sprites.Length; i++)
            {
                sourceRectangle[i] = new Rectangle[sprites[i].Length][][];

                for (int j = 0; j < sprites[i].Length; j++)
                {
                    sourceRectangle[i][j] = new Rectangle[sprites[i][j].Length][];

                    for (int k = 0; k < sprites[i][j].Length; k++)
                    {
                        spriteSize = sprites[i][j][k].Height;

                        sourceRectangle[i][j][k] =
                            new Rectangle[sprites[i][j][k].Width / spriteSize];

                        for (int n = 0; n < sprites[i][j][k].Width / spriteSize; n++)
                        {
                            sourceRectangle[i][j][k][n] =
                                new Rectangle(n * spriteSize, 0, spriteSize, spriteSize);
                        }
                    }
                }
            }
        }

        public static void LoadContent(Texture2D[][][] sprites)
        {
            MobManager.sprites = sprites;
            CreateSourceRectangles();
        }

        public static void LoadProjContent(Texture2D[][] sprites)
        {
            projectileSprites = sprites;
        }

        public static void ServerSideUpdate(List<Player> player)
        {
            if (sprites == null) return;
            
            // Dead enemy List removal
            for (int i = dead.Count - 1; i >= 0; i--)
            {
                if (dead[i].Update())
                {
                    dead.RemoveAt(i);
                }
            }

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Update(player);

                if (enemies[i].hp <= 0)
                {
                    Entities.Entities tempEnt = enemies[i];
                    enemies.Remove(enemies[i]);
                    dead.Add(new DeadEntity(tempEnt));
                }
            }

            Spawn(player);
        }

        public static void ClientSideUpdate()
        {
            // needed ?
        }

        private static void Spawn(List<Player> player)
        {
            if (projectileSprites == null) return;
            if (MapManager.backgroundSprite == null) return;
            
            if (enemies.Count < 20)
            {
                int x = rand.Next(0, 2);

                int[] newPos = new int[]
                {
                    rand.Next(0, MapManager.backgroundSprite.Width),
                    rand.Next(0, MapManager.backgroundSprite.Height)
                };

                switch (x)
                {
                    case 0:
                        enemies.Add(new Zombie(
                            newPos,
                            new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                            rand.Next(0, 4)));

                        enemies[enemies.Count - 1].LoadContent(
                            sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH],
                            sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH]);
                        break;

                    case 1:
                        enemies.Add(new TNTGoblin(
                            newPos,
                            new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                            rand.Next(0, 4)));

                        enemies[enemies.Count - 1].LoadContent(
                            sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT],
                            sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH]);

                        enemies[enemies.Count - 1].LoadProjectileContent(projectileSprites);
                        break;

                    default:
                        enemies.Add(new Orc(
                            newPos,
                            new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                            rand.Next(0, 4)));

                        enemies[enemies.Count - 1].LoadContent(
                            sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT],
                            sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT]);
                        break;
                }
            }
        }

        public static SpriteBatch Draw(SpriteBatch spriteBatch, EnemyHealthBar enemyHealthBar)
        {

            for (int i = 0; i < dead.Count; i++)
            {
                spriteBatch = dead[i].Draw(spriteBatch);
            }
            
            spriteBatch = enemyHealthBar.Draw(spriteBatch, enemies);

            for (int i = 0; i < enemies.Count; i++)
            {
                spriteBatch = enemies[i].Draw(spriteBatch);
            }

            return spriteBatch;
        }

        public static void Animation()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].Animation();
            }
        }
    }
}
