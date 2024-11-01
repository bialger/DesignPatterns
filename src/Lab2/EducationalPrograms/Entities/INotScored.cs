namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface INotScored : IUnique, IAuthored, INamed, IDescribed, IParented
{
    string Content { get; }

    bool TryChangeContent(string newContent, User user);

    INotScored Clone();
}
