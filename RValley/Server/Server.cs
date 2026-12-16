using RValley.Entities;
using RValley.Maps;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using RValley.Items.Projectiles;
using ObjectManager = RValley.Maps.MapObjects.ObjectManager;

namespace RValley.Server
{
    internal static class Server
    {
        public static bool Running, StillAliveSignal;
        private static bool _initialized;
        
        private static Stopwatch _sAStopwatch, _stopwatch;

        private static long _stillAliveTimerMaxMs, _frameTimeMs;
        private static int _tickRate;
        private static int[] _screenSize;

        public static void Initialize(int[] screenSize)
        {
            // Prevent multiple initializations / loss of data
            if (_initialized) return;

            Server._screenSize = screenSize;

            Running = true;
            _initialized = false;
            StillAliveSignal = false;

            ObjectManager.Init(screenSize);
            
            PlayerManager.Add(new Player());

            _stopwatch = new Stopwatch();
            _sAStopwatch = new Stopwatch();

            _stillAliveTimerMaxMs = 1000;

            _tickRate = 128;
            _frameTimeMs = 1000 / _tickRate;

            _initialized = true;
        }

        public static void Update()
        {
            if (!_initialized)
                return;

            _sAStopwatch.Start();
            _stopwatch.Start();

            while (Running)
            {
                // Here we check the still alive signal
                _stopwatch.Start();

                if (_sAStopwatch.ElapsedMilliseconds >= _stillAliveTimerMaxMs)
                {
                    _sAStopwatch.Stop();

                    if (StillAliveSignal)
                    {
                        StillAliveSignal = false;
                        _sAStopwatch.Reset();
                        _sAStopwatch.Start();
                    }
                    else
                    {
                        Running = false;
                        return;
                    }
                }

                // BETWEEN THE LINES GOES THE GAME CODE:
                // ------------------------------------------------------------

                MapManager.Update(PlayerManager.Players[0].position, _screenSize);

                // Here we manage the draw positions
                foreach (var p in PlayerManager.Players) p.drawPosition = MapManager.CalculateDrawPositionEntity(p.position);

                MobManager.ServerSideUpdate();
                ProjectileManager.Update();

                // ------------------------------------------------------------

                // Run the server at the given tick-rate
                _stopwatch.Stop();

                if (_stopwatch.ElapsedMilliseconds < _frameTimeMs)
                {
                    Thread.Sleep((int)(_frameTimeMs - _stopwatch.ElapsedMilliseconds));

                    _stopwatch.Reset();
                    _stopwatch.Start();
                }
            }
        }
    }
}
