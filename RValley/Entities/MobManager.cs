
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using RValley.Entities.Enemies;
using RValley.Entities;
using RValley.Maps;
using RValley.Client.UI;

namespace RValley
{
    internal static class MobManager
    {
        public static List<Enemies> _enemies = new List<Enemies>();
        public static List<DeadEntity> dead = new List<DeadEntity>();

        private static Texture2D[][][] sprites;     // [Type of enemy][SubEnemyType][]
        private static Texture2D[][] projectileSprites;
        private static Rectangle[][][][] sourceRectangle;
        private static Random rand = new Random();
        private static int _maxEnemyCount = 20;

        private static void CreateSourceRectangles()
        {
            // Creates all SourceRectangles for a Spritesheet. not Performative, so only do it during init.
            sourceRectangle = new Rectangle[sprites.Length][][][];

            for (var i = 0; i < sprites.Length; i++)
            {
                sourceRectangle[i] = new Rectangle[sprites[i].Length][][];

                for (var j = 0; j < sprites[i].Length; j++)
                {
                    sourceRectangle[i][j] = new Rectangle[sprites[i][j].Length][];

                    for (var k = 0; k < sprites[i][j].Length; k++)
                    {
                        var spriteSize = sprites[i][j][k].Height;

                        sourceRectangle[i][j][k] = new Rectangle[sprites[i][j][k].Width / spriteSize];

                        for (var n = 0; n < sprites[i][j][k].Width / spriteSize; n++)
                        {
                            sourceRectangle[i][j][k][n] = new Rectangle(n * spriteSize, 0, spriteSize,
                                                                        spriteSize);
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
            for (var i = dead.Count - 1; i >= 0; i--)
            {
                if (dead[i].Update())
                {
                    dead.RemoveAt(i);
                }
            }

            for (var i = _enemies.Count - 1; i >= 0; i--)
            {
                _enemies[i].Update(player);

                if (_enemies[i].hp <= 0)
                {
                    Entities.Entities tempEnt = _enemies[i];
                    _enemies.Remove(_enemies[i]);
                    dead.Add(new DeadEntity(tempEnt));
                    
                    // TODO: Build a real round/difficulty System. (Not just AdjustDifficulty after a enemy dies.)
                    AdjustDifficulty(1.1f);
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
            if (projectileSprites == null || MapManager.backgroundSprite == null || _enemies.Count >= 20) return;

            var x = rand.Next(0, 2);

            var newPos = new int[]
            {
                rand.Next(0, MapManager.backgroundSprite.Width),
                rand.Next(0, MapManager.backgroundSprite.Height)
            };

            switch (x)
            { 
                case 0: 
                    _enemies.Add(new Zombie(newPos,new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                                            rand.Next(0, 4)));

                    _enemies[-1].LoadContent(
                        sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH],
                        sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH]);
                    break;

                case 1:
                    _enemies.Add(new TNTGoblin(newPos,
                                              new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                                              rand.Next(0, 4)));

                    _enemies[^1].LoadContent(
                        sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT],
                        sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TORCH]);

                    _enemies[^1].LoadProjectileContent(projectileSprites);
                    break;

                default:
                    _enemies.Add(new Orc(newPos,
                                         new int[] { rand.Next(-50, 50), rand.Next(-50, 50) },
                                         rand.Next(0, 4)));

                    _enemies[-1].LoadContent(
                        sprites[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT],
                        sourceRectangle[(int)enums.EnemyType.GOBLIN][(int)enums.GoblinClass.TNT]);
                    break;
            }
        }

        public static SpriteBatch Draw(SpriteBatch spriteBatch, EnemyHealthBar enemyHealthBar)
        {
            foreach (var d in dead) spriteBatch = d.Draw(spriteBatch);
            
            spriteBatch = enemyHealthBar.Draw(spriteBatch, _enemies);

            foreach (var e in _enemies) spriteBatch = e.Draw(spriteBatch);

            return spriteBatch;
        }

        public static void Animation()
        {
            foreach(var e in _enemies) e.Animation();
        }

        public static void AdjustDifficulty(float difficultyAdj)
        {
            _maxEnemyCount = (int)(_maxEnemyCount * difficultyAdj);
        }
    }
}