using CrisisNet.Main.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Myra;

namespace CrisisNet.Main;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private InputManager _input = null!;
    private ScreenManager _manager = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 800,
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        Window.Title = "CrisisNet";
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _input = new InputManager();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        MyraEnvironment.Game = this;

        _manager = new ScreenManager(this, _input, _spriteBatch);
        _manager.PushScreen(new Screens.MainMenuScreen());
        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        _input.Update();
        _manager.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(11, 25, 38));
        _manager.Draw(_spriteBatch);
        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
