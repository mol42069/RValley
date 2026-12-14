using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RValley.Client.UI;
using RValley.Maps;
using System.Diagnostics;
using System.Threading;

namespace RValley.Client
{
    internal class Client
    {
        // WE MAINLY USE VARIABLES FROM THE SERVER CLASS 
        private Thread keyHandler;
        private float[] move;
        private readonly long stillAliveTimerMaxMs;
        private bool stillAliveSignal, running, mouseClicked, pastMouseClicked;
        private readonly Stopwatch stopwatch;
        private int[] mousePosition;

        public Client()
        {
            mouseClicked = false;
            pastMouseClicked = false;

            running = true;
            stillAliveSignal = true;
            stillAliveTimerMaxMs = 1000;
            stopwatch = new Stopwatch();
            
            keyHandler = new Thread(KeyHandler);
            keyHandler.Start();
            
            mousePosition = new int[2] { 0, 0 };
        }

        public void Update() {
            // here we send the server a still-alive msg.
            Server.Server.stillAliveSignal = true;
            stillAliveSignal = true;
            
            // here we update the mouse position.
            
            // HERE WE RUN THINGS LIKE ANIMATION AS WELL AS THE PLAYER.

            Server.Server.player[0].Update(MobManager._enemies);
            Server.Server.player[0].Movement(move);

            // here we do the attacks.

            if (!Server.Server.player[0].primaryAttackActive && Server.Server.player[0].primaryAttackFinished)
            {
                Server.Server.player[0].primaryAttackFinished = false;
                Server.Server.player[0].PrimaryAttack(MobManager._enemies, mousePosition);

            }

            Server.Server.player[0].AutoAttack(MobManager._enemies);

            var mouseState = Mouse.GetState();

            switch (mouseState.LeftButton)
            {
                case ButtonState.Pressed:
                    mouseClicked = true;
                    break;
                case ButtonState.Released:
                    mouseClicked = false;
                    break;
            }
            
            if (pastMouseClicked && !mouseClicked)
            {
                // here we want to do things which are on mouse-click release.

                Server.Server.player[0].mouseReleased = true;
                Server.Server.player[0].mousePress = false;
            }
            else if (mouseClicked)
            {
                // here we want to do things which are on mouse-click press

                Server.Server.player[0].mouseReleased = false;
                Server.Server.player[0].mousePress = true;
            }
            else
            {
                // we need to set those variables back to false.

                Server.Server.player[0].mouseReleased = false;
                Server.Server.player[0].mousePress = false;
            }

            if (pastMouseClicked && !mouseClicked)
            {
                mousePosition = new int[2] { mouseState.X, mouseState.Y };
                
                Server.Server.player[0].direction = mousePosition[0] < Server.Server.player[0].drawBox.Center.X;
                Server.Server.player[0].primaryAttackActive = true;
            }

            pastMouseClicked = mouseClicked;

            DmgNumberManager.Update();
            
            // we do the animations.
            Server.Server.player[0].Animation();
            MobManager.Animation();
        }

        public void KeyHandler() {
            // here we send the KeyStrokes and we poll the keyboard.
            this.move = new float[2] {0, 0};
            this.stopwatch.Start();
            while (this.running)
            {
                if (this.stopwatch.ElapsedMilliseconds >= this.stillAliveTimerMaxMs)
                {
                    // here we check the still alive signal
                    this.stopwatch.Stop();

                    if (this.stillAliveSignal)
                    {
                        this.stillAliveSignal = false;
                        this.stopwatch.Reset();
                        this.stopwatch.Start();
                    }
                    else
                    {
                        this.running = false;
                        return;
                    }
                }

                try
                {
                    KeyboardState state = Keyboard.GetState();

                    /*if (state.IsKeyDown(Keys.Escape))
                    {

                    }*/
                    if (state.IsKeyDown(Keys.A) && !(state.IsKeyDown(Keys.D)))
                    {
                        this.move[0] = -1;
                    }
                    else if (state.IsKeyDown(Keys.D) && !(state.IsKeyDown(Keys.A)))
                    {
                        this.move[0] = 1;
                    }
                    else
                    {
                        this.move[0] = 0;
                    }
                    if (state.IsKeyDown(Keys.W) && !(state.IsKeyDown(Keys.S)))
                    {
                        this.move[1] = -1;

                    }
                    else if (state.IsKeyDown(Keys.S) && !(state.IsKeyDown(Keys.W)))
                    {
                        this.move[1] = 1;
                    }
                    else
                    {
                        this.move[1] = 0;
                    }
                } 
                catch 
                {
                    
                }
            }
        }
    
        public SpriteBatch Draw(SpriteBatch spriteBatch, EnemyHealthBar enemyHealthBar) {

            // HERE WE DRAW EVERYTHING:
            spriteBatch = MapManager.Draw(spriteBatch);
            
            //spriteBatch = Server.Server.objectManager.Draw(spriteBatch, Server.Server.mapManager);
            spriteBatch = MobManager.Draw(spriteBatch, enemyHealthBar);
            
            for (int i = 0; i < Server.Server.player.Count; i++)
            {
                spriteBatch = Server.Server.player[i].Draw(spriteBatch);
            }

            spriteBatch = DmgNumberManager.Draw(spriteBatch);
            
            spriteBatch = Server.Server.player[0].healthBar.Draw(spriteBatch, Server.Server.player[0]);    // we have to make sure somewhere that player[0] is the player which is running on this machine

            return spriteBatch;
        }
    }
}
