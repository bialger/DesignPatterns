using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface IScored : IUnique, IAuthored, INamed, IDescribed, IParented
{
    Score Score { get; }

    string Criteria { get; }

    bool TryChangeCriteria(string newCriteria, User user);

    IScored Clone();
}
