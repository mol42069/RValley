
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RValley.Maps.MapObjects;

namespace RValley.Maps
{
    public static class MapManager
    {
        public static Texture2D BackgroundSprite;
        private static Rectangle _mapRectangle;
        private static int[] _position = new int[2];

        public static void Initialize(int[] startingPos)
        {
            _position = startingPos;
        }

        public static void Update(int[] playerPos, int[] screenSize)
        {
            // Update where the rectangle is so the Players is always in the middle of the screen.
            CalcMapPosition(playerPos, screenSize);
            
            // Update the Objects.
            ObjectManager.Update();

            // Update the _position of the background sprite.
            _mapRectangle.X = _position[0];
            _mapRectangle.Y = _position[1];
        }

        private static void CalcMapPosition(int[] playerPos, int[] screenSize)
        {
            // Following Camera X-Axis:
            if (playerPos[0] <= screenSize[0] / 2)
            {
                _position[0] = 0;
            }
            else if (playerPos[0] >= (BackgroundSprite.Width * -1 + (screenSize[0] / 2)) * -1)
            {
                _position[0] = -(BackgroundSprite.Width - screenSize[0]);
            }
            else
            {
                _position[0] = (playerPos[0] - (screenSize[0] / 2)) * -1;
            }

            // Following Camera Y-Axis:
            if (playerPos[1] <= screenSize[1] / 2)
            {
                _position[1] = 0;
            }
            else if (playerPos[1] >= (BackgroundSprite.Height * -1 + (screenSize[1] / 2)) * -1)
            {
                _position[1] = -(BackgroundSprite.Height - screenSize[1]);
            }
            else
            {
                _position[1] = (playerPos[1] - (screenSize[1] / 2)) * -1;
            }
        }

        public static void LoadContent(Texture2D backgroundSprite)
        {
            BackgroundSprite = backgroundSprite;

            _mapRectangle = new Rectangle(
                _position[0],
                _position[1],
                backgroundSprite.Width,
                backgroundSprite.Height
            );
        }

        // Calculate the screen _position of an entity.
        public static int[] CalculateDrawPositionEntity(int[] realPosition)
        {
            var drawPosition = new[]
            {
                realPosition[0] + _position[0],
                realPosition[1] + _position[1]
            };

            return drawPosition;
        }

        // Calculate the real world _position of an entity.
        public static int[] CalculateRealPositionEntity(int[] drawPosition)
        {
            var realPosition = new[]
            {
                drawPosition[0] - _position[0],
                drawPosition[1] - _position[1]
            };

            return realPosition;
        }

        public static SpriteBatch Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(BackgroundSprite, _mapRectangle, Color.White);
            spriteBatch = ObjectManager.Draw(spriteBatch);
            return spriteBatch;
        }
    }
}
