using System.Linq;
using CrisisNet.Main.Gameplay;
using CrisisNet.Main.Models;
using CrisisNet.Main.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D.UI;
using static CrisisNet.Main.UI.WidgetFactory;

namespace CrisisNet.Main.Screens;

public class GameplayScreen(GameSession session) : GameScreen
{
    private readonly GameSession _session = session;
    private MapRenderer _map = null!;

    public override void LoadContent()
    {
        _map = new MapRenderer(PrimitiveRenderer);
        UiRoot = CreateUI();
    }

    public override void Update(GameTime gameTime)
    {
        if (Input.IsKeyPressed(Keys.Escape))
        {
            PauseGame();
        }

        if (Input.IsLeftClickPressed())
        {
            if (_map.Bound.Contains(Input.MousePosition))
            {
                Vector2 mousePosition = Input.MousePosition.ToVector2();
                _session.SelectedStation = _session.Stations.FirstOrDefault(station =>
                    Vector2.DistanceSquared(station.Position, mousePosition) < 25f * 25f
                );
                if (_session.SelectedStation is null)
                {
                    _session.SelectedStation = new RadioStation(mousePosition, "Station");
                    _session.AddStation(_session.SelectedStation);
                }
            }
        }
        if (Input.IsKeyPressed(Keys.Delete))
        {
            _session.RemoveSelected();
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        _map.Draw(_session.Stations, _session.SelectedStation);
    }

    private Widget CreateUI()
    {
        var panel = new HorizontalStackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
        };

        panel.Widgets.Add(new Label { Text = "CrisisNet" });

        panel.Widgets.Add(CreateButton("Pauza", PauseGame));
        return panel;
    }

    private void PauseGame()
    {
        ScreenManager.PushScreen(new PauseScreen());
    }
}
