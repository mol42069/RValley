using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RValley.Maps.MapObjects
{
    internal enum ObjectType
    {
        STONE = 0
    }

    public static class ObjectManager
    {
        private static List<Object> _objects;
        private const int ObjectCountMax = 100;
        private static int[] _screenSize;
        private static Texture2D[] _objectSprites;

        public static void Init(int[] screenSize)
        {
            // initialize stuff
            // not if already initialized (we see this if our Object-list is initialized.)
            if (_objects != null) return;
            
            _objects = new List<Object>();
            _screenSize = screenSize;
        }

        public static void Update() 
        { 
            // Update Objects and remove them if necessary.
            for (var i = 0; i < _objects.Count; i++)
            {
                if (!_objects[i].Update()) continue;
                
                // remove the object.
                _objects.RemoveAt(i);
                i--;
            }
            
            SpawnObjects();
        }

        public static void LoadContent(Texture2D[] objectSprites)
        {
            // Load the Content for every object.
            _objectSprites = objectSprites;
        }

        public static SpriteBatch Draw(SpriteBatch spriteBatch) 
        {
            // Draw all Objects
            _objects.ToList().ForEach(o => spriteBatch = o.Draw(spriteBatch));
            
            return spriteBatch;
        }

        public static void BreakObj(int[] breakPos) {
            // break an Object at a specific point.
            foreach (var o in _objects) o.BreakObj(1, breakPos);
        }

        private static void SpawnObjects()
        { 
            // spawn as many as we want.
            while(_objects.Count < ObjectCountMax) Spawn();
        }

        private static void Spawn()
        {
            // Randomly spawn a Object
            // TODO: Probabilities should be calculated. (like map specific or level specific)
            var rnd = new Random();
            var rng = rnd.Next(0, 0);

            try
            {
                // Create the kind of Object that should be spawned 
                var obj = rng switch
                {
                    0 => new Object(new[] { -10000, 0 }, _objectSprites[(int)ObjectType.STONE]),

                    _ => new Object(new[] { -90000, 0 }, _objectSprites[(int)ObjectType.STONE])
                };
                _objects.Add(obj);

                // Change the position of the object so that it is not colliding with other _objects
                _objects[^1].pos = FindPos(new[] { _objects[^1].rect.Width, _objects[^1].rect.Height });
            }
            catch (Exception e)
            {
                Utils.Print(e.Message);
            }
        }

        private static int[] FindPos(int[] size) {
            // find a position for the object that is not colliding with other _objects
            var rnd = new Random();
            var pos = new[] { rnd.Next(0, _screenSize[0]), rnd.Next(0, _screenSize[1]) };
            var rect = new Rectangle(pos[0], pos[1], size[0], size[1]);

            // find a position for the object that is not colliding with other _objects
            while (CollisionCheck(rect)) {
                // pos = new int[2] { rnd.Next(0, this._screenSize[0]), rnd.Next(0, this._screenSize[1]) };
                pos = new[] { 2000, 2000 };
                rect.X = pos[0];
                rect.Y = pos[1];
            }
            return pos;            
        }

        private static bool CollisionCheck(Rectangle rect)
        {
            // if our Object collides with any other we can't spawn there.
            return _objects.Any(o => o.CollisionCheck(rect));
        }
    }
}
