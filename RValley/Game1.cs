using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RValley.Client.UI;
using RValley.Maps;
using System.Threading;
using RValley.Entities;
using RValley.Items.Projectiles;
using RValley.Maps.MapObjects;

namespace RValley
{
    public class Game1 : Game
    {
        private readonly GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Thread serverThread;
        private Client.Client client;
        private Texture2D[][] playerSprites;
        private Enums.GameState gameState;
        private int[] screenSize;
        private EnemyHealthBar enemyHb;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;            
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Utils.StartCoutLoop();
            
            screenSize = new[] {1800, 1000};

            graphics.PreferredBackBufferWidth = screenSize[0];
            graphics.PreferredBackBufferHeight = screenSize[1];
            graphics.ApplyChanges();
            
            ObjectManager.Init(screenSize);
            PlayerManager.Init();
            ProjectileManager.Init();

            gameState = Enums.GameState.MENU;
            
            Server.Server.Initialize(screenSize);
            client = new Client.Client();

            serverThread = new Thread(Server.Server.Update);
            serverThread.Start();
            // here we start the server thread:
            // this.serverThread = new Thread(new ThreadStart(this.server.Update));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here            

            // here we create a sprite-sheet array for all mobs.
            {
                var mobSprites = new Texture2D[(int)Enums.EnemyType.MAX][][];

                for (var i = 0; i < (int)Enums.EnemyType.MAX; i++)
                {
                    var contentPath = "Entities/Enemies/";

                    // we change the path so we get every EnemyType
                    switch (i)
                    {
                        case (int)Enums.EnemyType.GOBLIN:
                            contentPath += "Goblin/";
                            break;
                    }

                    // now we append the enemyType to the path of the spriteSheet
                    switch (i)
                    {
                        case (int)Enums.EnemyType.GOBLIN:
                            mobSprites[i] = new Texture2D[(int)Enums.GoblinClass.MAX][];

                            // now we append the enemyClass to the path of the spriteSheet
                            for (var n = 0; n < (int)Enums.GoblinClass.MAX; n++) 
                            {
                                var contentTypePath = contentPath;

                                switch (n)
                                {
                                    case (int)Enums.GoblinClass.TORCH:
                                        contentTypePath += "Torch/";
                                        break;

                                    case (int)Enums.GoblinClass.TNT:
                                        contentTypePath += "TNT/";
                                        break;
                                }

                                mobSprites[i][n] = new Texture2D[(int)Enums.EntityState.MAX_A];
                                // now we load all the spriteSheets.
                                for (var j = 0; j < (int)Enums.EntityState.MAX_A; j++)
                                {
                                    switch (j)
                                    {
                                        case (int)Enums.EntityState.RUN_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Run-Sheet");
                                            break;

                                        case (int)Enums.EntityState.RUN_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Run-Sheet_L");
                                            break;

                                        case (int)Enums.EntityState.IDLE_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Idle-Sheet");
                                            break;

                                        case (int)Enums.EntityState.IDLE_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Idle-Sheet_L");
                                            break;

                                        case (int)Enums.EntityState.P_ATTACK_R:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Primary-Attack");
                                            break;

                                        case (int)Enums.EntityState.P_ATTACK_L:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "Primary-Attack_L");
                                            break;
                                        
                                        case (int)Enums.EntityState.DEAD:
                                            mobSprites[i][n][j] = Content.Load<Texture2D>(contentTypePath + "ExplodingSkull");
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
                var mapSprite = Content.Load<Texture2D>("Environment/Maps/grass");
                MapManager.LoadContent(mapSprite);
            }

            // here we create a sprite-sheet array for all Heroes.
            {
                // TODO: change the paths when we change the sprites
                playerSprites = new Texture2D[(int)Enums.PlayerClass.MAX][];

                for (var i = 0; i < (int)Enums.PlayerClass.MAX; i++)
                {
                    var contentPath = "Entities/Friendlies/";
                    playerSprites[i] = new Texture2D[(int)Enums.EntityState.MAX_A];

                    // we change the path so we get every PlayerClass
                    switch (i) {
                        case (int)Enums.PlayerClass.KNIGHT:
                            contentPath += "Knight/";
                            break;

                            // TODO: ADD OTHER CHARACTERS
                    }

                    // then we load for every PlayerClass all EntityStates.
                    for (var j = 0; j < (int)Enums.EntityState.MAX_A; j++) 
                    {
                        switch (j) {
                            case (int)Enums.EntityState.RUN_R:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "Run-Sheet");
                                break;

                            case (int)Enums.EntityState.RUN_L:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "RunL-Sheet");
                                break;

                            case (int)Enums.EntityState.IDLE_R:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "Idle-Sheet");
                                break;

                            case (int)Enums.EntityState.IDLE_L:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "IdleL-Sheet");
                                break;

                            case (int)Enums.EntityState.P_ATTACK_R:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "PrimaryAttack");
                                break;

                            case (int)Enums.EntityState.P_ATTACK_L:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "PrimaryAttack_L");
                                break;
                                        
                            case (int)Enums.EntityState.DEAD:
                                playerSprites[i][j] = Content.Load<Texture2D>(contentPath + "ExplodingSkull");
                                break;
                        }                    
                    }
                }
                // here we load the UI sprites.

                var uiSprites = new[]
                {
                    Content.Load<Texture2D>("UI/HealthBar/HBarBg"),
                    Content.Load<Texture2D>("UI/HealthBar/HBarHealth"),
                };
                var enemyUiSprites = new[]
                {
                    Content.Load<Texture2D>("UI/EnemyHealthBar/EnemyHealthBarBG"),
                    Content.Load<Texture2D>("UI/EnemyHealthBar/EnemyHealthBar")
                };
                enemyHb = new EnemyHealthBar();
                enemyHb.LoadContent(enemyUiSprites);

                var fireBallSprites = new[] 
                {
                    Content.Load<Texture2D>("Projectiles/Fire"),
                    Content.Load<Texture2D>("Projectiles/FireBall")
                };
                var explosiveBallSprites = new[]
                {
                    Content.Load<Texture2D>("Projectiles/Explosions"),
                    Content.Load<Texture2D>("Projectiles/FireBall")
                };
                var tntSprites = new[]
                {
                    Content.Load<Texture2D>("Projectiles/TNT"),
                    explosiveBallSprites[0]
                };
                // here we add those sprites
                PlayerManager.Players[0].LoadContent(playerSprites[(int)Enums.PlayerClass.KNIGHT], uiSprites, fireBallSprites, explosiveBallSprites);

                var projectileSprites = new[] {explosiveBallSprites, fireBallSprites, tntSprites};

                MobManager.LoadProjContent(projectileSprites);            
            }

            // load Object sprites
            {
                var objectSprites = new[]
                {
                    Content.Load<Texture2D>("Environment/Objects/stone")
                };
                ObjectManager.LoadContent(objectSprites);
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
                Server.Server.Running = false;
                Utils.Running = false;
                
                Exit();
            }

            // THIS HERE WE WANT TO DO WHEN WE CHOOSE PLAYER CLASS IN_GAME!!!

            switch (gameState) 
            {
                case Enums.GameState.MENU:
                    break;

                case Enums.GameState.IN_GAME:
                    client.Update();
                    var tempPlayerCount = PlayerManager.Players.Count;

                    foreach (var p in PlayerManager.Players)
                        if (p.hp <= 0) tempPlayerCount--;
                   
                    if (tempPlayerCount == 0) 
                        gameState = Enums.GameState.MENU;

                    break;         
                
                case Enums.GameState.MAX:
                    Utils.Print("ERROR the Game-state is wrong");
                    break;
            }

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin();

            // TODO: Add your drawing code here

            switch (gameState) 
            {
                case Enums.GameState.IN_GAME:
                    spriteBatch = InGameDraw(spriteBatch);
                    break;

                case Enums.GameState.MENU:
                    if (PlayerManager.Players[0].spriteSheets != null) gameState = Enums.GameState.IN_GAME;
                    break;
                
                case Enums.GameState.MAX:
                    return;
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }

        private SpriteBatch InGameDraw(SpriteBatch batch) 
        {
            batch = client.Draw(batch, enemyHb);

            return batch;
        }
    }
}
