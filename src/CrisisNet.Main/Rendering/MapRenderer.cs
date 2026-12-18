using System.Collections.Generic;
using CrisisNet.Main.Models;
using Microsoft.Xna.Framework;

namespace CrisisNet.Main.Rendering;

public class MapRenderer(PrimitiveRenderer primitiveRenderer)
{
    private readonly PrimitiveRenderer primitiveRenderer = primitiveRenderer;
    public Rectangle Bound { get; } = new(200, 200, 1040, 480);
    private const int GridSize = 40;
    private const int StationSize = 30;

    public void Draw(IReadOnlyList<RadioStation> stations, RadioStation? selected)
    {
        for (int x = Bound.Left; x <= Bound.Right; x += GridSize)
        {
            primitiveRenderer.DrawLine(
                new Vector2(x, Bound.Top),
                new Vector2(x, Bound.Bottom),
                Color.AliceBlue
            );
        }
        for (int y = Bound.Top; y <= Bound.Bottom; y += GridSize)
        {
            primitiveRenderer.DrawLine(
                new Vector2(Bound.Left, y),
                new Vector2(Bound.Right, y),
                Color.AliceBlue
            );
        }

        foreach (var station in stations)
        {
            var rectangle = new Rectangle(
                (int)station.Position.X - StationSize / 2,
                (int)station.Position.Y - StationSize / 2,
                StationSize,
                StationSize
            );

            if (station == selected)
            {
                primitiveRenderer.DrawRectangle(rectangle, Color.Black);
            }
            else
            {
                primitiveRenderer.DrawRectangle(rectangle, Color.Brown);
            }
        }
    }
}
