using System.Collections.Generic;
using CrisisNet.Main.Models;

namespace CrisisNet.Main.Gameplay;

public class GameSession
{
    private readonly List<RadioStation> _stations = [];
    public IReadOnlyList<RadioStation> Stations => _stations;

    public RadioStation? SelectedStation { get; set; }

    public void AddStation(RadioStation station)
    {
        _stations.Add(station);
    }

    public void RemoveStation(RadioStation station)
    {
        _stations.Remove(station);
        if (SelectedStation == station)
        {
            SelectedStation = null;
        }
    }

    public void RemoveSelected()
    {
        if (SelectedStation is not null)
        {
            RemoveStation(SelectedStation);
        }
    }
}
