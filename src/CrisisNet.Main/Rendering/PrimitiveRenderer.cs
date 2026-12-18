using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CrisisNet.Main.Rendering;

public class PrimitiveRenderer(SpriteBatch spriteBatch, Texture2D pixel)
{
  private readonly SpriteBatch _spriteBatch = spriteBatch;
  private readonly Texture2D _pixel = pixel;

  public void DrawRectangle(Rectangle rectangle, Color color)
  {
    _spriteBatch.Draw(_pixel, rectangle, color);
  }

  public void DrawLine(Vector2 start, Vector2 end, Color color, float thickness = 1f)
  {
    Vector2 direction = end - start;

    float length = direction.Length();

    float rotation = MathF.Atan2(
        direction.Y,
        direction.X
    );
    _spriteBatch.Draw(
        _pixel,
        start,
        null,
        color,
        rotation,
        new Vector2(0, 0.5f),
        new Vector2(length, thickness),
        SpriteEffects.None,
        0f
    );
  }

}
