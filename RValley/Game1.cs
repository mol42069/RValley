using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RValley.Client.UI;
using RValley.Entities;
using RValley.Items.Projectiles;
using RValley.Maps;
using System.Threading;

namespace RValley
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Thread serverThread;
        private Server.Server server;
        private Client.Client client;
        private Player player;
        private Texture2D[][] playerSprites;
        public enums.GameState gameState;
        private int[] screenSize;
        public EnemyHealthBar enemyHB;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;            
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Utils.StartCoutLoop();
            
            this.screenSize = new int[2] {1800, 1000};

            this._graphics.PreferredBackBufferWidth = this.screenSize[0];
            this._graphics.PreferredBackBufferHeight = this.screenSize[1];
            this._graphics.ApplyChanges();

            this.gameState = enums.GameState.MENU;
            this.player = new Player();
            
            this.server = new Server.Server(this.screenSize);
            this.client = new Client.Client(this.server);

            this.serverThread = new Thread(this.server.Update);
            this.serverThread.Start();
            // here we start the server thread:
            // this.serverThread = new Thread(new ThreadStart(this.server.Update));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            this._spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here            

            // here we create an sprite-sheet array for all mobs.
            {
                Texture2D[][][] mobSprites = new Texture2D[(int)enums.EnemyType.MAX][][];
                string contentTypePath = "";

                for (int i = 0; i < (int)enums.EnemyType.MAX; i++)
                {
                    string contentPath = "Entities/Enemies/";

                    // we change the path so we get every EnemyType
                    switch (i)
                    {
                        case (int)enums.EnemyType.GOBLIN:
                            contentPath += "Goblin/";
                            break;

                        default:
                            break;
                    }

                    // now we append the enemyType to the path of the spriteSheet
                    switch (i)
                    {
                        case (int)enums.EnemyType.GOBLIN:
                            mobSprites[i] = new Texture2D[(int)enums.GoblinClass.MAX][];

                            // now we append the enemyClass to the path of the spriteSheet
                            for (int n = 0; n < (int)enums.GoblinClass.MAX; n++) 
                            {
                                contentTypePath = contentPath;

                                switch (n)
                                {
                                    case (int)enums.GoblinClass.TORCH:
                                        contentTypePath += "Torch/";
                                        break;

                                    case (int)enums.GoblinClass.TNT:
                                        contentTypePath += "TNT/";
                                        break;

                                    default:
                                        break;
                                }

                                mobSprites[i][n] = new Texture2D[(int)enums.EntityState.MAXA];
                                // now we load all the spriteSheets.
                                for (int j = 0; j < (int)enums.EntityState.MAXA; j++)
                                {
                                    switch (j)
                                    {
                                        case (int)enums.EntityState.RUN_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Run-Sheet");
                                            break;

                                        case (int)enums.EntityState.RUN_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Run-Sheet_L");
                                            break;

                                        case (int)enums.EntityState.IDLE_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Idle-Sheet");
                                            break;

                                        case (int)enums.EntityState.IDLE_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Idle-Sheet_L");
                                            break;

                                        case (int)enums.EntityState.PATTACK_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Primary-Attack");
                                            break;

                                        case (int)enums.EntityState.PATTACK_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Primary-Attack_L");
                                            break;
                                        
                                        case (int)enums.EntityState.DEAD:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "ExplodingSkull");
                                            break;

                                        default:
                                            break;
                                    }
                                }
                            }
                            break;                          
                    }
                }
                // now we give these spritesheets to the mob manager.
                MobManager.LoadContent(mobSprites);
            }
            
            // here we load the maps (currently only one)
            {
                Texture2D mapSprite = Content.Load<Texture2D>("Environment/Maps/grass");
                MapManager.LoadContent(mapSprite);
            }

            // here we create an sprite-sheet array for all Heroes.
            {
                // TODO: change the paths when we change the sprites
                this.playerSprites = new Texture2D[(int)enums.PlayerClass.MAX][];

                for (int i = 0; i < (int)enums.PlayerClass.MAX; i++)
                {
                    string contentPath = "Entities/Friendlies/";
                    this.playerSprites[i] = new Texture2D[(int)enums.EntityState.MAXA];

                    // we change the path so we get every PlayerClass
                    switch (i) {
                        case (int)enums.PlayerClass.KNIGHT:
                            contentPath += "Knight/";
                            break;

                            // TODO: ADD OTHER CHARACTERS

                        default:
                            break;
                    }

                    // then we load for every PlayerClass all EntityStates.
                    for (int j = 0; j < (int)enums.EntityState.MAXA; j++) 
                    {
                        switch (j) {
                            case (int)enums.EntityState.RUN_R:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "Run-Sheet");
                                break;

                            case (int)enums.EntityState.RUN_L:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "RunL-Sheet");
                                break;

                            case (int)enums.EntityState.IDLE_R:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "Idle-Sheet");
                                break;

                            case (int)enums.EntityState.IDLE_L:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "IdleL-Sheet");
                                break;

                            case (int)enums.EntityState.PATTACK_R:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "PrimaryAttack");
                                break;

                            case (int)enums.EntityState.PATTACK_L:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "PrimaryAttack_L");
                                break;
                                        
                            case (int)enums.EntityState.DEAD:
                                this.playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "ExplodingSkull");
                                break;

                            default:
                                    break;
                        }                    
                    }
                }
                // here we load the UI sprites.

                Texture2D[] UiSprites = new Texture2D[2]
                {
                    Content.Load<Texture2D>("UI/HealthBar/HBarBg"),
                    Content.Load<Texture2D>("UI/HealthBar/HBarHealth"),
                };
                Texture2D[] EnemyUISprites = new Texture2D[2]
                {
                    Content.Load<Texture2D>("UI/EnemyHealthBar/EnemyHealthBarBG"),
                    Content.Load<Texture2D>("UI/EnemyHealthBar/EnemyHealthBar")
                };
                this.enemyHB = new EnemyHealthBar();
                this.enemyHB.LoadContent(EnemyUISprites);

                Texture2D[] FireBallSprites = new Texture2D[2] 
                {
                    Content.Load<Texture2D>("Projectiles/Fire"),
                    Content.Load<Texture2D>("Projectiles/FireBall")
                };
                Texture2D[] ExplosiveBallSprites = new Texture2D[2]
                {
                    Content.Load<Texture2D>("Projectiles/Explosions"),
                    Content.Load<Texture2D>("Projectiles/FireBall")
                };
                Texture2D[] TNTSprites = new Texture2D[2]
                {
                    Content.Load<Texture2D>("Projectiles/TNT"),
                    ExplosiveBallSprites[0]
                };
                // here we add those sprites
                this.server.player[0].LoadContent(this.playerSprites[(int)enums.PlayerClass.KNIGHT], UiSprites, FireBallSprites, ExplosiveBallSprites);

                Texture2D[][] projectileSprites = new Texture2D[(int)ProjEnums.Projectile.MAX][] {ExplosiveBallSprites, FireBallSprites, TNTSprites};

                MobManager.LoadProjContent(projectileSprites);            
            }

            // load Object sprites
            {
                Texture2D[][] objectSprites = new Texture2D[1][];
                objectSprites[0] = new Texture2D[1]
                {
                    Content.Load<Texture2D>("Environment/Objects/stone")
                };
                this.server.objectManager.LoadContent(objectSprites);
            }
            
            // load Damage Number Font
            {
                DmgNumberManager.Initialize(Content.Load<SpriteFont>("Fonts/DamageFont"));
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                this.server.running = false;
                Utils.Running = false;
                
                Exit();
            }

            // THIS HERE WE WANT TO DO WHEN WE CHOOSE PLAYERCLASS INGAME!!!

            switch (this.gameState) 
            {
                case enums.GameState.MENU:

                    break;

                case enums.GameState.INGAME:
                    this.client.Update();
                    int tempPlayerCount = this.server.player.Count;
                    for (int i = 0; i < this.server.player.Count; i++)
                        if (this.server.player[i].hp <= 0) tempPlayerCount--;
                   
                    if (tempPlayerCount == 0) 
                        this.gameState = enums.GameState.MENU;

                    break;            
            }

            // we start the server thread after the server and all its stuff is initialized and running.
            if (!this.server.running && this.server.initialized) this.serverThread.Start();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            this._spriteBatch.Begin();

            // TODO: Add your drawing code here

            switch (this.gameState) 
            {
                case enums.GameState.INGAME:
                    this._spriteBatch = this.InGameDraw(this._spriteBatch);
                    break;

                case enums.GameState.MENU:
                    if (this.server.player[0].spriteSheets != null) this.gameState = enums.GameState.INGAME;
                    break;
            }
            this._spriteBatch.End();
            base.Draw(gameTime);
        }

        private SpriteBatch InGameDraw(SpriteBatch spriteBatch) 
        {
            spriteBatch = this.client.Draw(spriteBatch, this.enemyHB);

            return spriteBatch;
        }
    }
}
