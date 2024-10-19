namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ObjectStoppedWriter : IErrorWriter
{
    public string ErrorMessage => "Object stopped at the middle of the route.";
}
