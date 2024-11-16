using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Drivers;

public interface IDisplayDriver
{
    Color Color { get; set; }

    void Display(string line);

    void Clean();
}
