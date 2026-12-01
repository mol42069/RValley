
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RValley.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RValley.Maps
{
    public static class MapManager
    {
        public static Texture2D backgroundSprite;
        private static Rectangle mapRectangle;
        private static int[] position = new int[2];

        public static void Initialize(int[] startingPos)
        {
            position = startingPos;
        }

        public static void Update(int[] playerPos, int[] screenSize)
        {
            // Update where the rectangle is so the player is always in the middle of the screen.
            CalcMapPosition(playerPos, screenSize);

            // Update the position of the background sprite.
            mapRectangle.X = position[0];
            mapRectangle.Y = position[1];
        }

        public static void CalcMapPosition(int[] playerPos, int[] screenSize)
        {
            // Following Camera X-Axis:
            if (playerPos[0] <= screenSize[0] / 2)
            {
                position[0] = 0;
            }
            else if (playerPos[0] >= (backgroundSprite.Width * -1 + (screenSize[0] / 2)) * -1)
            {
                position[0] = -(backgroundSprite.Width - screenSize[0]);
            }
            else
            {
                position[0] = (playerPos[0] - (screenSize[0] / 2)) * -1;
            }

            // Following Camera Y-Axis:
            if (playerPos[1] <= screenSize[1] / 2)
            {
                position[1] = 0;
            }
            else if (playerPos[1] >= (backgroundSprite.Height * -1 + (screenSize[1] / 2)) * -1)
            {
                position[1] = -(backgroundSprite.Height - screenSize[1]);
            }
            else
            {
                position[1] = (playerPos[1] - (screenSize[1] / 2)) * -1;
            }
        }

        public static void LoadContent(Texture2D backgroundSprite)
        {
            MapManager.backgroundSprite = backgroundSprite;

            mapRectangle = new Rectangle(
                position[0],
                position[1],
                backgroundSprite.Width,
                backgroundSprite.Height
            );
        }

        // Calculate the screen position of an entity.
        public static int[] calculateDrawPositionEntity(int[] realPosition)
        {
            int[] drawPosition = new int[2]
            {
                realPosition[0] + position[0],
                realPosition[1] + position[1]
            };

            return drawPosition;
        }

        // Calculate the real world position of an entity.
        public static int[] calculateRealPositionEntity(int[] drawPosition)
        {
            int[] realPosition = new int[2]
            {
                drawPosition[0] - position[0],
                drawPosition[1] - position[1]
            };

            return realPosition;
        }

        public static SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(backgroundSprite, mapRectangle, Color.White);
            return spriteBatch;
        }
    }
}
