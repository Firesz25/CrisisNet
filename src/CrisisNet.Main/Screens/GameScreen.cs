using CrisisNet.Main.Input;
using CrisisNet.Main.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Myra.Graphics2D.UI;

namespace CrisisNet.Main.Screens;

public abstract class GameScreen
{
    protected InputManager Input = null!;
    protected ScreenManager ScreenManager = null!;
    protected PrimitiveRenderer PrimitiveRenderer = null!;
    protected Desktop Desktop = null!;
    public Widget UiRoot { get; protected set; } = null!;

    public void Initialize(
        ScreenManager screenManager,
        InputManager inputManager,
        PrimitiveRenderer primitiveRenderer,
        Desktop desktop,
        Game game
    )
    {
        Input = inputManager;
        ScreenManager = screenManager;
        PrimitiveRenderer = primitiveRenderer;
        Desktop = desktop;
    }

    public bool IsOverlay { get; protected set; } = false;

    public virtual void LoadContent() { }

    public virtual void UnloadContent() { }

    public abstract void Update(GameTime gameTime);

    public abstract void Draw(SpriteBatch spriteBatch);
}
