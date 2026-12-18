using System;
using Myra.Graphics2D.UI;

namespace CrisisNet.Main.UI;

public static class WidgetFactory
{
    public static Button CreateButton(string text, Action onClick)
    {
        var button = new Button
        {
            Height = 48,
            Content = new Label
            {
                Text = text,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };

        button.Click += (_, _) => onClick();

        return button;
    }
}
