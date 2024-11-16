using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Drivers;
using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;

public class Display : IMessageEndpoint
{
    private readonly IDisplayDriver _displayDriver;

    public Display(IDisplayDriver displayDriver, Color color)
    {
        _displayDriver = displayDriver;
        _displayDriver.Color = color;
    }

    public void SendMessage(string message)
    {
        _displayDriver.Clean();
        _displayDriver.Display(message);
    }
}
