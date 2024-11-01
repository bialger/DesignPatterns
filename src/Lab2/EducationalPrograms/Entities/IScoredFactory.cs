using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface IScoredFactory
{
    IScored Create(string name, string description, Point score, string criteria);
}
