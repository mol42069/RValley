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
        private long stillAliveTimerMax_ms;
        private bool stillAliveSignal, running, mouseClicked, pastMouseClicked;
        private Stopwatch stopwatch;
        private int[] mousePosition;

        public Client()
        {
            this.mouseClicked = false;
            this.pastMouseClicked = false;

            this.running = true;
            this.stillAliveSignal = true;
            this.stillAliveTimerMax_ms = 1000;
            this.stopwatch = new Stopwatch();
            this.keyHandler = new Thread(KeyHandler);
            this.keyHandler.Start();
            this.mousePosition = new int[2] { 0, 0 };
        }

        public void Update() {
            // here we send the server a still-alive msg.
            Server.Server.stillAliveSignal = true;
            this.stillAliveSignal = true;
            
            // here we update the mouse position.
            
            // HERE WE RUN THINGS LIKE ANIMATION AS WELL AS THE PLAYER.

            Server.Server.player[0].Update(MobManager.enemies);
            Server.Server.player[0].Movement(this.move);

            // here we do the attacks.

            if (!Server.Server.player[0].primaryAttackActive && Server.Server.player[0].primaryAttackFinished)
            {
                Server.Server.player[0].primaryAttackFinished = false;
                Server.Server.player[0].PrimaryAttack(MobManager.enemies, this.mousePosition);

            }

            Server.Server.player[0].AutoAttack(MobManager.enemies);

            var mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Released)
            {
                this.mouseClicked = false;
            }
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                this.mouseClicked = true;
            }

            if (this.pastMouseClicked && !this.mouseClicked)
            {
                // here we want to do things which are on mouse-click release.

                Server.Server.player[0].mouseReleased = true;
                Server.Server.player[0].mousePress = false;
            }
            else if (this.mouseClicked)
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

            if (this.pastMouseClicked && !this.mouseClicked)
            {
                this.mousePosition = new int[2] { mouseState.X, mouseState.Y };
                if (this.mousePosition[0] < Server.Server.player[0].drawBox.Center.X)
                {
                    Server.Server.player[0].direction = true;
                }
                else 
                {
                    Server.Server.player[0].direction = false;
                }
                Server.Server.player[0].primaryAttackActive = true;
            }

            this.pastMouseClicked = this.mouseClicked;

            DmgNumberManager.Update();
            
            // we do the animations.
            Server.Server.player[0].Animation();
            MobManager.Animation();

            return;
        }

        public void KeyHandler() {
            // here we send the KeyStrokes and we poll the keyboard.
            this.move = new float[2] {0, 0};
            this.stopwatch.Start();
            while (this.running)
            {
                if (this.stopwatch.ElapsedMilliseconds >= this.stillAliveTimerMax_ms)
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
