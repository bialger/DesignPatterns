namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface IDescribed
{
    string Description { get; }

    bool TryChangeDescription(string newDescription, User user);
}
