namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface INotScoredFactory
{
    INotScored Create(string name, string description, string content);
}