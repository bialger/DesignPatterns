using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class EducationalProgram : IUnique, IAuthored
{
    private readonly User _author;

    public EducationalProgram(
        Identifier id,
        User author,
        string name,
        User supervisor,
        IReadOnlyDictionary<Subject, int> subjectsPerSemesters)
    {
        Id = id;
        _author = author;
        Name = name;
        Supervisor = supervisor;
        SubjectsPerSemesters = subjectsPerSemesters;
    }

    public Identifier Id { get; }

    public string Name { get; }

    public string AuthorName => _author.Name;

    public User Supervisor { get; }

    public IReadOnlyDictionary<Subject, int> SubjectsPerSemesters { get; }

    public class EducationalProgramBuilder
    {
        private readonly Dictionary<Subject, int> _subjectsPerSemesters;
        private readonly IdentifierGenerator _generator;
        private User? _author;
        private string? _name;
        private User? _supervisor;

        public EducationalProgramBuilder(IdentifierGenerator generator)
        {
            _subjectsPerSemesters = [];
            _generator = generator;
            _author = null;
            _name = null;
            _supervisor = null;
        }

        public EducationalProgramBuilder SetAuthor(User author)
        {
            _author = author;
            return this;
        }

        public EducationalProgramBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public EducationalProgramBuilder SetSupervisor(User supervisor)
        {
            _supervisor = supervisor;
            return this;
        }

        public EducationalProgramBuilder AddSubject(Subject subject, int semester)
        {
            _subjectsPerSemesters.Add(subject, semester);
            return this;
        }

        public EducationalProgram? Build()
        {
            if (_author is null || _name is null || _supervisor is null)
            {
                return null;
            }

            return new EducationalProgram(_generator.NewId(), _author, _name, _supervisor, _subjectsPerSemesters);
        }
    }
}
