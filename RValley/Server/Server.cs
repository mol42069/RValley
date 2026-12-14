using RValley.Entities;
using RValley.Maps;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using ObjectManager = RValley.Maps.MapObjects.ObjectManager;

namespace RValley.Server
{
    internal static class Server
    {
        public static bool running, initialized, stillAliveSignal;

        private static Stopwatch sAStopwatch, stopwatch;
        private static Thread networkingThread;

        public static ObjectManager objectManager;
        public static List<Player> player;

        public static long stillAliveTimerMax_ms, frameTime_ms;
        public static int tickrate;
        public static int[] screenSize;

        public static void Initialize(int[] screenSize)
        {
            // Prevent multiple initializations
            if (initialized)
                return;

            Server.screenSize = screenSize;

            running = true;
            initialized = false;
            stillAliveSignal = false;

            player = new List<Player>();
            player.Add(new Player());

            int[] startingmappos = new int[2] { -100, -100 };

            stopwatch = new Stopwatch();
            sAStopwatch = new Stopwatch();

            objectManager = new ObjectManager(screenSize);

            stillAliveTimerMax_ms = 1000;

            tickrate = 128;
            frameTime_ms = (long)(1000 / tickrate);

            initialized = true;
        }

        public static void Update()
        {
            if (!initialized)
                return;

            sAStopwatch.Start();
            stopwatch.Start();

            while (running)
            {
                // Here we check the still alive signal
                stopwatch.Start();

                if (sAStopwatch.ElapsedMilliseconds >= stillAliveTimerMax_ms)
                {
                    sAStopwatch.Stop();

                    if (stillAliveSignal)
                    {
                        stillAliveSignal = false;
                        sAStopwatch.Reset();
                        sAStopwatch.Start();
                    }
                    else
                    {
                        running = false;
                        return;
                    }
                }

                // BETWEEN THE LINES GOES THE GAME CODE:
                // ------------------------------------------------------------

                MapManager.Update(player[0].position, screenSize);

                // Here we manage the draw positions
                for (int i = 0; i < player.Count; i++)
                {
                    player[i].drawPosition =
                        MapManager.calculateDrawPositionEntity(player[i].position);
                }

                MobManager.ServerSideUpdate(player);

                // ------------------------------------------------------------

                // Run the server at the given tickrate
                stopwatch.Stop();

                if (stopwatch.ElapsedMilliseconds < frameTime_ms)
                {
                    Thread.Sleep((int)(frameTime_ms - stopwatch.ElapsedMilliseconds));

                    stopwatch.Reset();
                    stopwatch.Start();
                }
            }
        }

        // Networking runs in a separate thread
        private static void Networking()
        {
        }
    }
}
