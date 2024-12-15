namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface INotScoredFactory
{
    INotScored Create(string name, string description, string content);
}