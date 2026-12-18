using Microsoft.Xna.Framework;

namespace CrisisNet.Main.Models;

public class RadioStation(Vector2 position, string name)
{
    public Vector2 Position { get; set; } = position;
    public string Name { get; set; } = name;
}
