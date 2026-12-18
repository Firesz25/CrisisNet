using CrisisNet.Main.Screens;
using CrisisNet.Main.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Myra.Graphics2D.UI;

public class PauseScreen : GameScreen
{
    public PauseScreen()
    {
        IsOverlay = true;
    }

    public override void LoadContent()
    {
        UiRoot = CreateUI();
    }

    public override void Update(GameTime gameTime) { }

    public override void Draw(SpriteBatch spriteBatch) { }

    private Widget CreateUI()
    {
        var panel = new VerticalStackPanel
        {
            Spacing = 16,
            Width = 280,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        panel.Widgets.Add(
            new Label { Text = "Pauza", HorizontalAlignment = HorizontalAlignment.Center }
        );

        panel.Widgets.Add(WidgetFactory.CreateButton("Wznów", OnResume));

        return panel;
    }

    private void OnResume()
    {
        ScreenManager.PopScreen();
    }
}
