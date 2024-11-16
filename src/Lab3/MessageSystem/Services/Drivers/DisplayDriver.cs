using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;
using System.Drawing;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Drivers;

public class DisplayDriver : IDisplayDriver
{
    private readonly IWriter _writer;

    public DisplayDriver(IWriter writer, Color color)
    {
        _writer = writer;
        Color = color;
    }

    public Color Color { get; set; }

    public void Display(string line)
    {
        _writer.WriteLine(Crayon.Output.Rgb(Color.R, Color.G, Color.B).Text(line));
    }

    public void Clean()
    {
        throw new NotImplementedException();
    }
}
