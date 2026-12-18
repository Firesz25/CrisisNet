using CrisisNet.Main.Gameplay;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Myra.Graphics2D.UI;
using static CrisisNet.Main.UI.WidgetFactory;

namespace CrisisNet.Main.Screens;

public class MainMenuScreen : GameScreen
{
    public override void LoadContent()
    {
        UiRoot = CreateMenu();
    }

    public override void Update(GameTime gameTime) { }

    public override void Draw(SpriteBatch spriteBatch) { }

    private Widget CreateMenu()
    {
        var panel = new VerticalStackPanel
        {
            Spacing = 16,
            Width = 280,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        panel.Widgets.Add(
            new Label { Text = "CrisisNet", HorizontalAlignment = HorizontalAlignment.Center }
        );

        panel.Widgets.Add(CreateButton("Nowa gra", OnNewGame));

        panel.Widgets.Add(
            CreateButton(
                "Scenariusze",
                () => {
                    // Open scenario selection
                }
            )
        );

        panel.Widgets.Add(
            CreateButton(
                "Instrukcja",
                () => {
                    // Open tutorial
                }
            )
        );

        panel.Widgets.Add(CreateButton("Wyjście", OnExit));

        return panel;
    }

    private void OnNewGame()
    {
        ScreenManager.ChangeScreen(new GameplayScreen(new GameSession()));
    }

    private void OnExit()
    {
        ScreenManager.ExitGame();
    }
}
