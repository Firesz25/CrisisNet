using System.Collections.Generic;
using CrisisNet.Main.Input;
using CrisisNet.Main.Rendering;
using CrisisNet.Main.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Myra.Graphics2D.UI;

public class ScreenManager
{
    private readonly Game _game;
    private readonly InputManager _input;
    private readonly PrimitiveRenderer _primitiveRenderer;
    private readonly Desktop _desktop = new();
    private readonly Stack<GameScreen> _screens = new();

    public ScreenManager(Game game, InputManager input, SpriteBatch spriteBatch)
    {
        _game = game;
        _input = input;

        var pixel = new Texture2D(game.GraphicsDevice, 1, 1);
        pixel.SetData([Color.White]);
        _primitiveRenderer = new PrimitiveRenderer(spriteBatch, pixel);
    }

    public void ExitGame()
    {
        _game.Exit();
    }

    public void PushScreen(GameScreen screen)
    {
        screen.Initialize(this, _input, _primitiveRenderer, _desktop, _game);
        screen.LoadContent();
        _screens.Push(screen);

        SyncDesktopRoot();
        _input.ConsumeAll();
    }

    public void PopScreen()
    {
        if (_screens.Count > 0)
        {
            var top = _screens.Pop();
            top.UnloadContent();

            SyncDesktopRoot();
            _input.ConsumeAll();
        }
    }

    public void ChangeScreen(GameScreen newScreen)
    {
        while (_screens.Count > 0)
        {
            var top = _screens.Pop();
            top.UnloadContent();
        }
        PushScreen(newScreen);
    }

    private void SyncDesktopRoot()
    {
        // Point Myra's Desktop to the topmost screen's UI (or null if empty)
        _desktop.Root = _screens.Count > 0 ? _screens.Peek().UiRoot : null;
    }

    public void Update(GameTime gameTime)
    {
        if (_screens.Count > 0)
        {
            _screens.Peek().Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (_screens.Count == 0)
            return;

        var screensToDraw = new List<GameScreen>();
        foreach (var screen in _screens)
        {
            screensToDraw.Add(screen);
            if (!screen.IsOverlay)
                break;
        }
        spriteBatch.Begin();
        // 1. Draw game world / sprites first
        for (int i = screensToDraw.Count - 1; i >= 0; i--)
        {
            screensToDraw[i].Draw(spriteBatch);
        }
        spriteBatch.End();
        // 2. Render Myra UI on top (after SpriteBatch.End() has finished)
        _desktop.Render();
    }
}
