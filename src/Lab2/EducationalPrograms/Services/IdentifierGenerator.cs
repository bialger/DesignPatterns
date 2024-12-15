using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

public class IdentifierGenerator
{
    private Identifier _currentId;

    public IdentifierGenerator(Identifier seed)
    {
        _currentId = seed.Next();
    }

    public Identifier NewId()
    {
        Identifier nextId = _currentId;
        _currentId = _currentId.Next();
        return nextId;
    }
}
