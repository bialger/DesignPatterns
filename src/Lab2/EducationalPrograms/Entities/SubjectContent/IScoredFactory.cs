using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface IScoredFactory
{
    IScored Create(string name, string description, Score score, string criteria);
}
